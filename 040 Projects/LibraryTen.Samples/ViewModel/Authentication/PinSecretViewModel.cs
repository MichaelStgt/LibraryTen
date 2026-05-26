// <copyright file="PinSecretViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System.Text.RegularExpressions;
    using System.Windows.Input;
    using CommunityToolkit.Maui;
    using CommunityToolkit.Maui.Core;
    using MVVMBase.Input;

    /// <summary>
    /// Defines the <see cref="PinSecretViewModel" />.
    /// </summary>
    public class PinSecretViewModel : MVVMBase.ViewModel.BaseViewModel
    {
        #region Fields

        /// <summary>
        /// Defines the isPinConfirmationValid.
        /// </summary>
        private bool isPinConfirmationValid = false;

        /// <summary>
        /// Defines the isPinValid.
        /// </summary>
        private bool isPinValid = false;

        /// <summary>
        /// Defines the pinSecret.
        /// </summary>
        private string? pinSecret;

        /// <summary>
        /// Defines the pinSecretConfirm.
        /// </summary>
        private string? pinSecretConfirm;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PinSecretViewModel"/> class.
        /// </summary>
        /// <param name="popupService">The popupService<see cref="IPopupService"/>.</param>
        public PinSecretViewModel(IPopupService? popupService = default)
        {
            this.PopupService = popupService;

            this.CancelCommand = new Command(async (o) =>
            {
                await this.PopupService?.ClosePopupAsync(null);
            });

            this.OKCommand = new AsyncRelayCommand(
            execute: async () =>
            {
                await this.PopupService?.ClosePopupAsync(this.PinSecret);
            },
            canExecute: () =>
            {
                return this.IsPinValid && this.IsPinConfirmationValid;
            });

            this.PinSecret = string.Empty;
            this.PinSecretConfirm = string.Empty;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CancelCommand.
        /// </summary>
        public ICommand CancelCommand
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the OKCommand.
        /// </summary>
        public AsyncRelayCommand OKCommand
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsPinConfirmationValid.
        /// </summary>
        public bool IsPinConfirmationValid
        {
            get
            {
                return this.isPinConfirmationValid;
            }

            set
            {
                this.SetProperty(ref this.isPinConfirmationValid, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsPinValid.
        /// </summary>
        public bool IsPinValid
        {
            get
            {
                return this.isPinValid;
            }

            set
            {
                this.SetProperty(ref this.isPinValid, value);
            }
        }

        /// <summary>
        /// Gets or sets the PinSecret.
        /// </summary>
        public string? PinSecret
        {
            get
            {
                return this.pinSecret;
            }

            set
            {
                this.SetProperty(ref this.pinSecret, value);
                this.ValidatePinSecret();
            }
        }

        /// <summary>
        /// Gets or sets the PinSecretConfirm.
        /// </summary>
        public string? PinSecretConfirm
        {
            get
            {
                return this.pinSecretConfirm;
            }

            set
            {
                this.SetProperty(ref this.pinSecretConfirm, value);
                this.ValidatePinSecret();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ValidatePinSecret.
        /// </summary>
        private void ValidatePinSecret()
        {
            bool isValid = Regex.IsMatch(this.PinSecret, @"^[a-zA-Z0-9]*$")
                && this.PinSecret != string.Empty
                && this.PinSecret.Length >= 4;

            this.IsPinValid = isValid;

            this.IsPinConfirmationValid = this.isPinValid && this.PinSecret.Equals(this.PinSecretConfirm);

            this.OKCommand.NotifyCanExecuteChanged();
        }

        #endregion
    }
}
