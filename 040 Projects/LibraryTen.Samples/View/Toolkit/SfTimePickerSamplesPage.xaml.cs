// <copyright file="SfTimePickerSamplesPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="SfTimePickerSamplesPage" />.
    /// </summary>
    [Attributes.SampleInfo("SfTimePicker Sample Page", "This Page displays the SfTimePicker control.")]
    public partial class SfTimePickerSamplesPage : ContentPage, IShellNavigationTarget
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SfTimePickerSamplesPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public SfTimePickerSamplesPage(ToolkitSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
            this.TimePickerDialog.Closing += this.TimePickerDialog_Closing;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the ViewModel.
        /// </summary>
        public ToolkitSampleViewModel ViewModel => this.BindingContext as ToolkitSampleViewModel ?? throw new NullReferenceException();

        #endregion

        #region Methods

        /// <summary>
        /// The Button_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void Button_Clicked(object sender, EventArgs e)
        {
            this.TimePickerDialog.IsOpen = !this.TimePickerDialog.IsOpen;
            // this.ContentStack.IsVisible = !this.TimePickerDialog.IsOpen;
        }

        /// <summary>
        /// The TimePickerDialog_Closing.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="System.ComponentModel.CancelEventArgs"/>.</param>
        private void TimePickerDialog_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            this.ContentStack.IsVisible = true;
        }

        #endregion

        private void TimePickerDialog_OkButtonClicked(object sender, EventArgs e)
        {
            this.TimePickerDialog.IsOpen = false;
            this.ViewModel.SelectedTime = this.TimePickerDialog.SelectedTime;
            // this.ContentStack.IsVisible = true;
        }

        private void TimePickerDialog_CancelButtonClicked(object sender, EventArgs e)
        {
            this.TimePickerDialog.IsOpen = false;
            this.ViewModel.SelectedTime = null;
            // this.ContentStack.IsVisible = true;
        }
    }
}
