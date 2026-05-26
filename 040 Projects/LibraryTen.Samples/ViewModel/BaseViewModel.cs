// <copyright file="ObservableViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using MVVMBaseTen.Common;

    /// <summary>
    /// Defines the <see cref="ObservableViewModel" />.
    /// </summary>
    [QueryProperty(nameof(Title), "Title")]
    [QueryProperty(nameof(Description), "Description")]
    public abstract partial class ObservableViewModel : ObservableObject, ISingletonDependency
    {
        #region Fields

        /// <summary>
        /// Defines the title.
        /// </summary>
        private string? title = "Default title ... to be replaced";

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservableViewModel"/> class.
        /// </summary>
        public ObservableViewModel()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [ObservableProperty]
        public partial string? Description
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string? Title
        {
            get
            {
                return this.title;
            }
            set
            {
                this.title = value;
                this.OnPropertyChanged();
            }
        }

        #endregion
    }
}
