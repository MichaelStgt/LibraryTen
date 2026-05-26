// <copyright file="EntryCellDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using Microsoft.Maui.Controls;
    using System;

    /// <summary>
    /// Defines the <see cref="EntryCellDemoPage" />.
    /// </summary>
    [Obsolete("Use CollectionView instead of TableView")]
    public partial class EntryCellDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EntryCellDemoPage"/> class.
        /// </summary>
        public EntryCellDemoPage()
        {
            this.InitializeComponent();
        }

        #endregion
    }
}