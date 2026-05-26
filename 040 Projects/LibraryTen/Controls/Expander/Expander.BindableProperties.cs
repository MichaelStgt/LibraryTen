// <copyright file="Expander.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.ComponentModel;
    using System.Windows.Input;
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="Expander" />.
    /// </summary>
    public partial class Expander
    {
        #region CommandParameterProperty

        /// <summary>
        /// Defines the CommandParameterProperty.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnCommandParameterPropertyChanged);

        /// <summary>
        /// Gets or sets the CommandParameter.
        /// </summary>
        public object CommandParameter
        {
            get
            {
                return (object)this.GetValue(CommandParameterProperty);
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
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandParameterPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnCommandParameterPropertyChanged(object oldValue, object newValue)
        {
        }

        #endregion CommandParameter


        #region CommandProperty

        /// <summary>
        /// Defines the CommandProperty.
        /// </summary>
        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnCommandPropertyChanged);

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
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommand" /></param>
        /// <param name="newValue">The newValue<see cref="ICommand" /></param>
        private void OnCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        #endregion Command




        #region BackgroundProperty

        /// <summary>
        /// Defines the BackgroundProperty.
        /// </summary>
        public static new readonly BindableProperty BackgroundProperty =
            BindableProperty.Create(
            nameof(Background),
            typeof(Brush),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnBackgroundPropertyChanged);

        /// <summary>
        /// Gets or sets the Background.
        /// </summary>
        [TypeConverter(typeof(BrushTypeConverter))]
        public new Brush Background
        {
            get
            {
                return (Brush)this.GetValue(BackgroundProperty);
            }

            set
            {
                this.SetValue(BackgroundProperty, value);
            }
        }

        /// <summary>
        /// The OnBackgroundPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnBackgroundPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBackgroundPropertyChanged((Brush)oldValue, (Brush)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBackgroundPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Brush" /></param>
        /// <param name="newValue">The newValue<see cref="Brush" /></param>
        private void OnBackgroundPropertyChanged(Brush oldValue, Brush newValue)
        {
            this.ContentBorder.Background = newValue;
        }

        #endregion Background


        #region BackgroundColorProperty

        /// <summary>
        /// Defines the BackgroundColorProperty.
        /// </summary>
        public static new readonly BindableProperty BackgroundColorProperty =
            BindableProperty.Create(
            nameof(BackgroundColor),
            typeof(Color),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnBackgroundColorPropertyChanged);

        /// <summary>
        /// Gets or sets the BackgroundColor.
        /// </summary>
        public new Color BackgroundColor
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
        /// The OnBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnBackgroundColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBackgroundColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnBackgroundColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ContentBorder.BackgroundColor = newValue;
            // this.Background = newValue;
        }

        #endregion BackgroundColor


        /// <summary>
        /// The OnIsExpandedPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnIsExpandedPropertyChanged(bool oldValue, bool newValue)
        {
            if (this.Content is VisualElement ve)
            {
                ve.IsVisible = newValue; // == true;
                this.ChangeVisualState();
            }
        }

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="IView" />.</param>
        /// <param name="newValue">The newValue<see cref="IView" />.</param>
        private void OnContentPropertyChanged(IView oldValue, IView newValue)
        {

            if (newValue is View view)
            {
                // XXXX
                // view.SetBinding(IsVisibleProperty, new Binding(nameof(this.IsExpanded), source: this));
                view.SetBinding(IsVisibleProperty, new Binding(nameof(this.IsExpanded), source: this));

                this.ContentContainer.Remove(oldValue);
                this.ContentContainer.SetRow(newValue, this.Direction == ExpandDirection.Down ? 1 : 0);
                this.ContentContainer.Add(newValue);
                // view.IsVisible = this.IsExpanded == true;
            }
        }

        /// <summary>
        /// Defines the IsExpandedProperty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
        public static readonly BindableProperty IsExpandedProperty =
            BindableProperty.Create(
            nameof(IsExpanded),
            typeof(bool),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnIsExpandedPropertyChanged);

        /// <summary>
        /// Gets or sets a value indicating whether IsExpanded.
        /// Gets or sets the IsExpanded.
        /// </summary>
        public bool IsExpanded
        {
            get
            {
                return (bool)this.GetValue(IsExpandedProperty);
            }

            set
            {
                this.SetValue(IsExpandedProperty, value);
            }
        }

        /// <summary>
        /// The OnIsExpandedPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIsExpandedPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsExpandedPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        bool isPointerOver;

        protected override void ChangeVisualState()
        {
            base.ChangeVisualState();

            // update our local pointer-over flag by inspecting the visual state groups
            // isPointerOver = this.IsVisualStateActive(VisualStateManager.CustomVisualStates.PointerOver);
            this.isPointerOver = this.IsVisualStateActive(CustomVisualStates.PointerOver);


            if (this.IsEnabled && !this.isPointerOver && this.IsExpanded != true)
            {
                this.GoToState(CustomVisualStates.Collapsed);
                // if (this.IsExpanded != true)
                // {
                //    // VisualStateManager.GoToState(this, "Collapsed");
                // this.GoToState(CustomVisualStates.Collapsed);
                // }
                // else
                // {
                //    // VisualStateManager.GoToState(this, "Expanded");
                //    // this.GoToState(CustomVisualStates.Expanded);
                //    this.GoToState(CustomVisualStates.Normal);
                // }
            }
        }

        //private bool IsVisualStateActive(string stateName)
        //{
        //    var groups = VisualStateManager.GetVisualStateGroups(this);
        //    if (groups == null)
        //    {
        //        return false;
        //    }

        //    foreach (var group in groups)
        //    {
        //        var current = group?.CurrentState;
        //        if (current != null && string.Equals(current.Name, stateName, StringComparison.OrdinalIgnoreCase))
        //        {
        //            return true;
        //        }
        //    }

        //    return false;
        //}

        #region Fields

        /// <summary>
        /// Defines the ContentProperty.
        /// </summary>
        public static new readonly BindableProperty ContentProperty =
            BindableProperty.Create(
            nameof(Content),
            typeof(IView),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnContentPropertyChanged);

        /// <summary>
        /// Defines the DirectionProperty.
        /// </summary>
        public static readonly BindableProperty DirectionProperty =
            BindableProperty.Create(
            nameof(Direction),
            typeof(ExpandDirection),
            typeof(Expander),
            defaultValue: ExpandDirection.Down,
            propertyChanged: OnDirectionPropertyChanged);

        /// <summary>
        /// Defines the HeaderProperty.
        /// </summary>
        public static readonly BindableProperty HeaderProperty =
            BindableProperty.Create(
            nameof(Header),
            typeof(View),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnHeaderPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Content.
        /// </summary>
        public new IView Content
        {
            get
            {
                return (IView)this.GetValue(ContentProperty);
            }

            set
            {
                this.SetValue(ContentProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Direction.
        /// </summary>
        public ExpandDirection Direction
        {
            get
            {
                return (ExpandDirection)this.GetValue(DirectionProperty);
            }

            set
            {
                this.SetValue(DirectionProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Header.
        /// </summary>
        public View Header
        {
            get
            {
                return (View)this.GetValue(HeaderProperty);
            }

            set
            {
                this.SetValue(HeaderProperty, value);
            }
        }



        #endregion

        #region Methods



        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnContentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPropertyChanged((IView)oldValue, (IView)newValue);
                }
            }
        }

        /// <summary>
        /// The OnDirectionPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnDirectionPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnDirectionPropertyChanged((ExpandDirection)oldValue, (ExpandDirection)newValue);
                }
            }
        }

        /// <summary>
        /// The OnHeaderPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnHeaderPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnHeaderPropertyChanged((View)oldValue, (View)newValue);
                }
            }
        }

        /// <summary>
        /// The OnDirectionPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ExpandDirection" />.</param>
        /// <param name="newValue">The newValue<see cref="ExpandDirection" />.</param>
        private void OnDirectionPropertyChanged(ExpandDirection oldValue, ExpandDirection newValue)
        {
            if (this.Header != null && this.Content != null)
            {
                this.ContentContainer.SetRow(this.Header, newValue == ExpandDirection.Down ? 0 : 1);
                this.ContentContainer.SetRow(this.Content, newValue == ExpandDirection.Down ? 1 : 0);
            }
        }

        #endregion
    }
}
