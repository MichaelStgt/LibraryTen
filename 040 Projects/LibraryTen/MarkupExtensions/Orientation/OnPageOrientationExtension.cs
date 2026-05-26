// <copyright file="OnPageOrientationExtension.cs" company="Behr, Michael">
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
    /// Defines the <see cref="OnPageOrientationExtension" />.
    /// this is a solution based on this source:
    /// https://www.cayas.de/en/blog/responsive-layouts-for-dotnet-maui/
    /// C:\Repos\040 MauiNet9\Library\030 Samples\_DeviceOrientationMarkup\ResponsiveMarkupExtensionSample\GlobalSuppressions.cs
    /// </summary>
    [ContentProperty(nameof(Default))]
    [AcceptEmptyServiceProvider]
    public class OnPageOrientationExtension : IMarkupExtension<BindingBase>
    {
        /// <summary>
        /// The view.
        /// </summary>
        private Page? page;

        /// <summary>
        /// Initializes static members of the <see cref="OnPageOrientationExtension"/> class.
        /// </summary>
        static OnPageOrientationExtension()
        {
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
        /// Gets or sets the Page.
        /// </summary>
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
                    // view.SizeChanged += (s, e) => WeakReferenceMessenger.Default.Send(new PageOrientationChangedMessage());
                    value.SizeChanged += this.Page_SizeChanged;
                }
            }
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
        /// Gets or sets the view orientation source1.
        /// </summary>
        private OnPageOrientationSource? PageOrientationSource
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

            this.PageOrientationSource = new OnPageOrientationSource { DefaultValue = typeConverter?.ConvertFromInvariantString((string)this.Default) ?? this.Default };
            this.PageOrientationSource.PortraitValue = this.Portrait == null ? this.PageOrientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Portrait) ?? this.Portrait;
            this.PageOrientationSource.LandscapeValue = this.Landscape == null ? this.PageOrientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Landscape) ?? this.Landscape;
            this.PageOrientationSource.Page = this.Page;

            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = nameof(OnPageOrientationSource.Value),
                Source = this.PageOrientationSource,
            };
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        object IMarkupExtension.ProvideValue(IServiceProvider serviceProvider)
        {
            return this.ProvideValue(serviceProvider);
        }

        /// <summary>
        /// Pages size changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void Page_SizeChanged(object? sender, EventArgs e)
        {
            this.PageOrientationSource?.OnPageOrientationChanged();
        }
    }
}
