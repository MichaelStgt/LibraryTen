namespace LibraryTen.Handler
{
#if WINDOWS

    using System;
    using System.Collections.Generic;
    using LibraryTen.Extensions;
    using Microsoft.UI.Xaml; // Required for Application
    using Microsoft.UI.Xaml.Media; // Required for Brush if used specifically

    static partial class PlatformExtensions
    {
        /// <summary>
        /// Updates the *Global* Application Resources for the Windows Platform.
        /// This affects all controls that use these keys, including Flyouts and Popups.
        /// </summary>
        public static void UpdateApplicationResourceValues(IEnumerable<string> keys, object? value)
        {
            if (Application.Current?.Resources == null)
                return;

            // We use the same logic you wrote, but we pass the Global Application Dictionary
            Application.Current.Resources.SetValueForAllKey(keys, value);
        }

        // Kept your original method for specific instance overrides if needed
        public static void UpdateResourceValues(this Microsoft.UI.Xaml.Controls.TimePicker tb, IEnumerable<string> keys, object? value)
        {
            tb.Resources.SetValueForAllKey(keys, value);
        }

        public static void SetValueForAllKey(this Microsoft.UI.Xaml.ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            if (resources is null) throw new ArgumentNullException(nameof(resources));
            if (keys is null) throw new ArgumentNullException(nameof(keys));

            // 1. Recursively update MergedDictionaries
            foreach (var mergedDictionary in resources.MergedDictionaries)
            {
                mergedDictionary.SetValueForAllKey(keys, value);
            }

            if (value is null) return;

            Type newValueType = value.GetType();

            // 2. Check and update the dictionary
            foreach (string key in keys)
            {
                // LOGIC CHANGE: 
                // For global styles, the key might not exist in the mutable dictionary yet 
                // (it might be in a read-only system dictionary or theme dictionary).
                // If we want to OVERRIDE it globally, we often just set it.
                // However, strictly adhering to your "Type Check" logic:

                if (resources.TryGetValue(key, out object existingValue))
                {
                    if (existingValue != null && existingValue.GetType() == newValueType)
                    {
                        resources[key] = value;
                    }
                }
                else
                {
                    // OPTIONAL: If the key doesn't exist in this specific dictionary level, 
                    // but you want to force an override for the whole app, you might simply do:
                    // resources[key] = value; 

                    // Keeping your strict "safe update" logic means we only update if we find it.
                }
            }
        }
    }
#endif
}