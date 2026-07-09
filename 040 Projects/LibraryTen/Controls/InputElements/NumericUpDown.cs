// <copyright file="NumericUpDown.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Windows.Input;

    /// <summary>
    /// Numeric input with decrement and increment buttons.
    /// </summary>
    public class NumericUpDown : Grid
    {
        private const string PointerOverVisualState = "PointerOver";

        public static readonly BindableProperty AutoSelectProperty =
            BindableProperty.Create(nameof(AutoSelect), typeof(bool), typeof(NumericUpDown), false);

        public static readonly BindableProperty ButtonBackgroundColorProperty =
            BindableProperty.Create(nameof(ButtonBackgroundColor), typeof(Color), typeof(NumericUpDown), Colors.Transparent, propertyChanged: UpdateButtonStyle);

        public static readonly BindableProperty ButtonTextColorProperty =
            BindableProperty.Create(nameof(ButtonTextColor), typeof(Color), typeof(NumericUpDown), Colors.Black, propertyChanged: UpdateButtonStyle);

        public static readonly BindableProperty DecrementCommandProperty =
            BindableProperty.Create(nameof(DecrementCommand), typeof(ICommand), typeof(NumericUpDown));

        public static readonly BindableProperty DecrementCommandParameterProperty =
            BindableProperty.Create(nameof(DecrementCommandParameter), typeof(object), typeof(NumericUpDown));

        public static readonly BindableProperty IncrementCommandProperty =
            BindableProperty.Create(nameof(IncrementCommand), typeof(ICommand), typeof(NumericUpDown));

        public static readonly BindableProperty IncrementCommandParameterProperty =
            BindableProperty.Create(nameof(IncrementCommandParameter), typeof(object), typeof(NumericUpDown));

        public static readonly BindableProperty IsDecrementButtonVisibleProperty =
            BindableProperty.Create(nameof(IsDecrementButtonVisible), typeof(bool), typeof(NumericUpDown), true, propertyChanged: UpdateButtonVisibility);

        public static readonly BindableProperty IsEntryEnabledProperty =
            BindableProperty.Create(nameof(IsEntryEnabled), typeof(bool), typeof(NumericUpDown), true, propertyChanged: UpdateEntryEnabled);

        public static readonly BindableProperty IsIncrementButtonVisibleProperty =
            BindableProperty.Create(nameof(IsIncrementButtonVisible), typeof(bool), typeof(NumericUpDown), true, propertyChanged: UpdateButtonVisibility);

        public static readonly BindableProperty MaxValueProperty =
            BindableProperty.Create(nameof(MaxValue), typeof(int), typeof(NumericUpDown), int.MaxValue, propertyChanged: CoerceValue);

        public static readonly BindableProperty MinValueProperty =
            BindableProperty.Create(nameof(MinValue), typeof(int), typeof(NumericUpDown), int.MinValue, propertyChanged: CoerceValue);

        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(nameof(Value), typeof(int), typeof(NumericUpDown), 0, BindingMode.TwoWay, propertyChanged: ValueChanged);

        private readonly Button? decrementButton;

        private readonly ExtendedEntry? valueEntry;

        private readonly Button? incrementButton;

        private bool isPointerOverButton;

        private Button? pointerOverButton;

        private Color? normalButtonBackgroundColor;

        private Color? normalButtonTextColor;

        public NumericUpDown()
        {
            this.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            this.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            this.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

            this.decrementButton = new Button
            {
                Text = "-",
                Padding = 0,
                CornerRadius = 0,
                MinimumHeightRequest = 36,
                MinimumWidthRequest = 32,
            };
            this.decrementButton.Clicked += (_, _) => this.ExecuteStep(-1, this.DecrementCommand, this.DecrementCommandParameter);
            this.AddButtonVisualStateHandlers(this.decrementButton);

            this.valueEntry = new ExtendedEntry
            {
                AutoSelect = this.AutoSelect,
                HorizontalOptions = LayoutOptions.Fill,
                HorizontalTextAlignment = TextAlignment.Center,
                IsEnabled = this.IsEntryEnabled,
                IsNumeric = true,
                Keyboard = Keyboard.Numeric,
                Margin = new Thickness(-1, 0),
                MaximumDecimalPlaces = 0,
                MinimumHeightRequest = 36,
                MinimumWidthRequest = 32,
                VerticalOptions = LayoutOptions.Center,
            };
            this.valueEntry.SetBinding(ExtendedEntry.ValueProperty, new Binding(nameof(this.Value), source: this, mode: BindingMode.TwoWay));

            this.incrementButton = new Button
            {
                Text = "+",
                Padding = 0,
                CornerRadius = 0,
                MinimumHeightRequest = 36,
                MinimumWidthRequest = 32,
            };
            this.incrementButton.Clicked += (_, _) => this.ExecuteStep(1, this.IncrementCommand, this.IncrementCommandParameter);
            this.AddButtonVisualStateHandlers(this.incrementButton);

            this.Add(this.decrementButton, 0, 0);
            this.Add(this.valueEntry, 1, 0);
            this.Add(this.incrementButton, 2, 0);
            this.ApplyButtonStyle();
            this.ApplyButtonVisibility();
            this.ApplyVisualState();
        }

        public bool AutoSelect
        {
            get => (bool)this.GetValue(AutoSelectProperty);
            set => this.SetValue(AutoSelectProperty, value);
        }

        public Color ButtonBackgroundColor
        {
            get => (Color)this.GetValue(ButtonBackgroundColorProperty);
            set => this.SetValue(ButtonBackgroundColorProperty, value);
        }

        public Color ButtonTextColor
        {
            get => (Color)this.GetValue(ButtonTextColorProperty);
            set => this.SetValue(ButtonTextColorProperty, value);
        }

        public ICommand? DecrementCommand
        {
            get => (ICommand?)this.GetValue(DecrementCommandProperty);
            set => this.SetValue(DecrementCommandProperty, value);
        }

        public object? DecrementCommandParameter
        {
            get => this.GetValue(DecrementCommandParameterProperty);
            set => this.SetValue(DecrementCommandParameterProperty, value);
        }

        public ICommand? IncrementCommand
        {
            get => (ICommand?)this.GetValue(IncrementCommandProperty);
            set => this.SetValue(IncrementCommandProperty, value);
        }

        public object? IncrementCommandParameter
        {
            get => this.GetValue(IncrementCommandParameterProperty);
            set => this.SetValue(IncrementCommandParameterProperty, value);
        }

        public bool IsDecrementButtonVisible
        {
            get => (bool)this.GetValue(IsDecrementButtonVisibleProperty);
            set => this.SetValue(IsDecrementButtonVisibleProperty, value);
        }

        public bool IsEntryEnabled
        {
            get => (bool)this.GetValue(IsEntryEnabledProperty);
            set => this.SetValue(IsEntryEnabledProperty, value);
        }

        public bool IsIncrementButtonVisible
        {
            get => (bool)this.GetValue(IsIncrementButtonVisibleProperty);
            set => this.SetValue(IsIncrementButtonVisibleProperty, value);
        }

        public int MaxValue
        {
            get => (int)this.GetValue(MaxValueProperty);
            set => this.SetValue(MaxValueProperty, value);
        }

        public int MinValue
        {
            get => (int)this.GetValue(MinValueProperty);
            set => this.SetValue(MinValueProperty, value);
        }

        public int Value
        {
            get => (int)this.GetValue(ValueProperty);
            set => this.SetValue(ValueProperty, value);
        }

        protected override void OnPropertyChanged(string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == nameof(this.AutoSelect) && this.valueEntry != null)
            {
                this.valueEntry.AutoSelect = this.AutoSelect;
            }

            if (propertyName == nameof(this.IsEntryEnabled))
            {
                this.ApplyEntryEnabled();
            }

            if (propertyName == nameof(this.IsEnabled))
            {
                this.ApplyVisualState();
            }
        }

        private static void CoerceValue(BindableObject bindable, object oldValue, object newValue)
        {
            NumericUpDown control = (NumericUpDown)bindable;
            control.Value = Math.Clamp(control.Value, control.MinValue, control.MaxValue);
        }

        private static void UpdateButtonStyle(BindableObject bindable, object oldValue, object newValue)
        {
            ((NumericUpDown)bindable).ApplyButtonStyle();
        }

        private static void UpdateButtonVisibility(BindableObject bindable, object oldValue, object newValue)
        {
            ((NumericUpDown)bindable).ApplyButtonVisibility();
        }

        private static void UpdateEntryEnabled(BindableObject bindable, object oldValue, object newValue)
        {
            ((NumericUpDown)bindable).ApplyEntryEnabled();
        }

        private static void ValueChanged(BindableObject bindable, object oldValue, object newValue)
        {
            NumericUpDown control = (NumericUpDown)bindable;
            int coercedValue = Math.Clamp((int)newValue, control.MinValue, control.MaxValue);
            if (coercedValue != (int)newValue)
            {
                control.Value = coercedValue;
            }
        }

        private void ApplyButtonVisibility()
        {
            if (this.decrementButton != null)
            {
                this.decrementButton.IsVisible = this.IsDecrementButtonVisible;
            }

            if (this.incrementButton != null)
            {
                this.incrementButton.IsVisible = this.IsIncrementButtonVisible;
            }
        }

        private void ApplyButtonStyle()
        {
            if (this.decrementButton == null || this.incrementButton == null)
            {
                return;
            }

            this.decrementButton.BackgroundColor = this.ButtonBackgroundColor;
            this.incrementButton.BackgroundColor = this.ButtonBackgroundColor;
            this.decrementButton.TextColor = this.ButtonTextColor;
            this.incrementButton.TextColor = this.ButtonTextColor;

            if (this.isPointerOverButton && this.pointerOverButton != null && this.normalButtonBackgroundColor != null && this.normalButtonTextColor != null)
            {
                Button otherButton = this.pointerOverButton == this.decrementButton ? this.incrementButton : this.decrementButton;
                otherButton.BackgroundColor = this.normalButtonBackgroundColor;
                otherButton.TextColor = this.normalButtonTextColor;
            }
        }

        private void ApplyVisualState()
        {
            if (!this.IsEnabled)
            {
                VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Disabled);
                return;
            }

            VisualStateManager.GoToState(
                this,
                this.isPointerOverButton ? PointerOverVisualState : VisualStateManager.CommonStates.Normal);
        }

        private void AddButtonVisualStateHandlers(Button button)
        {
            PointerGestureRecognizer pointerGestureRecognizer = new();
            pointerGestureRecognizer.PointerEntered += this.OnButtonPointerEntered;
            pointerGestureRecognizer.PointerExited += this.OnButtonPointerExited;
            button.GestureRecognizers.Add(pointerGestureRecognizer);
        }

        private void OnButtonPointerEntered(object? sender, PointerEventArgs e)
        {
            if (sender is not Button button)
            {
                return;
            }

            if (!this.isPointerOverButton)
            {
                this.normalButtonBackgroundColor = this.ButtonBackgroundColor;
                this.normalButtonTextColor = this.ButtonTextColor;
            }

            this.isPointerOverButton = true;
            this.pointerOverButton = button;
            this.ApplyVisualState();
            this.ApplyButtonStyle();
        }

        private void OnButtonPointerExited(object? sender, PointerEventArgs e)
        {
            if (sender != this.pointerOverButton)
            {
                return;
            }

            this.isPointerOverButton = false;
            this.pointerOverButton = null;
            this.ApplyVisualState();
        }

        private void ApplyEntryEnabled()
        {
            if (this.valueEntry != null)
            {
                this.valueEntry.IsEnabled = this.IsEntryEnabled;
            }
        }

        private void ExecuteStep(int offset, ICommand? command, object? commandParameter)
        {
            if (command != null)
            {
                if (command.CanExecute(commandParameter))
                {
                    command.Execute(commandParameter);
                }

                return;
            }

            this.Value = Math.Clamp(this.Value + offset, this.MinValue, this.MaxValue);
        }
    }
}
