// <copyright file="PopoverSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="PopoverSample" />.
    /// </summary>
    [Attributes.SampleInfo("Popover Sample", "Welcome to .NET MAUI Popover Sample...!")]
    public partial class PopoverSample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PopoverSample"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ControlsSampleViewModel"/>.</param>
        public PopoverSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
            this.ViewModel.Title = "Popover Sample";
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The PopoutButtonButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void PopoutButtonButton_Clicked(object sender, EventArgs e)
        {
            this.ButtonPopover.Hide();
            Debug.WriteLine("Hiding the ButtonPopover");
        }

        /// <summary>
        /// The PopoutLabelButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void PopoutLabelButton_Clicked(object sender, EventArgs e)
        {
            this.LabelPopover.Hide();
            Debug.WriteLine("Hiding the LabelPopover");
        }

        #endregion
    }
}