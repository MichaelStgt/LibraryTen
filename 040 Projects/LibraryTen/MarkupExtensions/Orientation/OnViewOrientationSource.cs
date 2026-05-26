// <copyright file="OnViewOrientationSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// [assembly: XmlnsDefinition("http://schemas.microsoft.com/winfx/2009/xaml", "LibraryTen.MarkupExtensions")]

namespace LibraryTen.MarkupExtensions
{
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="OnViewOrientationSource" />.
    /// </summary>
    public class OnViewOrientationSource : INotifyPropertyChanged
    {
        // Fields

        /// <summary>
        /// Defines the _defaultValue.
        /// </summary>
        private object? defaultValue;

        /// <summary>
        /// Defines the _landscapeValue.
        /// </summary>
        private object? landscapeValue;

        /// <summary>
        /// Defines the _page.
        /// </summary>
        private object? view;

        /// <summary>
        /// Defines the _portraitValue.
        /// </summary>
        private object? portraitValue;

        // Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="OnViewOrientationSource"/> class.
        /// </summary>
        public OnViewOrientationSource()
        {
        }

        // Events

        /// <summary>
        /// Defines the PropertyChanged.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        // Properties

        /// <summary>
        /// Gets or sets the DefaultValue.
        /// </summary>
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
        /// Gets or sets the LandscapeValue.
        /// </summary>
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
        /// Gets or sets the View.
        /// </summary>
        public object? View
        {
            get => this.view;
            set
            {
                this.view = value;
            }
        }

        /// <summary>
        /// Gets or sets the PortraitValue.
        /// </summary>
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
        /// Gets the Value.
        /// </summary>
        public object? Value
        {
            get
            {
                if (this.View != null && this.view is Microsoft.Maui.Controls.View view && view.Width != -1 && view.Width != -1)
                {
                    if (view.Width <= view.Height)
                    {
                        return this.PortraitValue;
                    }
                    else
                    {
                        return this.LandscapeValue;
                    }
                }

                return this.DefaultValue;
            }
        }

        /// <summary>
        /// The OnViewOrientationChanged.
        /// </summary>
        public void OnViewOrientationChanged()
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Value)));
        }
    }
}
