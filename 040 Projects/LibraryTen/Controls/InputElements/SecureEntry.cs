// <copyright file="SecureEntry.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using LibraryTen.Extensions.Cryptography;

    /// <summary>
    /// Defines the <see cref="SecureEntry" />.
    /// </summary>
    public partial class SecureEntry : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the EncryptedValueProperty.
        /// </summary>
        public static readonly BindableProperty EncryptedValueProperty =
            BindableProperty.Create(nameof(EncryptedValue), typeof(string), typeof(SecureEntry), defaultBindingMode: BindingMode.TwoWay);

        /// <summary>
        /// Defines the EncryptionKeyProperty.
        /// </summary>
        public static readonly BindableProperty EncryptionKeyProperty =
            BindableProperty.Create(nameof(EncryptionKey), typeof(string), typeof(SecureEntry), "DefaultKey");

        /// <summary>
        /// Defines the internalEntry.
        /// </summary>
        private readonly Entry internalEntry;

        /// <summary>
        /// Defines the spinner.
        /// </summary>
        private readonly ActivityIndicator spinner;

        /// <summary>
        /// Defines the cts.
        /// </summary>
        private CancellationTokenSource? cts;

        /// <summary>
        /// Defines the closedEyeImageSource.
        /// </summary>
        private readonly FontImageSource closedEyeImageSource;

        /// <summary>
        /// Defines the openEyeImageSource.
        /// </summary>
        private readonly FontImageSource openEyeImageSource;

        /// <summary>
        /// Defines the toggleButton.
        /// </summary>
        private readonly ImageButton toggleButton = new ImageButton();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureEntry"/> class.
        /// </summary>
        public SecureEntry()
        {
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star)); // Entry
            // grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto)); // Spinner
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto)); // Eye Icon

            this.internalEntry = new Entry { IsPassword = true, VerticalOptions = LayoutOptions.Center };
            this.internalEntry.TextChanged += this.OnTextChanged;

            this.spinner = new ActivityIndicator { IsRunning = false, HeightRequest = 24, WidthRequest = 24, Color = Colors.OrangeRed };

            this.openEyeImageSource = new FontImageSource
            {
                FontFamily = LibraryTen.Resources.MaterialDesignIcons.FontFamily, // Ensure this font family is defined in your project
                Glyph = LibraryTen.Resources.MaterialDesignIcons.Eye, // Unicode for eye icon in MaterialDesignIcons
                Size = 20,
                Color = Colors.Gray
            };

            this.closedEyeImageSource = new FontImageSource
            {
                FontFamily = LibraryTen.Resources.MaterialDesignIcons.FontFamily, // Ensure this font family is defined in your project
                Glyph = LibraryTen.Resources.MaterialDesignIcons.EyeClosed, // Unicode for eye icon in MaterialDesignIcons
                Size = 20,
                Color = Colors.Gray
            };

            this.toggleButton = new ImageButton
            {
                Source = this.openEyeImageSource,
                HeightRequest = 20,
                WidthRequest = 20,
                Margin = new Thickness(5, 0)
            };

            this.internalEntry.IsPassword = true;
            this.SwitchImageSource(this.toggleButton);

            this.toggleButton.Clicked += (s, e) =>
            {
                this.internalEntry.IsPassword = !this.internalEntry.IsPassword;
                this.SwitchImageSource(this.toggleButton);
            };

            grid.Add(this.internalEntry, 0);
            grid.AddWithSpan(this.spinner, 0, 0, 1, 2);
            grid.Add(this.toggleButton, 1);

            this.Content = grid;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the EncryptedValue.
        /// </summary>
        public string? EncryptedValue
        {
            get => (string)this.GetValue(EncryptedValueProperty);
            set => this.SetValue(EncryptedValueProperty, value);
        }

        /// <summary>
        /// Gets or sets the EncryptionKey.
        /// </summary>
        public string EncryptionKey
        {
            get => (string)this.GetValue(EncryptionKeyProperty); set => this.SetValue(EncryptionKeyProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The FinishProcessing.
        /// </summary>
        private void FinishProcessing()
        {
            this.spinner.IsRunning = false;
            this.spinner.IsVisible = false;
        }

        //public SecureEntry(bool oldValue)
        //{
        //    // Layout: Entry with a Spinner overlayed on the right side
        //    var grid = new Grid();
        //    grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        //    grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

        //    _internalEntry = new Entry { Placeholder = "Enter secure data..." };
        //    _internalEntry.TextChanged += OnTextChanged;

        //    _spinner = new ActivityIndicator
        //    {
        //        IsRunning = false,
        //        IsVisible = false,
        //        HeightRequest = 20,
        //        WidthRequest = 20,
        //        Margin = new Thickness(0, 0, 10, 0),
        //        VerticalOptions = LayoutOptions.Center,
        //        Color = Colors.Grey
        //    };

        //    grid.Add(_internalEntry, 0);
        //    grid.Add(_spinner, 1);

        //    Content = grid;
        //}

        /// <summary>
        /// The OnTextChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="TextChangedEventArgs"/>.</param>
        private void OnTextChanged(object? sender, TextChangedEventArgs e)
        {
            this.cts?.Cancel();
            this.cts = new CancellationTokenSource();
            var token = this.cts.Token;

            // Immediately show the spinner to give user feedback
            this.spinner.IsVisible = true;
            this.spinner.IsRunning = true;

            Task.Run(async () =>
            {
                try
                {
                    // while debugging, use a longer delay to simulate slower typing
                    int delay = System.Diagnostics.Debugger.IsAttached ? 1000 : 100;
                    await Task.Delay(delay, token);

                    // await Task.Delay(500, token); // Debounce delay

                    if (token.IsCancellationRequested)
                    {
                        return;
                    }

                    // Heavy AES operation (600k iterations)
                    var encrypted = e.NewTextValue.Encrypt(this.EncryptionKey);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.EncryptedValue = encrypted;
                        this.FinishProcessing();
                    });
                }
                catch (OperationCanceledException) { }
                catch (Exception)
                {
                    MainThread.BeginInvokeOnMainThread(this.FinishProcessing);
                }
            }, token);
        }

        /// <summary>
        /// The SwitchImageSource.
        /// </summary>
        /// <param name="button">The button<see cref="ImageButton"/>.</param>
        private void SwitchImageSource(ImageButton button)
        {
            if (this.internalEntry.IsPassword)
            {
                button.Source = this.closedEyeImageSource;
            }
            else
            {
                button.Source = this.openEyeImageSource;
            }
        }

        #endregion
    }
}
