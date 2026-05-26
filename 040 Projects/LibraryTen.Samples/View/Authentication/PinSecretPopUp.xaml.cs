// <copyright file="PinSecretPopUp.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace HourTracker.View.Authentication
{
    /// <summary>
    /// Defines the <see cref="PinSecretPopUp" />.
    /// </summary>
    public partial class PinSecretPopUp : MVVMBase.View.BasePopupPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PinSecretPopUp"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="PinSecretViewModel"/>.</param>
        public PinSecretPopUp(PinSecretViewModel viewModel)
           : base(viewModel)
        {
            this.InitializeComponent();
        }

        #endregion
    }
}