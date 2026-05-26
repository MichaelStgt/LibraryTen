// <copyright file="BottomSheet.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// </summary>
    public partial class BottomSheet // : Microsoft.Maui.Controls.ContentView
    {

#if !WINDOWS && !ANDROID && !IOS && !MACCATALYST

        /// <summary>
        /// The Close.
        /// </summary>
        public void Close()
        {
            // this.PlatformView.Close();
        }
        /// <summary>
        /// The ShowBottomSheet.
        /// </summary>
        /// <param name="page">The page<see cref="Microsoft.Maui.Controls.Page"/>.</param>
        /// <param name="bottomSheetContent">The bottomSheetContent<see cref="IView"/>.</param>
        /// <param name="dimDismiss">The dimDismiss<see cref="bool"/>.</param>
        /// <returns>The <see cref="Task{object}"/>.</returns>
        public Task<object> ShowBottomSheet(Microsoft.Maui.Controls.Page page, IView bottomSheetContent, bool dimDismiss)
        {
            throw new NotImplementedException();
            //return null;
        }
#endif
    }
}
