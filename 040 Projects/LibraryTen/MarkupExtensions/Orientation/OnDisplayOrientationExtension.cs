// <copyright file="OnDisplayOrientationExtension.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// [assembly: XmlnsDefinition("MarkupExtensions", "LibraryTen.MarkupExtensions")]

namespace LibraryTen.MarkupExtensions
{
    using System.ComponentModel;
    using LibraryTen.Messaging;

    /// <summary>
    /// Defines the <see cref="OnDisplayOrientationExtension" />.
    /// </summary>
    [ContentProperty(nameof(Default))]
    [AcceptEmptyServiceProvider]
    public class OnDisplayOrientationExtension : IMarkupExtension<BindingBase>
    {
        /// <summary>
        /// Initializes static members of the <see cref="OnDisplayOrientationExtension"/> class.
        /// </summary>
        static OnDisplayOrientationExtension()
        {
            DeviceDisplay.MainDisplayInfoChanged += static (_, _) => WeakReferenceMessenger.Default.Send(new DeviceOrientationChangedMessage());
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
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
            var typeConverter = this.TypeConverter != null ? (TypeConverter)Activator.CreateInstance(this.TypeConverter) : null;
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.

            var orientationSource = new OnDisplayOrientationSource { DefaultValue = typeConverter?.ConvertFromInvariantString((string)this.Default) ?? this.Default };
            orientationSource.PortraitValue = this.Portrait == null ? orientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Portrait) ?? this.Portrait;
            orientationSource.LandscapeValue = this.Landscape == null ? orientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Landscape) ?? this.Landscape;

            // var orientationSource = new OnDisplayOrientationSource { DefaultValue = this.Default };
            // orientationSource.PortraitValue = this.Portrait == null ? orientationSource.DefaultValue : this.Portrait;
            // orientationSource.LandscapeValue = this.Landscape == null ? orientationSource.DefaultValue : this.Landscape;
            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = nameof(OnDisplayOrientationSource.Value),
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
        /// Defines the <see cref="DeviceOrientationChangedMessage" />.
        /// </summary>
        public class DeviceOrientationChangedMessage
        {
        }
    }
}