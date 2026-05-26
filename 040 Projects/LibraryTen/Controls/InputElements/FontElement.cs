// <copyright file="FontElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Internals;

    /// <summary>
    /// Defines the <see cref="FontElement" />.
    /// </summary>
    internal static class FontElement
    {
        #region Fields

        /// <summary>
        /// Defines the FontAttributesProperty.
        /// </summary>
        public static readonly BindableProperty FontAttributesProperty =
            BindableProperty.Create("FontAttributes", typeof(FontAttributes), typeof(IFontElement), FontAttributes.None,
                                    propertyChanged: OnFontAttributesChanged);

        /// <summary>
        /// Defines the FontAutoScalingEnabledProperty.
        /// </summary>
        public static readonly BindableProperty FontAutoScalingEnabledProperty =
            BindableProperty.Create("FontAutoScalingEnabled", typeof(bool), typeof(IFontElement), true,
                                    propertyChanged: OnFontAutoScalingEnabledChanged);

        /// <summary>
        /// Defines the FontFamilyProperty.
        /// </summary>
        public static readonly BindableProperty FontFamilyProperty =
            BindableProperty.Create("FontFamily", typeof(string), typeof(IFontElement), default(string),
                                    propertyChanged: OnFontFamilyChanged);

        /// <summary>
        /// Defines the FontSizeProperty.
        /// </summary>
        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create("FontSize", typeof(double), typeof(IFontElement), 0d,
                                    propertyChanged: OnFontSizeChanged,
                                    defaultValueCreator: FontSizeDefaultValueCreator);

        #endregion Fields

        #region Methods

        /// <summary>
        /// The FontSizeDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        private static object FontSizeDefaultValueCreator(BindableObject bindable)
            => ((IFontElement)bindable).FontSizeDefaultValueCreator();

        /// <summary>
        /// The OnFontAttributesChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnFontAttributesChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IFontElement)bindable).OnFontAttributesChanged((FontAttributes)oldValue, (FontAttributes)newValue);

        /// <summary>
        /// The OnFontAutoScalingEnabledChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnFontAutoScalingEnabledChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IFontElement)bindable).OnFontAutoScalingEnabledChanged((bool)oldValue, (bool)newValue);

        /// <summary>
        /// The OnFontFamilyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnFontFamilyChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IFontElement)bindable).OnFontFamilyChanged((string)oldValue, (string)newValue);

        /// <summary>
        /// The OnFontSizeChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnFontSizeChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IFontElement)bindable).OnFontSizeChanged((double)oldValue, (double)newValue);

        #endregion Methods
    }
}