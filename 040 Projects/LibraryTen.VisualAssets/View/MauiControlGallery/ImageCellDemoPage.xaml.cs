// <copyright file="ImageCellDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    /// <summary>
    /// Defines the <see cref="ImageCellDemoPage" />.
    /// </summary>
    public partial class ImageCellDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageCellDemoPage"/> class.
        /// </summary>
        [Obsolete("Use CollectionView instead of TableView")]
        public ImageCellDemoPage()
        {
            this.InitializeComponent();
        }

        #endregion
    }
}