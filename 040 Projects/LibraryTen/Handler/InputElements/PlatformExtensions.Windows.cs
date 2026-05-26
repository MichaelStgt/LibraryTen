namespace LibraryTen.Handler
{
#if WINDOWS
    using System;
    using System.Collections.Generic;
    using Microsoft.UI.Xaml;

    public static class PlatformExtensions
    {
        public static void UpdateControlResourceValues(this Microsoft.UI.Xaml.Controls.Control c, IEnumerable<string> keys, object? value)
        {
            c.Resources.SetValueForControlKey(keys, value);
        }

        public static void UpdateControlResourceValues(this Microsoft.UI.Xaml.Controls.CalendarDatePicker tb, IEnumerable<string> keys, object? value)
        {
            tb.Resources.SetValueForControlKey(keys, value);
        }

        public static void SetValueForControlKey(this Microsoft.UI.Xaml.ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            ArgumentNullException.ThrowIfNull(resources);

            ArgumentNullException.ThrowIfNull(keys);

            // 1. Recursively update MergedDictionaries first
            foreach (var mergedDictionary in resources.MergedDictionaries)
            {
                mergedDictionary.SetValueForControlKey(keys, value);
            }

            // 2. If the new value is null, we cannot determine its type for comparison.
            // Depending on your requirements, you might want to return here, 
            // or allow setting null regardless of the existing type. 
            // Here, we return to be safe (as per "make sure type is the same").
            if (value is null)
            {
                return;
            }

            Type newValueType = value.GetType();

            // 3. Check and update the current dictionary
            foreach (string key in keys)
            {
                if (resources.TryGetValue(key, out object existingValue))
                {
                    // Safety check: Only update if the existing value is not null 
                    // and matches the type of the new value.
                    if (existingValue != null && existingValue.GetType() == newValueType)
                    {
                        resources[key] = value;
                    }
                }
            }
        }

        /// <summary>
        /// Updates the Global Application Resources.
        /// </summary>
        public static void UpdateApplicationResourceValues(IEnumerable<string> keys, object? value)
        {
            var appResources = Application.Current?.Resources;
            if (appResources == null) return;

            // 1. Update the root Application Resources (Base overrides)
            appResources.SetValueSafe(keys, value);

            // 2. Also force update specific ThemeDictionaries if they exist.
            // This ensures that when the OS switches from Light <-> Dark, your value sticks.
            if (appResources.ThemeDictionaries != null)
            {
                // Try updating "Default", "Light", and "Dark" specifically
                foreach (var themeKey in new[] { "Default", "Light", "Dark" })
                {
                    if (appResources.ThemeDictionaries.TryGetValue(themeKey, out var themeObj) &&
                        themeObj is ResourceDictionary themeDict)
                    {
                        themeDict.SetValueSafe(keys, value);
                    }
                }
            }
        }

        private static void SetValueSafe(this ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            if (resources is null || keys is null) return;

            // Prevent writing to read-only dictionaries (system styles)
            if (resources.Source != null) return;

            Type? newValueType = value?.GetType();

            foreach (string key in keys)
            {
                try
                {
                    // Attempt to find if the key exists (anywhere in the tree) to verify type
                    // Note: We use the Application Root to check for existence to catch system keys
                    bool keyExists = Application.Current.Resources.TryGetValue(key, out object existingValue);

                    // If it exists, or if we want to force it, we write to THIS dictionary
                    if (keyExists)
                    {
                        if (existingValue != null && newValueType != null && existingValue.GetType() != newValueType)
                        {
                            continue; // Type mismatch check
                        }
                        resources[key] = value;
                    }
                }
                catch { /* Ignore safety check failures */ }
            }
        }
    }
#endif
}