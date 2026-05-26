// <copyright file="ExtendedEntry.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="ExtendedEntry" />.
    /// this is a copy of the sample in
    /// maui-net7.0\src\Controls\samples\Controls.Sample\Controls\BordelessEntry\
    /// </summary>
    /// <summary>
    /// Defines the <see cref="ExtendedEntry" />.
    /// this is a copy of the sample in
    /// maui-net7.0\src\Controls\samples\Controls.Sample\Controls\BordelessEntry\
    /// </summary>
    /// <summary>
    /// Defines the <see cref="ExtendedEntry" />.
    /// </summary>
    public partial class ExtendedEntry : Entry, IEntry
    {
        #region Fields

        ///// <summary>
        ///// Defines the isValid (used for numeric input).
        ///// </summary>
        //private bool isValid = true;

        /// <summary>
        /// Defines the AutoSelectProperty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
        public static readonly BindableProperty AutoSelectProperty =
            BindableProperty.Create(
            nameof(AutoSelect),
            typeof(bool),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnAutoSelectPropertyChanged);

        /// <summary>
        /// Defines the CanCalculateProperty.
        /// </summary>
        public static readonly BindableProperty CanCalculateProperty =
            BindableProperty.Create(
            nameof(CanCalculate),
            typeof(bool),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnCanCalculatePropertyChanged);

        /// <summary>
        /// Defines the IsNumericProperty.
        /// </summary>
        public static readonly BindableProperty IsNumericProperty =
            BindableProperty.Create(
            nameof(IsNumeric),
            typeof(bool),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnIsNumericPropertyChanged);

        /// <summary>
        /// Defines the MaximumDecimalPlacesProperty.
        /// </summary>
        public static readonly BindableProperty MaximumDecimalPlacesProperty =
            BindableProperty.Create(
            nameof(MaximumDecimalPlaces),
            typeof(int),
            typeof(ExtendedEntry),
            defaultValue: -1,
            propertyChanged: OnMaximumDecimalPlacesPropertyChanged);

        private static void OnMaximumDecimalPlacesPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMaximumDecimalPlacesPropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        private void OnMaximumDecimalPlacesPropertyChanged(int oldValue, int newValue)
        {
            //if (!this.IsNumeric)
            //{
            //    this.IsNumeric = true;
            //}
        }

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(decimal),
            typeof(ExtendedEntry),
            defaultValue: default,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnValuePropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets AutoSelect.
        /// </summary>
        public bool AutoSelect
        {
            get
            {
                return (bool)this.GetValue(AutoSelectProperty);
            }

            set
            {
                this.SetValue(AutoSelectProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets CanCalculate.
        /// </summary>
        public bool CanCalculate
        {
            get
            {
                return (bool)this.GetValue(CanCalculateProperty);
            }

            set
            {
                this.SetValue(CanCalculateProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets IsNumeric.
        /// </summary>
        public bool IsNumeric
        {
            get
            {
                return (bool)this.GetValue(IsNumericProperty);
            }

            set
            {
                this.SetValue(IsNumericProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the MaximumDecimalPlaces
        /// Gets or sets a value indicating whether gets or sets MaximumDecimalPlaces.
        /// </summary>
        public int MaximumDecimalPlaces
        {
            get
            {
                return (int)this.GetValue(MaximumDecimalPlacesProperty);
            }

            set
            {
                this.SetValue(MaximumDecimalPlacesProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public decimal Value
        {
            get
            {
                return (decimal)this.GetValue(ValueProperty);
            }

            set
            {
                this.SetValue(ValueProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnAutoSelectPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnAutoSelectPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnAutoSelectPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCanCalculatePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnCanCalculatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCanCalculatePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsNumericPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIsNumericPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;
            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    if ((bool)newValue == true)
                    {
                        declaringType.Keyboard = Keyboard.Numeric;
                    }
                }
            }
        }

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((decimal)oldValue, (decimal)newValue);
                }
            }
        }

        /// <summary>
        /// The OnAutoSelectPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnAutoSelectPropertyChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                this.Focused += this.ExtendedEntryAutoSelect_Focused;
            }
            else
            {
                this.Focused -= this.ExtendedEntryAutoSelect_Focused;
            }
        }

        /// <summary>
        /// The OnCanCalculatePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnCanCalculatePropertyChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                // this.TextChanged += this.ExtendedEntry_CanCalculateTextChanged;
                this.Completed += this.ExtendedEntry_CanCalculatedCompleted;
            }
            else
            {
                // this.TextChanged -= this.ExtendedEntry_CanCalculateTextChanged;
                this.Completed -= this.ExtendedEntry_CanCalculatedCompleted;
            }
        }

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private void OnValuePropertyChanged(decimal oldValue, decimal newValue)
        {
            // bool isValid = decimal.TryParse((this.Text == null || this.Text == string.Empty) ? "0" : this.Text, out decimal validValue);
            bool isValid = decimal.TryParse((this.Text == null || this.Text == string.Empty) ? "0" : this.Text, out decimal validValue);
            // bool isValid = decimal.TryParse(this.Text, out decimal validValue);

            if (isValid && newValue != validValue)
            {
                base.Text = newValue.ToString();
            }
        }

        #endregion
    }
}
