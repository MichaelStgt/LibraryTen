// <copyright file="ImageButtonDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    /// <summary>
    /// Defines the <see cref="ImageButtonDemoPage" />.
    /// </summary>
    public partial class ImageButtonDemoPage : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the clickTotal.
        /// </summary>
        int clickTotal;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageButtonDemoPage"/> class.
        /// </summary>
        public ImageButtonDemoPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnImageButtonClicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        void OnImageButtonClicked(object sender, EventArgs e)
        {
            clickTotal += 1;
            label.Text = $"{clickTotal} ImageButton click{(clickTotal == 1 ? "" : "s")}";
        }

        #endregion
    }
}