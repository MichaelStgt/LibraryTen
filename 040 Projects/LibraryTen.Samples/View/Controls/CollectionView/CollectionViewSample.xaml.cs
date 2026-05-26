// <copyright file="CollectionViewSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="CollectionViewSample" />.
    /// </summary>
    [Attributes.SampleInfo("Custom Collection View", "This is a custom Collection View Sample Page that displays the capabilities of the Collection View like long pressing items, multiple selection. Beneth, it contains a converter inside the DataTemplate to colorize Even and Odd rows depending on the result of a Func<object, bool>.")]
    public partial class CollectionViewSample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionViewSample"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="PersonalInformationViewModel"/>.</param>
        public CollectionViewSample(PersonalInformationViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the ViewModel.
        /// </summary>
        public PersonalInformationViewModel? ViewModel => this.BindingContext as PersonalInformationViewModel;

        #endregion

        #region Methods

        /// <summary>
        /// The Button_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void Button_Clicked(object sender, EventArgs e)
        {
            if (this.BindingContext is PersonalInformationViewModel personalInformationViewModel)
            {
                personalInformationViewModel.SelectedItem = default;
            }
        }

        #endregion
    }
}
