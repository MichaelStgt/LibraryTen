// <copyright file="FlyoutPageDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using System.Collections;

    /// <summary>
    /// Defines the <see cref="FlyoutPageDemoPage" />.
    /// </summary>
    public partial class FlyoutPageDemoPage : FlyoutPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FlyoutPageDemoPage"/> class.
        /// </summary>
        public FlyoutPageDemoPage()
        {
            this.InitializeComponent();

            collectionView.SelectedItem = (collectionView.ItemsSource as IList)?[0];
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCollectionViewSelectionChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="SelectionChangedEventArgs"/>.</param>
        void OnCollectionViewSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            // Show the detail page.
            if (!((IFlyoutPageController)this).ShouldShowSplitMode)
            {
                IsPresented = false;
            }
        }

        #endregion
    }
}
