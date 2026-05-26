// <copyright file="OnViewOrientationExtension.cs" company="Behr, Michael">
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
    /// Defines the <see cref="OnViewOrientationExtension" />.
    /// </summary>
    [ContentProperty(nameof(Default))]
    [AcceptEmptyServiceProvider]
    public class OnViewOrientationExtension : IMarkupExtension<BindingBase>
    {
        /// <summary>
        /// The view.
        /// </summary>
        private Microsoft.Maui.Controls.View? view;

        /// <summary>
        /// Initializes static members of the <see cref="OnViewOrientationExtension"/> class.
        /// </summary>
        static OnViewOrientationExtension()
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
        /// Gets or sets the View.
        /// </summary>
        public Microsoft.Maui.Controls.View? View
        {
            get
            {
                return this.view;
            }

            set
            {
                this.view = value;

                if (value != null)
                {
                    // view.SizeChanged += (s, e) => WeakReferenceMessenger.Default.Send(new ViewOrientationChangedMessage());
                    value.SizeChanged += this.View_SizeChanged;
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
        private OnViewOrientationSource? ViewOrientationSource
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

            this.ViewOrientationSource = new OnViewOrientationSource { DefaultValue = typeConverter?.ConvertFromInvariantString((string)this.Default) ?? this.Default };
            this.ViewOrientationSource.PortraitValue = this.Portrait == null ? this.ViewOrientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Portrait) ?? this.Portrait;
            this.ViewOrientationSource.LandscapeValue = this.Landscape == null ? this.ViewOrientationSource.DefaultValue : typeConverter?.ConvertFromInvariantString((string)this.Landscape) ?? this.Landscape;
            this.ViewOrientationSource.View = this.View;

            return new Binding
            {
                Mode = BindingMode.OneWay,
                Path = nameof(OnViewOrientationSource.Value),
                Source = this.ViewOrientationSource,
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
        /// Views size changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void View_SizeChanged(object? sender, EventArgs e)
        {
            this.ViewOrientationSource?.OnViewOrientationChanged();
        }
    }
}