// <copyright file="SampleBaseShell.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="SampleBaseShell" />.
    /// </summary>
    public class SampleBaseShell : Shell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SampleBaseShell"/> class.
        /// </summary>
        public SampleBaseShell()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SampleBaseShell"/> class.
        /// </summary>
        public SampleBaseShell(ShellSampleViewModel viewModel)
        {
            this.ViewModel = viewModel;
            this.BindingContext = this.ViewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ShellSampleViewModel? ViewModel
        {
            get; set;
        }

        #endregion
    }
}
