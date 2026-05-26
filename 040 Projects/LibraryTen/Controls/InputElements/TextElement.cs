// <copyright file="TextElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls.InputElements
{
    /// <summary>
    /// The text element.
    /// </summary>
    internal static class TextElement
    {
        #region Fields

        /// <summary>
        /// The backing store for the <see cref="ITextElement.CharacterSpacing" /> bindable property..
        /// </summary>
        public static readonly BindableProperty CharacterSpacingProperty =
            BindableProperty.Create(nameof(ITextElement.CharacterSpacing), typeof(double), typeof(ITextElement), 0.0d,
                propertyChanged: OnCharacterSpacingPropertyChanged);

        /// <summary>
        /// The backing store for the <see cref="ITextElement.TextColor" /> bindable property..
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(nameof(ITextElement.TextColor), typeof(Color), typeof(ITextElement), null,
                                    propertyChanged: OnTextColorPropertyChanged);

        /// <summary>
        /// The backing store for the <see cref="ITextElement.TextTransform" /> bindable property..
        /// </summary>
        public static readonly BindableProperty TextTransformProperty =
            BindableProperty.Create(nameof(ITextElement.TextTransform), typeof(TextTransform), typeof(ITextElement), TextTransform.Default,
                            propertyChanged: OnTextTransformPropertyChanged);

        #endregion

        #region Methods

        /// <summary>
        /// On character spacing property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnCharacterSpacingPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((ITextElement)bindable).OnCharacterSpacingPropertyChanged((double)oldValue, (double)newValue);
        }

        /// <summary>
        /// On text color property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((ITextElement)bindable).OnTextColorPropertyChanged((Color)oldValue, (Color)newValue);
        }

        /// <summary>
        /// On text transform property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnTextTransformPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((ITextElement)bindable).OnTextTransformChanged((TextTransform)oldValue, (TextTransform)newValue);
        }

        #endregion
    }
}
