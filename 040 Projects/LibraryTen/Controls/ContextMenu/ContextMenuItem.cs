// <copyright file="ContextMenuItem.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="ContextMenuItem" />.
    /// </summary>
    public partial class ContextMenuItem : BindableObject
    {
        #region BackgroundColorProperty

        /// <summary>
        /// Defines the ColorProperty.
        /// </summary>
        public static readonly BindableProperty BackgroundColorProperty =
            BindableProperty.Create(
            nameof(BackgroundColor),
            typeof(Color),
            typeof(ContextMenuItem),
            defaultValue: default,
            propertyChanged: OnBackgroundColorPropertyChanged);

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        public Color BackgroundColor
        {
            get
            {
                return (Color)this.GetValue(BackgroundColorProperty);
            }

            set
            {
                this.SetValue(BackgroundColorProperty, value);
            }
        }

        /// <summary>
        /// The OnColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnBackgroundColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItem declaringType = (ContextMenuItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBackgroundColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnBackgroundColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion BackgroundColor

        #region TextColorProperty

        /// <summary>
        /// Defines the TextColorProperty.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(ContextMenuItem),
            defaultValue: default,
            propertyChanged: OnTextColorPropertyChanged);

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

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItem declaringType = (ContextMenuItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnTextColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion TextColor

        #region CommandParameterProperty

        /// <summary>
        /// Defines the CommandParameterProperty.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(ContextMenuItem),
            defaultValue: default,
            propertyChanged: OnCommandParameterPropertyChanged);

        /// <summary>
        /// Gets or sets the CommandParameter.
        /// </summary>
        public object? CommandParameter
        {
            get
            {
                return (object?)this.GetValue(CommandParameterProperty);
            }

            set
            {
                this.SetValue(CommandParameterProperty, value);
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItem declaringType = (ContextMenuItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandParameterPropertyChanged((object?)oldValue, (object?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnCommandParameterPropertyChanged(object? oldValue, object? newValue)
        {
        }

        #endregion CommandParameter

        #region Fields

        /// <summary>
        /// Defines the CommandProperty.
        /// </summary>
        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(ContextMenuItem),
            defaultValue: null,
            propertyChanged: OnCommandPropertyChanged);

        /// <summary>
        /// Defines the TextProperty.
        /// </summary>
        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(
            nameof(Text),
            typeof(string),
            typeof(ContextMenuItem),
            defaultValue: default,
            defaultBindingMode: BindingMode.Default,
            propertyChanged: OnTextPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Command.
        /// </summary>
        public ICommand Command
        {
            get
            {
                return (ICommand)this.GetValue(CommandProperty);
            }

            set
            {
                this.SetValue(CommandProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Text.
        /// </summary>
        public string Text
        {
            get
            {
                return (string)this.GetValue(TextProperty);
            }

            set
            {
                this.SetValue(TextProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItem declaringType = (ContextMenuItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTextPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItem declaringType = (ContextMenuItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTextPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Type" />.</param>
        /// <param name="newValue">The newValue<see cref="Type" />.</param>
        private void OnCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        /// <summary>
        /// The OnTextPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnTextPropertyChanged(string oldValue, string newValue)
        {
        }

        #endregion
    }
}
