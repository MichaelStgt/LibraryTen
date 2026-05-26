// <copyright file="CustomCollectionView.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="CustomCollectionView" />.
    /// </summary>
    public partial class CustomCollectionView : Microsoft.Maui.Controls.CollectionView
    {
        /// <summary>
        /// Defines the ItemLongPressCommandProperty.
        /// </summary>
        public static readonly BindableProperty ItemLongPressCommandProperty =
            BindableProperty.Create(
            nameof(ItemLongPressCommand),
            typeof(ICommand),
            typeof(CustomCollectionView),
            defaultValue: default,
            propertyChanged: OnItemLongPressCommandPropertyChanged);

        /// <summary>
        /// The OnItemLongPressCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnItemLongPressCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemLongPressCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnItemLongPressCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommand" />.</param>
        /// <param name="newValue">The newValue<see cref="ICommand" />.</param>
        private void OnItemLongPressCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        /// <summary>
        /// The OnHeaderSelected.
        /// </summary>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="visualChild">The visualChild<see cref="View"/>.</param>
        private void OnItemLongPressed(object? parameter, View visualChild)
        {
            bool? x = this.ItemLongPressCommand?.CanExecute(parameter);
            //if (this.ItemLongPressCommand?.CanExecute(parameter) == true)
            if (x == true)
            {
                this.ItemLongPressCommand?.Execute(parameter);
            }

            if (this.SelectionMode == SelectionMode.Single)
            {
                // VisualElement visualChild = this.Children.FirstOrDefault(w => w.BindingContext == parameter);

                // Do not need to do anything else than setting the SelectedItem
                // The Standard CustomCollectionView will do the rest for us

                // this.SelectedItem = this.SelectedItem != parameter ? parameter : null;

                if (this.SelectedItem != parameter)
                {
                    // this.SelectedItem = parameter;
                    this.Children.ForEach(fe => VisualStateManager.GoToState((VisualElement)fe, VisualStateManager.CommonStates.Normal));
                    VisualStateManager.GoToState(visualChild, VisualStateManager.CommonStates.Selected);
                }
                else
                {
                    // this.SelectedItem = null;
                    VisualStateManager.GoToState(visualChild, VisualStateManager.CommonStates.Normal);
                }
            }

            if (this.SelectionMode == SelectionMode.Multiple)
            {
                bool itemSelected = this.SelectedItems.Any(a => a == parameter);

                // if (item != null)
                if (itemSelected)
                {
                    this.SelectedItems.Remove(parameter);

                    // VisualElement? visualChild = this.Children.FirstOrDefault(w => w.BindingContext == parameter);
                    VisualStateManager.GoToState(visualChild, VisualStateManager.CommonStates.Normal);
                }
                else
                {
                    this.SelectedItems.Add(parameter);

                    foreach (var o in this.SelectedItems.ToList())
                    {
                        // VisualElement? visualChild = this.Children.FirstOrDefault(w => w.BindingContext == o);
                        VisualStateManager.GoToState(visualChild, VisualStateManager.CommonStates.Selected);
                    }
                }
            }
        }


        #region GroupLongPressedCommandProperty

        /// <summary>
        /// Defines the GroupLongPressedCommandProperty.
        /// </summary>
        public static readonly BindableProperty GroupLongPressedCommandProperty =
            BindableProperty.Create(
            nameof(GroupLongPressedCommand),
            typeof(ICommand),
            typeof(CustomCollectionView),
            defaultValue: default,
            propertyChanged: OnGroupLongPressedCommandPropertyChanged);

        /// <summary>
        /// Gets or sets the GroupLongPressedCommand.
        /// </summary>
        public ICommand GroupLongPressedCommand
        {
            get
            {
                return (ICommand)this.GetValue(GroupLongPressedCommandProperty);
            }

            set
            {
                this.SetValue(GroupLongPressedCommandProperty, value);
            }
        }

        /// <summary>
        /// The OnGroupLongPressedCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnGroupLongPressedCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnGroupLongPressedCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnGroupLongPressedCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommand" /></param>
        /// <param name="newValue">The newValue<see cref="ICommand" /></param>
        private void OnGroupLongPressedCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        #endregion GroupLongPressedCommand


        #region Fields

        /// <summary>
        /// Defines the GroupSelectionChangedCommandParameterProperty.
        /// </summary>
        public static readonly BindableProperty GroupSelectionChangedCommandParameterProperty =
            BindableProperty.Create(
            nameof(GroupSelectionChangedCommandParameter),
            typeof(object),
            typeof(CustomCollectionView),
            defaultValue: default,
            propertyChanged: OnGroupSelectionChangedCommandParameterPropertyChanged);

        /// <summary>
        /// Defines the GroupSelectionChangedCommandProperty.
        /// </summary>
        public static readonly BindableProperty GroupSelectionChangedCommandProperty =
            BindableProperty.Create(
            nameof(GroupSelectionChangedCommand),
            typeof(ICommand),
            typeof(CustomCollectionView),
            defaultValue: default,
            propertyChanged: OnGroupSelectionChangedCommandPropertyChanged);

        /// <summary>
        /// Defines the HoveredAnimationDurationProperty.
        /// </summary>
        public static readonly BindableProperty HoveredAnimationDurationProperty = BindableProperty.Create(nameof(HoveredAnimationDuration), typeof(int), typeof(CustomCollectionView), 0);

        /// <summary>
        /// Defines the HoveredAnimationEasingProperty.
        /// </summary>
        public static readonly BindableProperty HoveredAnimationEasingProperty = BindableProperty.Create(nameof(HoveredAnimationEasing), typeof(Easing), typeof(CustomCollectionView));

        /// <summary>
        /// Defines the HoveredBackgroundColorProperty.
        /// </summary>
        public static readonly BindableProperty HoveredBackgroundColorProperty = BindableProperty.Create(nameof(HoveredBackgroundColor), typeof(Color), typeof(CustomCollectionView));

        /// <summary>
        /// Defines the HoveredColorOpacityProperty.
        /// </summary>
        public static readonly BindableProperty HoveredColorOpacityProperty = BindableProperty.Create(nameof(HoveredColorOpacity), typeof(double), typeof(CustomCollectionView), 1.0);

        /// <summary>
        /// Defines the HoveredScaleProperty.
        /// </summary>
        public static readonly BindableProperty HoveredScaleProperty = BindableProperty.Create(nameof(HoveredScale), typeof(double), typeof(CustomCollectionView), 1.0);



        /// <summary>
        /// Defines the LongPressDurationProperty.
        /// </summary>
        public static readonly BindableProperty LongPressDurationProperty =
            BindableProperty.Create(
            nameof(LongPressDuration),
            typeof(int),
            typeof(CustomCollectionView),
            defaultValue: 500,
            propertyChanged: OnLongPressDurationPropertyChanged);

        /// <summary>
        /// Defines the SelectedGroupProperty.
        /// </summary>
        public static readonly BindableProperty SelectedGroupProperty =
            BindableProperty.Create(
            nameof(SelectedGroup),
            typeof(object),
            typeof(CustomCollectionView),
            defaultValue: default,
            propertyChanged: OnSelectedGroupPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the GroupSelectionChangedCommand.
        /// </summary>
        public ICommand GroupSelectionChangedCommand
        {
            get
            {
                return (ICommand)this.GetValue(GroupSelectionChangedCommandProperty);
            }

            set
            {
                this.SetValue(GroupSelectionChangedCommandProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the GroupSelectionChangedCommandParameter.
        /// </summary>
        public object GroupSelectionChangedCommandParameter
        {
            get
            {
                return (object)this.GetValue(GroupSelectionChangedCommandParameterProperty);
            }

            set
            {
                this.SetValue(GroupSelectionChangedCommandParameterProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the HoveredAnimationDuration.
        /// </summary>
        public int HoveredAnimationDuration
        {
            get
            {
                return (int)this.GetValue(HoveredAnimationDurationProperty);
            }
            set
            {
                this.SetValue(HoveredAnimationDurationProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the HoveredAnimationEasing.
        /// </summary>
        public Easing? HoveredAnimationEasing
        {
            get
            {
                return (Easing)this.GetValue(HoveredAnimationEasingProperty);
            }
            set
            {
                this.SetValue(HoveredAnimationEasingProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the HoveredBackgroundColor.
        /// </summary>
        public Color? HoveredBackgroundColor
        {
            get
            {
                return (Color)this.GetValue(HoveredBackgroundColorProperty);
            }
            set
            {
                this.SetValue(HoveredBackgroundColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the HoveredColorOpacity.
        /// </summary>
        public double HoveredColorOpacity
        {
            get
            {
                return (double)this.GetValue(HoveredColorOpacityProperty);
            }
            set
            {
                this.SetValue(HoveredColorOpacityProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the HoveredScale.
        /// </summary>
        public double HoveredScale
        {
            get
            {
                return (double)this.GetValue(HoveredScaleProperty);
            }
            set
            {
                this.SetValue(HoveredScaleProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ItemLongPressCommand.
        /// </summary>
        public ICommand ItemLongPressCommand
        {
            get
            {
                return (ICommand)this.GetValue(ItemLongPressCommandProperty);
            }

            set
            {
                this.SetValue(ItemLongPressCommandProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the LongPressDuration.
        /// </summary>
        public int LongPressDuration
        {
            get
            {
                return (int)this.GetValue(LongPressDurationProperty);
            }

            set
            {
                this.SetValue(LongPressDurationProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedGroup.
        /// </summary>
        public object? SelectedGroup
        {
            get
            {
                return (object?)this.GetValue(SelectedGroupProperty);
            }

            set
            {
                this.SetValue(SelectedGroupProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnGroupSelectionChangedCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnGroupSelectionChangedCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnGroupSelectionChangedCommandParameterPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnGroupSelectionChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnGroupSelectionChangedCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnGroupSelectionChangedCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }



        /// <summary>
        /// The OnLongPressDurationPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnLongPressDurationPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnLongPressDurationPropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSelectedGroupPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnSelectedGroupPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CustomCollectionView declaringType = (CustomCollectionView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSelectedGroupPropertyChanged((object?)oldValue, (object?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnGroupSelectionChangedCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private void OnGroupSelectionChangedCommandParameterPropertyChanged(object oldValue, object newValue)
        {
        }

        /// <summary>
        /// The OnGroupSelectionChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommand" />.</param>
        /// <param name="newValue">The newValue<see cref="ICommand" />.</param>
        private void OnGroupSelectionChangedCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }




        /// <summary>
        /// The OnLongPressDurationPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnLongPressDurationPropertyChanged(int oldValue, int newValue)
        {
        }

        /// <summary>
        /// The OnSelectedGroupPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private void OnSelectedGroupPropertyChanged(object? oldValue, object? newValue)
        {
        }

        #endregion
    }
}
