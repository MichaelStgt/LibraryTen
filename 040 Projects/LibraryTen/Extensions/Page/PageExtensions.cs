// <copyright file="PageExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// The page extensions
    /// </summary>
    public static partial class PageExtensions
    {
        #region Methods

        /// <summary>
        /// Gets the current page
        /// </summary>
        /// <param name="currentPage">The current page</param>
        /// <returns>A Page</returns>
        public static Page GetCurrentPage(this Page currentPage)
        {
            IShellSectionController? currentItem;
            // Use indexer instead of Enumerable.LastOrDefault for ModalStack
            var modalStack = currentPage.NavigationProxy.ModalStack;
            Page? page = (modalStack.Count > 0) ? modalStack[modalStack.Count - 1] : null;
            if (page != null)
            {
                return page;
            }

            FlyoutPage? flyoutPage = (FlyoutPage)currentPage;
            if (flyoutPage != null)
            {
                return flyoutPage.Detail.GetCurrentPage();
            }

            Shell? shell = (Shell)currentPage;

            if (shell != null)
            {
                ShellItem shellItem = shell.CurrentItem;
                if (shellItem != null)
                {
                    currentItem = shellItem.CurrentItem;
                }
                else
                {
                    currentItem = null;
                }

                IShellSectionController? shellSectionController = currentItem;
                if (shellSectionController != null)
                {
                    return shellSectionController.PresentedPage;
                }
            }


            if (currentPage is not IPageContainer<Page> pageContainer)
            {
                return currentPage;
            }

            return pageContainer.CurrentPage.GetCurrentPage();
        }

        /// <summary>
        /// Get current page size
        /// </summary>
        /// <param name="page">The page</param>
        /// <returns>A Size</returns>
        public static Size GetCurrentPageSize(this Page? page)
        {
            throw new NotImplementedException("Rewrite this, if we ever need it");
            /*

            if (Application.Current!.MainPage == null)
            {

            }

            Page? mainPage = Application.Current!.MainPage;
            Size s = default(Size);

            // var displayInfo = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo;
            // double windowWidth = (displayInfo.Width / displayInfo.Density) / 2;
            // double windowHeight = (displayInfo.Height / displayInfo.Density) / 2;

            if (mainPage is Shell shell)
            {
                s.Width = shell.CurrentPage.Width;
                s.Height = shell.CurrentPage.Height;
            }
            else
            {
                s.Width = mainPage.Width;
                s.Height = mainPage.Height;
            }

            return s;
            */
        }

        /// <summary>
        /// The MeasureDesiredSize
        /// </summary>
        /// <param name="ve">The ve<see cref="VisualElement"/></param>
        /// <returns>The <see cref="Size"/></returns>
        [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
        [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
        public static Size? MeasureDesiredSize(this VisualElement ve)
        {
            var displayInfo = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo;
            double windowWidth = displayInfo.Width / displayInfo.Density;
            double windowHeight = displayInfo.Height / displayInfo.Density;

            Size? s = ve.Measure(windowHeight, windowWidth);
            return s;
        }

        ///// <summary>
        ///// The PopupDesiredSize
        ///// </summary>
        ///// <param name="popup">The popup<see cref="CMT.Maui.Views.Popup"/></param>
        ///// <returns>The <see cref="Size"/></returns>
        //public static Size? PopupDesiredSize(this CMT.Maui.Views.Popup popup)
        //{
        //    if (popup.Content is VisualElement ve)
        //    {
        //        return ve.MeasureDesiredSize();
        //    }

        //    return default(Size);
        //}

        #endregion
    }
}
