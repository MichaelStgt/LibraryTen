// <copyright file="ColorSampleViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    //using CommunityToolkit.Mvvm.ComponentModel;
    //using CommunityToolkit.Mvvm.Input;

    /// <summary>
    /// Defines the <see cref="ColorSampleViewModel" />.
    /// </summary>
    public partial class ColorSampleViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ColorSampleViewModel"/> class.
        /// </summary>
        public ColorSampleViewModel()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the SampleText.
        /// </summary>
        [ObservableProperty]
        public partial string? SampleText
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void Sample()
        {
        }

        #endregion
    }
}
