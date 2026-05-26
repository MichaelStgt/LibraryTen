// <copyright file="LabeledContentView.ITextElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using LibraryTen.Controls.InputElements;

    /// <summary>
    /// Defines the <see cref="LabeledContentView" />.
    /// </summary>
    public partial class TabView : ContentView, ITextElement
    {
        /// <summary>
        /// The UpdateFormsText.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="textTransform">The textTransform<see cref="TextTransform"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public virtual string UpdateFormsText(string source, TextTransform textTransform)
        {
            return Microsoft.Maui.Controls.Internals.TextTransformUtilities.GetTransformedText(source, textTransform);
            // return Microsoft.Maui.Controls.Internals.TextTransformUtilites.GetTransformedText(source, textTransform);
        }

        #region Fields

        /// <summary>
        /// the character spacing property.
        /// </summary>
        public static readonly BindableProperty CharacterSpacingProperty =
            TextElement.CharacterSpacingProperty;

        /// <summary>
        /// Defines the TextColorProperty.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            TextElement.TextColorProperty;

        /// <summary>
        /// Defines the TextTransformProperty.
        /// </summary>
        public static readonly BindableProperty TextTransformProperty =
            TextElement.TextTransformProperty;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CharacterSpacing.
        /// </summary>
        public double CharacterSpacing
        {
            get
            {
                return (double)this.GetValue(TextElement.CharacterSpacingProperty);
            }
            set
            {
                this.SetValue(TextElement.CharacterSpacingProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TextColor.
        /// </summary>
        public Color TextColor
        {
            get
            {
                return (Color)this.GetValue(TextElement.TextColorProperty);
            }
            set
            {
                this.SetValue(TextElement.TextColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TextTransform.
        /// </summary>
        public TextTransform TextTransform
        {
            get
            {
                return (TextTransform)this.GetValue(TextTransformProperty);
            }
            set
            {
                this.SetValue(TextTransformProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCharacterSpacingPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double"/>.</param>
        /// <param name="newValue">The newValue<see cref="double"/>.</param>
        void ITextElement.OnCharacterSpacingPropertyChanged(double oldValue, double newValue)
        {
            //if (this.isRendered)
            //{
            //    this.TabItemCollection.ForEach(fe => fe.TabItemLabel.CharacterSpacing = newValue);
            //}

            this.HandleFontChanged();
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color"/>.</param>
        /// <param name="newValue">The newValue<see cref="Color"/>.</param>
        void ITextElement.OnTextColorPropertyChanged(Color oldValue, Color newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.ForEach(fe => fe.TabItemLabel.TextColor = newValue);
            }

            //foreach (var item in this.TabItemCollection)
            //{
            //    // item.TabItemLabel.TextColor = newValue;
            //    this.UpdateLabelVisual(item);
            //}
        }

        /// <summary>
        /// The OnTextTransformChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="TextTransform"/>.</param>
        /// <param name="newValue">The newValue<see cref="TextTransform"/>.</param>
        void ITextElement.OnTextTransformChanged(TextTransform oldValue, TextTransform newValue)
        {
            foreach (var item in this.TabItemCollection)
            {
                item.TabItemLabel.Text = this.UpdateFormsText(item.Title, newValue);
                this.InvalidateMeasureInternal(Microsoft.Maui.Controls.Internals.InvalidationTrigger.MeasureChanged);
                // this.UpdateLabelVisual(item);
            }
        }

        #endregion
    }
}