// <copyright file="ShellDefaultSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ShellDefaultSample" />.
    /// </summary>
    public partial class ShellDefaultSample : SampleBaseShell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellDefaultSample"/> class.
        /// </summary>
        public ShellDefaultSample()
            : base(new ShellSampleViewModel())
        {
            this.InitializeComponent();
            base.ViewModel?.CurrentPage = this;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellDefaultSample"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ShellSampleViewModel"/>.</param>
        public ShellDefaultSample(ShellSampleViewModel viewModel)
            : base(viewModel)
        {
            this.InitializeComponent();
        }

        #endregion
    }
}
