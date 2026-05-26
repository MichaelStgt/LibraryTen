// <copyright file="ShellContentStyling.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ShellContentStyling" />.
    /// </summary>
    public partial class ShellContentStyling : SampleBaseShell
    {
        #region Constructors

        public ShellContentStyling()
            : base(new ShellSampleViewModel())
        {
            this.InitializeComponent();
            base.ViewModel?.CurrentPage = this;
            this.BindingContext = this.ViewModel;
        }

        #endregion
    }
}
