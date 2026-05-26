// <copyright file="OnDisplayOrientationSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// [assembly: XmlnsDefinition("http://schemas.microsoft.com/winfx/2009/xaml", "LibraryTen.MarkupExtensions")]

namespace LibraryTen.MarkupExtensions
{
    using System.ComponentModel;
    using LibraryTen.Messaging;

    /// <summary>
    /// The on device orientation source.
    /// </summary>
    public class OnDisplayOrientationSource : INotifyPropertyChanged
    {
        /// <summary>
        /// The default value.
        /// </summary>
        private object? defaultValue;

        /// <summary>
        /// The landscape value.
        /// </summary>
        private object? landscapeValue;

        /// <summary>
        /// The portrait value.
        /// </summary>
        private object? portraitValue;

        /// <summary>
        /// Initializes a new instance of the <see cref="OnDisplayOrientationSource"/> class.
        /// </summary>
        public OnDisplayOrientationSource()
        {
            WeakReferenceMessenger.Default.Register<OnDisplayOrientationSource, OnDisplayOrientationExtension.DeviceOrientationChangedMessage>(this, this.OnOrientationChanged);
        }

        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        /// <value>An object.</value>
        public object? DefaultValue
        {
            get => this.defaultValue;
            set
            {
                this.defaultValue = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
            }
        }

        /// <summary>
        /// Gets or sets the landscape value.
        /// </summary>
        /// <value>An object.</value>
        public object? LandscapeValue
        {
            get => this.landscapeValue;
            set
            {
                this.landscapeValue = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
            }
        }

        /// <summary>
        /// Gets or sets the portrait value.
        /// </summary>
        /// <value>An object.</value>
        public object? PortraitValue
        {
            get => this.portraitValue;
            set
            {
                this.portraitValue = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
            }
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <value>An object.</value>
        public object? Value
        {
            get
            {
                return DeviceDisplay.MainDisplayInfo.Orientation switch
                {
                    DisplayOrientation.Portrait => this.PortraitValue ?? this.DefaultValue,
                    DisplayOrientation.Landscape => this.LandscapeValue ?? this.DefaultValue,
                    _ => this.DefaultValue
                };
            }
        }

        /// <summary>
        /// On orientation changed.
        /// </summary>
        /// <param name="r">The R.</param>
        /// <param name="m">The M.</param>
        private void OnOrientationChanged(OnDisplayOrientationSource r, OnDisplayOrientationExtension.DeviceOrientationChangedMessage m)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
        }
    }
}
