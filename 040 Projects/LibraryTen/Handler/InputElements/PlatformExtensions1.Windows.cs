namespace LibraryTen.Handler
{
#if WINDOWS

    using System;
    using System.Collections.Generic;
    using System.Text;
    using LibraryTen.Extensions;
    using Microsoft.Maui.Platform;

    static partial class PlatformExtensions
    {
        public static void UpdateControlResourceValues(this Microsoft.UI.Xaml.Controls.TimePicker tb, IEnumerable<string> keys, object? value)
        {
            tb.Resources.SetValueForAllKey(keys, value);
        }

        /// <summary>
        /// Updates resources for the specified keys, but only if the existing resource value 
        /// has the exact same Type as the new value passed in.
        /// This applies recursively to MergedDictionaries.
        /// </summary>
        /// <param name="resources">The target ResourceDictionary.</param>
        /// <param name="keys">The list of keys to update.</param>
        /// <param name="value">The new value to set.</param>
        public static void SetValueForControlKey(this Microsoft.UI.Xaml.ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            if (resources is null)
            {
                throw new ArgumentNullException(nameof(resources));
            }

            if (keys is null)
            {
                throw new ArgumentNullException(nameof(keys));
            }

            // 1. Recursively update MergedDictionaries first
            foreach (var mergedDictionary in resources.MergedDictionaries)
            {
                mergedDictionary.SetValueForAllKey(keys, value);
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

        internal static void SetValueForAllKeyOld(this Microsoft.UI.Xaml.ResourceDictionary resources, IEnumerable<string> keys, object? value)
        {
            var y = resources.Where(w => w.Value.GetType() == value!.GetType()).Cast<KeyValuePair<string, object>>();
            //foreach (KeyValuePair<object, object> v in y)
            //{
            //    var z = v[key]
            //}

            foreach (string key in keys)
            {
                resources[key] = value;

                //try
                //{
                //    var x = resources[key];
                //    x = value;
                //    // var x = y[key];
                //    if (x != null)
                //    {
                //        if (x.GetType() == value!.GetType())
                //        {

                //        }
                //        else
                //        {
                //            Debug.WriteLine("Value is not of the type you expect");
                //        }


                //    }
                //}
                //catch (Exception)
                //{

                //    throw;
                //}

            }
        }
    }
#endif
}
