// <copyright file="LabeledContentView.IFontElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using LibraryTen.Extensions;
    using Microsoft.Maui.Controls.Internals;

    /// <summary>
    /// Defines the <see cref="LabeledContentView" />.
    /// </summary>
    public partial class LabeledContentView : ContentView, IFontElement
    {
        #region Fields

        /// <summary>
        /// Defines the FontAttributesProperty.
        /// </summary>
        public static readonly BindableProperty FontAttributesProperty =
            FontElement.FontAttributesProperty;

        /// <summary>
        /// Defines the FontAutoScalingEnabledProperty.
        /// </summary>
        public static readonly BindableProperty FontAutoScalingEnabledProperty =
            FontElement.FontAutoScalingEnabledProperty;

        /// <summary>
        /// the font family property.
        /// </summary>
        public static readonly BindableProperty FontFamilyProperty = FontElement.FontFamilyProperty;

        /// <summary>
        /// the bindable property.
        /// </summary>
        public static readonly BindableProperty FontSizeProperty = FontElement.FontSizeProperty;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the FontAttributes.
        /// </summary>
        public FontAttributes FontAttributes
        {
            get
            {
                return (FontAttributes)this.GetValue(FontAttributesProperty);
            }
            set
            {
                this.SetValue(FontAttributesProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether font auto scaling enabled.
        /// </summary>
        public bool FontAutoScalingEnabled { get => (bool)this.GetValue(FontAutoScalingEnabledProperty); set => this.SetValue(FontAutoScalingEnabledProperty, value); }

        /// <summary>
        /// Gets or sets the FontFamily.
        /// </summary>
        public string FontFamily
        {
            get
            {
                return (string)this.GetValue(FontFamilyProperty);
            }
            set
            {
                this.SetValue(FontFamilyProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the font size.
        /// </summary>
        [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
        public double FontSize
        {
            get
            {
                return (double)this.GetValue(FontSizeProperty);
            }
            set
            {
                this.SetValue(FontSizeProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The HandleFontChanged.
        /// </summary>
        private void HandleFontChanged()
        {
            this.TitleLabel.CharacterSpacing = this.CharacterSpacing;
            this.TitleLabel.FontAutoScalingEnabled = this.FontAutoScalingEnabled;
            this.TitleLabel.FontAttributes = this.FontAttributes;
            this.TitleLabel.FontFamily = this.FontFamily;
            this.TitleLabel.FontSize = this.FontSize;

            this.TitleLabel.Handler?.UpdateValue(nameof(ITextStyle.Font));

            this.MaxLengthHintLabel.CharacterSpacing = this.CharacterSpacing;
            this.MaxLengthHintLabel.FontAutoScalingEnabled = this.FontAutoScalingEnabled;
            this.MaxLengthHintLabel.FontAttributes = this.FontAttributes;
            this.MaxLengthHintLabel.FontFamily = this.FontFamily;
            this.MaxLengthHintLabel.FontSize = this.FontSize;

            this.MaxLengthHintLabel.Handler?.UpdateValue(nameof(ITextStyle.Font));

            this.InvalidateMeasureInternal(InvalidationTrigger.MeasureChanged);
        }

        /// <summary>
        /// Font size default value creator.
        /// </summary>
        /// <returns>a double containing the font size default value creator.</returns>
        double IFontElement.FontSizeDefaultValueCreator()
        {
            return this.GetDefaultFontSize();
        }

        /// <summary>
        /// on the font attributes changed.
        /// </summary>
        /// <param name="oldValue">the font attributes.</param>
        /// <param name="newValue">the font attributes.</param>
        void IFontElement.OnFontAttributesChanged(FontAttributes oldValue, FontAttributes newValue)
        {
            this.HandleFontChanged();
        }

        /// <summary>
        /// on the font auto scaling enabled changed.
        /// </summary>
        /// <param name="oldValue">the old value.</param>
        /// <param name="newValue">the new value.</param>
        void IFontElement.OnFontAutoScalingEnabledChanged(bool oldValue, bool newValue)
        {
            this.HandleFontChanged();
        }

        /// <summary>
        /// on the font family changed.
        /// </summary>
        /// <param name="oldValue">the old value.</param>
        /// <param name="newValue">the new value.</param>
        void IFontElement.OnFontFamilyChanged(string oldValue, string newValue)
        {
            this.HandleFontChanged();
        }

        /// <summary>
        /// on the font size changed.
        /// </summary>
        /// <param name="oldValue">the old value.</param>
        /// <param name="newValue">the new value.</param>
        void IFontElement.OnFontSizeChanged(double oldValue, double newValue)
        {
            this.HandleFontChanged();
        }

        #endregion
    }
}