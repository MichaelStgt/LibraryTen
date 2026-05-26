namespace LibraryTen.Handler
{
#if WINDOWS

    using System;
    using System.Collections.Generic;
    using LibraryTen.Extensions;
    using Microsoft.UI.Xaml;

    static partial class PlatformExtensions
    {
        public static void UpdateApplicationResourceValues(IEnumerable<string> keys, object? value)
        {
            var appResources = Application.Current?.Resources;
            if (appResources == null) return;

            // 1. Update the root Application Resources
            // This overrides values found in MergedDictionaries (System defaults)
            appResources.SetValueSafe(keys, value);

            // 2. OPTIONAL: Update ThemeDictionaries (Light/Dark)
            // Sometimes overrides in the root don't stick if a specific ThemeDictionary 
            // has a conflicting value. We try to update those too, if they are editable.
            if (appResources.ThemeDictionaries != null)
            {
                foreach (var dictionaryObject in appResources.ThemeDictionaries.Values)
                {
                    if (dictionaryObject is ResourceDictionary themeDir)
                    {
                        themeDir.SetValueSafe(keys, value);
                    }
                }
            }
        }

        public static void UpdateResourceValues(this Microsoft.UI.Xaml.Controls.TimePicker tb, IEnumerable<string> keys, object? value)
        {
            tb.Resources.SetValueSafe(keys, value);
        }

        /// <summary>
        /// safely sets a value in a ResourceDictionary.
        /// Ignores dictionaries that are Read-Only (Source is set).
        /// </summary>
        public static void SetValueSafe(this ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            if (resources is null || keys is null) return;

            // CRITICAL FIX:
            // If a dictionary has a 'Source' (e.g., "ms-appx:///..."), it is read-only.
            // Attempting to write to it causes the COMException 0x800F1000.
            if (resources.Source != null)
            {
                return;
            }

            // Note: We removed the "foreach (MergedDictionaries)" recursion.
            // We only want to set the value on the dictionary passed in (the Root),
            // which effectively overrides the children/system defaults.

            Type? newValueType = value?.GetType();

            foreach (string key in keys)
            {
                try
                {
                    // Logic: We force the set on this dictionary to ensure the override happens.
                    // If you want strict type safety (only override if key exists elsewhere),
                    // you can check the global lookup first.

                    // 1. Check if the key exists globally (in this dict or any parent/merged dict)
                    // This verifies we are overriding a real key, not making up a new one.
                    bool keyExists = resources.TryGetValue(key, out object existingValue);

                    if (keyExists)
                    {
                        // 2. Type Safety Check (if existing value is not null)
                        if (existingValue != null && newValueType != null && existingValue.GetType() != newValueType)
                        {
                            // Types don't match (e.g. replacing a SolidColorBrush with a String), skip.
                            continue;
                        }

                        // 3. Set the value in THIS dictionary. 
                        // This shadows whatever value was found in step 1.
                        resources[key] = value;
                    }
                    else
                    {
                        // If the key doesn't exist at all, you might choose to insert it 
                        // or skip it. For "Update" logic, we usually skip.
                        resources[key] = value; // Uncomment if you want to create new keys
                    }
                }
                catch (Exception ex)
                {
                    // Catch potential COM exceptions for specific internal keys that might be locked
                    System.Diagnostics.Debug.WriteLine($"[LibraryTen] Failed to set resource {key}: {ex.Message}");
                }
            }
        }
    }
#endif
}