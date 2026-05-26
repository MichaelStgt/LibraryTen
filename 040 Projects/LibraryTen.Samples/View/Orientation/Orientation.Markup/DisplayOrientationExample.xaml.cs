// <copyright file="DisplayOrientationExample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.Attributes;

    /// <summary>
    /// Defines the <see cref="DisplayOrientationExample" />.
    /// </summary>
    [SampleInfo("Display Orientation Example", "A group of pages to demonstrate the different possiblities to receive and set the Device or View Orientation.")]
    public partial class DisplayOrientationExample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DisplayOrientationExample"/> class.
        /// </summary>
        public DisplayOrientationExample()
        {
            this.InitializeComponent();
        }

        #endregion
    }
}