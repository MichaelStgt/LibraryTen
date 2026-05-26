// <copyright file="ShellLockedSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.LicenseTestApplication.ViewModel;

    /// <summary>
    /// Defines the <see cref="ShellLockedSample" />.
    /// </summary>
    public partial class ShellLockedSample : SampleBaseShell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellLockedSample"/> class.
        /// </summary>
        public ShellLockedSample() : base(new ShellSampleViewModel())
        {
            this.InitializeComponent();
            this.ViewModel?.CurrentPage = this;
            this.ViewModel?.FlyoutBehavior = FlyoutBehavior.Locked;
            this.BindingContext = this.ViewModel;
            ShellEvents.FlyoutStateChanged += this.ShellEvents_FlyoutStateChanged;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ShellEvents_FlyoutStateChanged.
        /// </summary>
        private void ShellEvents_FlyoutStateChanged()
        {
            if (this.FlyoutBehavior == FlyoutBehavior.Flyout)
            {
                this.FlyoutIsPresented = false;
            }
        }

        #endregion
    }
}
