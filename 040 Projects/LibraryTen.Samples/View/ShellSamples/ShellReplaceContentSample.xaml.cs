// <copyright file="ShellReplaceContentSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ShellReplaceContentSample" />.
    /// </summary>
    public partial class ShellReplaceContentSample : SampleBaseShell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellReplaceContentSample"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ShellSampleViewModel"/>.</param>
        public ShellReplaceContentSample()
            : base(new ShellSampleViewModel())
        {
            this.InitializeComponent();
            this.ViewModel?.CurrentPage = this;
            this.BindingContext = this.ViewModel;
        }

        #endregion
    }
}
