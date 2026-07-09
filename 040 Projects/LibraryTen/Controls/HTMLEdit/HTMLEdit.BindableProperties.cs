namespace LibraryTen.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public partial class HTMLEdit
    {
        /// <summary>
        /// Defines the HTMLTextProperty.
        /// </summary>
        public static readonly BindableProperty HTMLTextProperty =
            BindableProperty.Create(
            nameof(HTMLText),
            typeof(string),
            typeof(HTMLEdit),
            defaultValue: string.Empty,
            propertyChanged: OnHTMLTextPropertyChanged);

        /// <summary>
        /// Gets or sets the HTMLText.
        /// </summary>
        public string? HTMLText
        {
            get
            {
                return (string?)this.GetValue(HTMLTextProperty);
            }

            set
            {
                this.SetValue(HTMLTextProperty, value);
            }
        }
        /// <summary>
        /// The OnHTMLTextPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnHTMLTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            HTMLEdit declaringType = (HTMLEdit)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnHTMLTextPropertyChanged((string?)oldValue, (string?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnHTMLTextPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private async void OnHTMLTextPropertyChanged(string? oldValue, string? newValue)
        {
        }

    }
}
