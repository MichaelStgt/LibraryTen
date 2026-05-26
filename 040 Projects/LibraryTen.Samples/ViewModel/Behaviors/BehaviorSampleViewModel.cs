// <copyright file="BehaviorSampleViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Samples.Model;

    /// <summary>
    /// Defines the <see cref="BehaviorSampleViewModel" />.
    /// </summary>
    public partial class BehaviorSampleViewModel : ObservableViewModel
    {
        [ObservableProperty]
        public partial int ClickCount
        {
            get; private set;
        }

        [RelayCommand]
        void Increment()
        {
            this.ClickCount++;
        }

        [RelayCommand]
        void IncrementWithArgs(EventArgs eventArgs)
        {
            this.ClickCount++;
        }

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BehaviorSampleViewModel"/> class.
        /// </summary>
        public BehaviorSampleViewModel()
        {

        }

        #endregion

    }
}
