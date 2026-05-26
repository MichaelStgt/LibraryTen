// <copyright file="StringExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.Helpers.ExtensionMethods
{
    using LibraryTen.VisualAssets.Resources;

    [Obsolete("Use the LibraryTen.Extensions.ResourceUtility class instead.")]
    internal static class StringExtensions
    {
        public static Color? ToColorFromResourceXXX(this ResourceDictionary dictonary, string resourceKey)
        {
            if (Application.Current != null)
            {
                Color? c = dictonary.MergedDictionaries.OfType<CreditCardColors>().First()[resourceKey] as Color;

                if (c != null)
                {
                    return c;
                }
            }
            return Colors.Blue;
        }

        public static Color? ToColorFromResourceKeyXXX(this string resourceKey)
        {
            if (Application.Current != null)
            {
                //Color? c = Application.Current?.Resources
                //.MergedDictionaries.First()[resourceKey] as Color;
                var c = Application.Current!.Resources.MergedDictionaries.OfType<CreditCardColors>().FirstOrDefault()?[resourceKey] as Color;
                //var xxx = Application.Current!.Resources.MergedDictionaries.OfType<ApplicationColors>().First()[resourceKey] as Color;
                // Color? c = Application.Current!.Resources.MergedDictionaries.OfType<CreditCardColors>().First()[resourceKey] as Color;

                // var y = Application.Current.Resources.MergedDictionaries.Where(x => x.na.Contains(resourceKey) is ApplicationColors).FirstOrDefault()?[resourceKey] as Color;

                if (c != null)
                {
                    return c;
                }
            }
            return Colors.Blue;
        }
    }
}
