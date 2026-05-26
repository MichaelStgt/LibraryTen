// <copyright file="PageExtensions.Android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if ANDROID

namespace LibraryTen.Controls
{
    public static partial class PageExtensions
    {
        public static void CloseBottomSheet(this BottomSheet bottomSheet)
        {
            bottomSheet.Close();
        }
    }
}
#endif