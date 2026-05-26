// <copyright file="ShellDefaultTemplateSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ShellDefaultTemplateSample" />.
    /// </summary>
    public partial class ShellDefaultTemplateSample : SampleBaseShell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellDefaultTemplateSample"/> class.
        /// </summary>
        public ShellDefaultTemplateSample()
            : base(new ShellSampleViewModel())
        {
            this.InitializeComponent();
            this.ViewModel?.CurrentPage = this;
            this.BindingContext = this.ViewModel;
        }

        #endregion
    }
}
