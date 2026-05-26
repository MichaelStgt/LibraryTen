// <copyright file="ExtendedShellContent.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{

    /// <summary>
    /// Defines the <see cref="ExtendedShellContent" />.
    /// https://stackoverflow.com/questions/72310632/how-to-apply-style-to-the-certain-item-in-net-maui
    /// </summary>
    public class ExtendedShellContent : ShellContent, IShellContentController, IElementController, IVisualTreeElement
    {

        #region SubTitleProperty

        /// <summary>
        /// Defines the SubTitleProperty.
        /// </summary>
        public static readonly BindableProperty SubTitleProperty =
            BindableProperty.Create(
            nameof(SubTitle),
            typeof(string),
            typeof(ExtendedShellContent),
            defaultValue: default,
            propertyChanged: OnSubTitlePropertyChanged);

        /// <summary>
        /// Gets or sets the SubTitle.
        /// </summary>
        public string? SubTitle
        {
            get
            {
                return (string?)this.GetValue(SubTitleProperty);
            }

            set
            {
                this.SetValue(SubTitleProperty, value);
            }
        }

        /// <summary>
        /// The OnSubTitlePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSubTitlePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedShellContent declaringType = (ExtendedShellContent)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSubTitlePropertyChanged((string?)oldValue, (string?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSubTitlePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" /></param>
        /// <param name="newValue">The newValue<see cref="string" /></param>
        private void OnSubTitlePropertyChanged(string? oldValue, string? newValue)
        {
        }

        #endregion SubTitle


        #region Fields

        /// <summary>
        /// Defines the TextColorProperty.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(ShellContent),
            defaultValue: Colors.Black,
            propertyChanged: OnTextColorPropertyChanged);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedShellContent"/> class.
        /// </summary>
        public ExtendedShellContent()
        {
            this.ChildAdded += this.ExtendedShellContent_ChildAdded;
            this.PropertyChanged += this.ExtendedShellContent_PropertyChanged;
        }

        private void ExtendedShellContent_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Debug.WriteLine(e.PropertyName);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the TextColor.
        /// </summary>
        public Color TextColor
        {
            get
            {
                return (Color)this.GetValue(TextColorProperty);
            }

            set
            {
                this.SetValue(TextColorProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedShellContent declaringType = (ExtendedShellContent)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The ExtendedShellContent_ChildAdded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="ElementEventArgs"/>.</param>
        private void ExtendedShellContent_ChildAdded(object? sender, ElementEventArgs e)
        {
            // Debug.WriteLine($"ExtendedShellContent_ChildAdded, Type of sender: {sender?.GetType().Name}");
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnTextColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion
    }
}