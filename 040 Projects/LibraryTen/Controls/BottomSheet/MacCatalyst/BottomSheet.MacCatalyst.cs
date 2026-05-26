// <copyright file="BottomSheet.iOS.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Platform;
    using System.Threading.Tasks;
    using System;
    using UIKit;

    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// </summary>
    public partial class BottomSheet // : Microsoft.Maui.Controls.ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the PlatformView.
        /// </summary>
        internal UIViewController? PlatformView;

        #endregion

        #region Methods

        /// <summary>
        /// The Close.
        /// </summary>
        public void Close()
        {
            this.PlatformView?.DismissViewController(true, null);
            this.IsOpen = false;
        }

        /// <summary>
        /// The ShowBottomSheet.
        /// </summary>
        /// <param name="page">The page<see cref="Microsoft.Maui.Controls.Page"/>.</param>
        /// <param name="bottomSheetContent">The bottomSheetContent<see cref="IView"/>.</param>
        /// <param name="dimDismiss">The dimDismiss<see cref="bool"/>.</param>
        /// <returns>The <see cref="Task{object}"/>.</returns>
        public Task<UIViewController> ShowBottomSheet(Microsoft.Maui.Controls.Page page, IView bottomSheetContent, bool dimDismiss)
        {
            var mauiContext = page.Handler?.MauiContext ?? throw new Exception("MauiContext is null");
            this.PlatformView = page.ToUIViewController(mauiContext);
            var viewControllerToPresent = bottomSheetContent.ToUIViewController(mauiContext);

            var sheet = viewControllerToPresent.SheetPresentationController;
            if (sheet is not null)
            {
                sheet.Detents = new[]
                {
                    UISheetPresentationControllerDetent.CreateMediumDetent(),
                    UISheetPresentationControllerDetent.CreateLargeDetent(),
                };

                sheet.LargestUndimmedDetentIdentifier = dimDismiss ? UISheetPresentationControllerDetentIdentifier.Unknown : UISheetPresentationControllerDetentIdentifier.Medium;
                sheet.PrefersScrollingExpandsWhenScrolledToEdge = false;
                sheet.PrefersEdgeAttachedInCompactHeight = true;
                sheet.WidthFollowsPreferredContentSizeWhenEdgeAttached = true;
            }

            this.PlatformView.PresentViewController(viewControllerToPresent, animated: true, null);
            return Task.FromResult(this.PlatformView);
        }

        /// <summary>
        /// The ShowBottomSheetOld.
        /// </summary>
        /// <param name="page">The page<see cref="Microsoft.Maui.Controls.Page"/>.</param>
        /// <param name="bottomSheetContent">The bottomSheetContent<see cref="IView"/>.</param>
        /// <param name="dimDismiss">The dimDismiss<see cref="bool"/>.</param>
        /// <returns>The <see cref="Task{UIViewController}"/>.</returns>
        public Task<UIViewController> ShowBottomSheetOld(Microsoft.Maui.Controls.Page page, IView bottomSheetContent, bool dimDismiss)
        {
            var mauiContext = page.Handler?.MauiContext ?? throw new Exception("MauiContext is null");
            var viewController = page.ToUIViewController(mauiContext);
            var viewControllerToPresent = bottomSheetContent.ToUIViewController(mauiContext);

            var sheet = viewControllerToPresent.SheetPresentationController;
            if (sheet is not null)
            {
                sheet.Detents = new[]
                {
                    UISheetPresentationControllerDetent.CreateMediumDetent(),
                    UISheetPresentationControllerDetent.CreateLargeDetent(),
                };
                sheet.LargestUndimmedDetentIdentifier = dimDismiss ? UISheetPresentationControllerDetentIdentifier.Unknown : UISheetPresentationControllerDetentIdentifier.Medium;
                sheet.PrefersScrollingExpandsWhenScrolledToEdge = false;
                sheet.PrefersEdgeAttachedInCompactHeight = true;
                sheet.WidthFollowsPreferredContentSizeWhenEdgeAttached = true;
            }

            viewController.PresentViewController(viewControllerToPresent, animated: true, null);
            return Task.FromResult(viewControllerToPresent);
        }

        #endregion
    }
}