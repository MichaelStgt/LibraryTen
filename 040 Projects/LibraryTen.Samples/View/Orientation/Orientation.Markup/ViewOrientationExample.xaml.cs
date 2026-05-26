// <copyright file="ViewOrientationExample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.Attributes;

    /// <summary>
    /// Defines the <see cref="ViewOrientationExample" />.
    /// </summary>
    [SampleInfo("View Orientation Example", "A group of pages to demonstrate the different possiblities to receive and set the Device or View Orientation.")]
    public partial class ViewOrientationExample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewOrientationExample"/> class.
        /// </summary>
        public ViewOrientationExample()
        {
            this.InitializeComponent();
        }

        #endregion
    }
}
