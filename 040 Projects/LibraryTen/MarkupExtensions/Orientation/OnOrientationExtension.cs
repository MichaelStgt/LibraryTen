// <copyright file="OnOrientationExtension.cs" company="Behr, Michael">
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
    /// Defines the <see cref="OnOrientationExtension" />.
    /// </summary>
    [ContentProperty(nameof(Default))]
    [AcceptEmptyServiceProvider]
    public class OnOrientationExtension : IMarkupExtension<BindingBase>
    {
        /// <summary>
        /// The view.
        /// </summary>
        private Page? page;

        /// <summary>
        /// Initializes static members of the <see cref="OnOrientationExtension"/> class.
        /// </summary>
        static OnOrientationExtension()
        {
            DeviceDisplay.MainDisplayInfoChanged += (_, _) => WeakReferenceMessenger.Default.Send(new OrientationChangedMessage());
        }

        /// <summary>
        /// Gets or sets the view.
        /// </summary>
        /// <value>A <see cref="Page"/>.</value>
        public Page? Page
        {
            get
            {
                return this.page;
            }

            set
            {
                this.page = value;

                if (value != null)
                {
                    value.SizeChanged += (s, e) => WeakReferenceMessenger.Default.Send(new OrientationChangedMessage());
                }
            }
        }

        /// <summary>
        /// Gets or sets the Default.
        /// </summary>
        required public object Default
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Landscape.
        /// </summary>
        public object? Landscape
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Portrait.
        /// </summary>
        public object? Portrait
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the TypeConverter.
        /// </summary>
        public Type? TypeConverter
        {
            get; set;
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="BindingBase"/>.</returns>
        public BindingBase ProvideValue(IServiceProvider serviceProvider)
        {
            TypeConverter? typeConverter = this.TypeConverter != null ? (TypeConverter?)Activator.CreateInstance(this.TypeConverter) : null;

            var orientationSource = new OnOrientationSource { DefaultValue = typeConverter?.ConvertFromInvariantString((string)this.Default) ?? this.Default };
            orientationSource.PortraitValue = this.Portrait == null ? orientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Portrait) ?? this.Portrait;
            orientationSource.LandscapeValue = this.Landscape == null ? orientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Landscape) ?? this.Landscape;
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = nameof(OnOrientationSource.Value),
                Source = orientationSource,
            };
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider) => this.ProvideValue(serviceProvider);

        /// <summary>
        /// Defines the <see cref="OrientationChangedMessage" />.
        /// </summary>
        public class OrientationChangedMessage
        {
        }
    }
}