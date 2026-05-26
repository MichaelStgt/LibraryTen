// <copyright file="SecureEntryViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using LibraryTen.Extensions.Cryptography;

    /// <summary>
    /// Defines the <see cref="SecureEntryViewModel" />.
    /// </summary>
    public class SecureEntryViewModel : ObservableViewModel
    {
        #region Fields

        /// <summary>
        /// Defines the debounceCts.
        /// </summary>
        private CancellationTokenSource? debounceCts;

        /// <summary>
        /// Defines the encryptedResult.
        /// </summary>
        private string? encryptedResult;

        /// <summary>
        /// Defines the myDatabaseProperty.
        /// </summary>
        private string myDatabaseProperty = "Initial Value";

        /// <summary>
        /// Defines the plainText.
        /// </summary>
        private string? plainText;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the EncryptedResult.
        /// </summary>
        public string? EncryptedResult
        {
            get => this.encryptedResult; private set => this.SetProperty(ref this.encryptedResult, value);
        }

        /// <summary>
        /// Gets or sets the MyDatabaseProperty.
        /// </summary>
        public string MyDatabaseProperty
        {
            get => this.myDatabaseProperty; set => this.SetProperty(ref this.myDatabaseProperty, value);
        }

        /// <summary>
        /// Gets or sets the PlainText.
        /// </summary>
        public string? PlainText
        {
            get => this.plainText;
            set
            {
                if (this.SetProperty(ref this.plainText, value))
                {
                    // Every time the user types, restart the debounce timer
                    this.DebounceEncryption();
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The DebounceEncryption.
        /// </summary>
        private void DebounceEncryption()
        {
            // Cancel the previous pending encryption
            this.debounceCts?.Cancel();
            this.debounceCts = new CancellationTokenSource();

            var token = this.debounceCts.Token;

            // Run the task on a background thread
            Task.Run(async () =>
            {
                try
                {
                    int delay = System.Diagnostics.Debugger.IsAttached ? 1000 : 100;
                    await Task.Delay(delay, token);

                    // Wait 500ms after the last keystroke
                    // await Task.Delay(500, token);

                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    // Perform the heavy 600k iteration encryption off-thread
                    var result = this.PlainText?.Encrypt("MySecretKey");

                    // Update the property (MAUI handles the UI thread marshaling for bindings)
                    this.EncryptedResult = result;
                }
                catch (OperationCanceledException)
                {
                }
            }, token);
        }

        #endregion
    }
}
