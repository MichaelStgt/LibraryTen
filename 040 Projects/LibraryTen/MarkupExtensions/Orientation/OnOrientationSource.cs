// <copyright file="OnOrientationSource.cs" company="Behr, Michael">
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
    /// The on orientation source.
    /// 
    /// </summary>
    public class OnOrientationSource : INotifyPropertyChanged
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
        /// Initializes a new instance of the <see cref="OnOrientationSource"/> class.
        /// </summary>
        public OnOrientationSource()
        {
            WeakReferenceMessenger.Default.Register<OnOrientationSource, OnOrientationExtension.OrientationChangedMessage>(this, this.OnOrientationChanged);
        }

        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Gets or sets the default value.
        /// </summary>
        /// <value>An <see langword="object"/>.</value>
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
        /// <value>An <see langword="object"/>.</value>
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
        /// <value>An <see langword="object"/>.</value>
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
        /// <value>An <see langword="object"/>.</value>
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
        /// <param name="r">The <see cref="OnOrientationSource"/>.</param>
        /// <param name="m">The <see cref="OnOrientationExtension.OrientationChangedMessage"/>.</param>
        private void OnOrientationChanged(OnOrientationSource r, OnOrientationExtension.OrientationChangedMessage m)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
        }
    }
}
