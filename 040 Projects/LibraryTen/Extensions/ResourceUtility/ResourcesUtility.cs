// <copyright file="ResourcesUtility.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System.ComponentModel;
    using Microsoft.Maui.Controls;
    using Microsoft.Maui.Devices;

    /// <summary>
    /// Defines the <see cref="ResourcesUtility" />.
    /// See https://sirjohnk.com/coding/MAUI-Snack-2/ for explanation.
    /// </summary>
    /// <example>
    /// <code><![CDATA[
    /// <!-- Usage in App.xaml -->
    /// <Application.Resources>
    ///     <ResourceDictionary>
    ///         <OnPlatform popOver:Key="DefaultCornerRadius" popOver:TypeArguments="CornerRadius">
    ///             <On Platform="Android" Value="{checkBox:DynamicResource SmallCornerRadius}"/>
    ///             <On Platform="iOS" Value="{checkBox:DynamicResource MediumCornerRadius}"/>
    ///         </OnPlatform>
    ///     </ResourceDictionary>
    /// </Application.Resources>
    ///
    /// <!-- DefaultStyle ResourceDictionary to be merged at runtime -->
    /// <ResourceDictionary
    ///     popOver:Class="RetailOperationApp.Resources.Styles.DefaultStyle"
    ///     xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    ///     xmlns:checkBox="http://schemas.microsoft.com/winfx/2009/xaml">
    ///     <OnIdiom
    ///         popOver:Key="SmallCornerRadius"
    ///         popOver:TypeArguments="CornerRadius"
    ///         Default="10"
    ///         Desktop="11"
    ///         Phone="12"
    ///         TV="13"
    ///         Tablet="14"
    ///         Watch="15" />
    ///     <OnIdiom
    ///         popOver:Key="MediumCornerRadius"
    ///         popOver:TypeArguments="CornerRadius"
    ///         Default="20"
    ///         Desktop="21"
    ///         Phone="22"
    ///         TV="23"
    ///         Tablet="24"
    ///         Watch="25" />
    /// </ResourceDictionary>
    ///
    /// <!-- At runtime:
    ///     Resources.MergedDictionaries.Add(new DefaultStyle()); -->
    /// ]]></code>
    /// </example>
    public static class ResourcesUtility
    {
        #region Methods

        /// <summary>
        /// The FindResource.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="resourceKey">The resourceKey<see cref="string"/>.</param>
        /// <returns>The <see cref="T?"/>.</returns>
        public static T? FindResource<T>(string resourceKey)
        {
            // Verify Current Application
            if (Application.Current is not null)
            {
                // Attempt to find resource
                return Application.Current.Resources.FindResource<T>(resourceKey);
            }
            else
            {
                // If nothing found, return default
                return default;
            }
        }

        /// <summary>
        /// The FindResource.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="resources">The resources<see cref="ResourceDictionary"/>.</param>
        /// <param name="resourceKey">The resourceKey<see cref="string"/>.</param>
        /// <returns>The <see cref="T?"/>.</returns>
        public static T? FindResource<T>(this ResourceDictionary resources, string resourceKey)
        {
            // Verify parameter
            if (string.IsNullOrWhiteSpace(resourceKey))
            {
                return default;
            }

            // Attempt to find resource
            if (resources.TryGetValue(resourceKey, out var resource))
            {
                // Get resource
                return GetResource<T>(resources, resource);
            }
            else
            {
                // If nothing found, return default
                return default;
            }
        }

        /// <summary>
        /// The GetResource.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="resources">The resources<see cref="ResourceDictionary"/>.</param>
        /// <param name="resource">The resource<see cref="object"/>.</param>
        /// <returns>The <see cref="T?"/>.</returns>
        private static T? GetResource<T>(ResourceDictionary resources, object? resource)
        {
            // Check resource type
            switch (resource)
            {
                case OnPlatform<T> value:
                    // Get return type platform specific resource
                    return GetResource<T>(resources, value.Platforms?.FirstOrDefault(p => p.Platform.Contains($"{DeviceInfo.Platform}"))?.Value);

                case OnIdiomExtension value:
                    {
                        // Get idiom specific resource
                        var idiomValue = value.Default;
                        if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
                        {
                            idiomValue = value.Desktop;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
                        {
                            idiomValue = value.Phone;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Tablet)
                        {
                            idiomValue = value.Tablet;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.TV)
                        {
                            idiomValue = value.TV;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Watch)
                        {
                            idiomValue = value.Watch;
                        }

                        return GetResource<T>(resources, idiomValue);
                    }

                case OnIdiom<T> value:
                    {
                        // Get return type idiom specific resource
                        var idiomValue = value.Default;
                        if (DeviceInfo.Idiom == DeviceIdiom.Desktop)
                        {
                            idiomValue = value.Desktop;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
                        {
                            idiomValue = value.Phone;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Tablet)
                        {
                            idiomValue = value.Tablet;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.TV)
                        {
                            idiomValue = value.TV;
                        }

                        if (DeviceInfo.Idiom == DeviceIdiom.Watch)
                        {
                            idiomValue = value.Watch;
                        }

                        return idiomValue;
                    }

                // case DynamicResource value:
                //    //Get dynamic resource
                //    return resources.FindResource<T>(value.Key);
                case DynamicResourceExtension value:
                    // Get dynamic resource
                    return resources.FindResource<T>(value.Key);
                case string value:
                    {
                        // Attempt to cast to resource type or return default
                        try
                        {
                            var converter = TypeDescriptor.GetConverter(typeof(T));
                            if (converter?.CanConvertFrom(typeof(string)) ?? false)
                            {
                                // Cast ConvertFromString(string text) : object to (T)
                                return (T?)converter.ConvertFromString(value);
                            }

                            return default;
                        }
                        catch
                        {
                            return default;
                        }
                    }

                case T value:
                    // Return found resource value
                    return value;

                default:
                    // Return default resource value
                    return default;
            }
        }

        #endregion
    }
}