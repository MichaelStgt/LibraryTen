// <copyright file="ExtendedEntry.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Globalization;
    using Microsoft.Maui.Controls;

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

        #region CornerRadiusProperty

        /// <summary>
        /// Defines the CornerRadiusProperty.
        /// </summary>
        public static readonly BindableProperty CornerRadiusProperty =
            BindableProperty.Create(
            nameof(CornerRadius),
            typeof(double),
            typeof(ExtendedEntry),
            defaultValue: -1d,
            propertyChanged: OnCornerRadiusPropertyChanged);

        /// <summary>
        /// Gets or sets the CornerRadius.
        /// </summary>
        public double CornerRadius
        {
            get
            {
                return (double)this.GetValue(CornerRadiusProperty);
            }

            set
            {
                this.SetValue(CornerRadiusProperty, value);
            }
        }

        /// <summary>
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCornerRadiusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCornerRadiusPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnCornerRadiusPropertyChanged(double oldValue, double newValue)
        {
        }

        #endregion CornerRadius


        #region Fields

        /// <summary>
        /// Defines the isValid (used for numeric input).
        /// </summary>
        private bool isValid = true;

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
        /// Defines the BorderColorProperty.
        /// </summary>
        public static readonly BindableProperty BorderColorProperty =
            BindableProperty.Create(
            nameof(BorderColor),
            typeof(Color),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnBorderColorPropertyChanged);

        /// <summary>
        /// Defines the BorderThicknessProperty.
        /// </summary>
        public static readonly BindableProperty BorderThicknessProperty =
            BindableProperty.Create(
            nameof(BorderThickness),
            typeof(Thickness),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnBorderThicknessPropertyChanged);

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
            defaultValue: -1);
        // propertyChanged: OnMaximumDecimalPlacesPropertyChanged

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

                        // declaringType.TextChanged += declaringType.ExtendedEntry_TextChanged;
                    }

                    // else
                    // {
                    //    declaringType.Keyboard = Keyboard.Default;
                    //    // declaringType.TextChanged -= declaringType.ExtendedEntry_TextChanged;
                    // }
                }
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets AutoSelect...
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
        /// Gets or sets the BorderColor
        /// Gets or sets a value indicating whether gets or sets BorderColor...
        /// </summary>
        public Color BorderColor
        {
            get
            {
                return (Color)this.GetValue(BorderColorProperty);
            }

            set
            {
                this.SetValue(BorderColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the BorderThickness
        /// Gets or sets a value indicating whether gets or sets BorderThickness...
        /// </summary>
        public Thickness BorderThickness
        {
            get
            {
                return (Thickness)this.GetValue(BorderThicknessProperty);
            }

            set
            {
                this.SetValue(BorderThicknessProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets CanCalculate..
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
        /// Gets or sets a value indicating whether gets or sets IsNumeric...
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
        /// Gets or sets a value indicating whether gets or sets MaximumDecimalPlaces...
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
        /// The OnBorderColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnBorderColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBorderColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBorderThicknessPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnBorderThicknessPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBorderThicknessPropertyChanged((Thickness)oldValue, (Thickness)newValue);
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
        /// Event that is fired on text changed if the entry can calculate is completed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ExtendedEntry_CanCalculatedCompleted(object? sender, EventArgs e)
        {
            // Todo: Implement the calculation and TryCalculate
            Debug.WriteLine("AddTryCalculateCode here. Or use the finished event");
        }

        /// <summary>
        /// Event that is fired on text changed if the entry can calculate.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The e.</param>
        private void ExtendedEntry_CanCalculateTextChanged(object? sender, TextChangedEventArgs e)
        {
            // Todo: Implement the calculation and TryCalculate
            Debug.WriteLine("AddTryCalculateCode here. Or use the finished event");
        }

        /// <summary>
        /// The ExtendedEntry_TextChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="TextChangedEventArgs"/>.</param>
        private void ExtendedEntry_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (e.OldTextValue == e.NewTextValue)
            {
                return;
            }

            try
            {
                this.ValidateNumeric(e.NewTextValue, e.OldTextValue);
                return;
                if (!string.IsNullOrWhiteSpace(e.NewTextValue))
                {
                    if (this.IsNumeric)
                    {
                        char decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();
                        char thousandSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator.ToCharArray().First();
                        this.isValid = e.NewTextValue.ToCharArray().All(x => char.IsDigit(x) /*|| checkBox == '.' || checkBox == ','*/ || x == decimalSeparator || x == decimalSeparator);

                        if (this.isValid)
                        {
                            if (this.MaximumDecimalPlaces != -1)
                            {
                                var decimalDelimiterIndex = e.NewTextValue.IndexOf(decimalSeparator);

                                var hasDecimalDelimiter = decimalDelimiterIndex >= 0;

                                var decimalPlaces = hasDecimalDelimiter
                                    ? e.NewTextValue.Substring(decimalDelimiterIndex + 1, e.NewTextValue.Length - decimalDelimiterIndex - 1).Length
                                    : 0;

                                if (decimalPlaces > this.MaximumDecimalPlaces || (this.MaximumDecimalPlaces == 0 && hasDecimalDelimiter))
                                {
                                    this.isValid = false;
                                }
                            }
                        }

                        if (!this.isValid)
                        {
                            this.Text = e.OldTextValue;
                        }
                        else
                        {
                            // Check if the newValue can be parsed to a decimal. If yes, set the Value to the newValue.
                            if (decimal.TryParse(e.NewTextValue, out decimal validValue))
                            {
                                if (this.Value != validValue)
                                {
                                    this.Value = validValue;
                                }
                            }
                        }
                    }
                }
            }
            catch (System.FormatException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ExtendedEntry_Unloaded(object? sender, EventArgs e)
        {
            this.TextChanged -= this.ExtendedEntry_TextChanged;
        }

        private void ExtendedEntry_Loaded(object? sender, EventArgs e)
        {
            this.ValidateNumeric(this.Text, this.Text.ToString(CultureInfo.CurrentCulture));
            this.TextChanged += this.ExtendedEntry_TextChanged;
        }

        internal void ValidateNumeric(string? inputValue, string oldValue)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(inputValue))
                {
                    if (this.IsNumeric)
                    {
                        char decimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();
                        char thousandSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator.ToCharArray().First();
                        char invariantDecimalSeparator = CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();
                        char invariantThousandSeparator = CultureInfo.InvariantCulture.NumberFormat.NumberGroupSeparator.ToCharArray().First();
                        // inputValue = inputValue.Replace(invariantThousandSeparator.ToString(), string.Empty).Replace(decimalSeparator, invariantDecimalSeparator);

                        this.isValid = inputValue.ToCharArray().All(x => char.IsDigit(x) || x == decimalSeparator || x == invariantDecimalSeparator);

                        if (this.isValid)
                        {
                            if (this.MaximumDecimalPlaces != -1)
                            {
                                var decimalDelimiterIndex = inputValue.IndexOf(decimalSeparator);

                                if (decimalDelimiterIndex == -1)
                                {
                                    decimalDelimiterIndex = inputValue.IndexOf(invariantDecimalSeparator);
                                }

                                var hasDecimalDelimiter = inputValue.IndexOf(decimalSeparator) >= 0 || inputValue.IndexOf(invariantDecimalSeparator) >= 0;

                                var decimalPlaces = hasDecimalDelimiter
                                    ? inputValue.Substring(decimalDelimiterIndex + 1, inputValue.Length - decimalDelimiterIndex - 1).Length
                                    : 0;

                                if (decimalPlaces > this.MaximumDecimalPlaces || (this.MaximumDecimalPlaces == 0 && hasDecimalDelimiter))
                                {
                                    //var xxx = decimalDelimiterIndex - this.MaximumDecimalPlaces;
                                    // inputValue = inputValue.Substring(0, inputValue.Length - (decimalDelimiterIndex - this.MaximumDecimalPlaces));

                                    this.isValid = false;
                                }
                            }
                        }

                        if (!this.isValid)
                        {
                            this.Text = oldValue;
                        }
                        else
                        {
                            // Check if the newValue can be parsed to a decimal. If yes, set the Value to the newValue.
                            // if (decimal.TryParse(inputValue.Replace(CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator, "."), out decimal validValue))
                            // inputValue = inputValue.Replace(decimalSeparator, '.').Replace(invariantDecimalSeparator, '.');
                            if (decimal.TryParse(inputValue/*.ToString(CultureInfo.InvariantCulture)*/, out decimal validValue))
                            {
                                if (this.Value != validValue)
                                {
                                    this.Value = validValue;
                                }
                            }
                        }
                    }
                }
            }
            catch (System.FormatException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        ///// <summary>
        ///// Extended entry is numeric text changed.
        ///// </summary>
        ///// <param name="sender">The sender.</param>
        ///// <param name="e">The E.</param>
        // private void ExtendedEntryIsNumeric_TextChanged(object? sender, TextChangedEventArgs e)
        // {
        //    if (!string.IsNullOrWhiteSpace(e.NewTextValue))
        //    {
        //        char DecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();

        // bool isValid = e.NewTextValue.ToCharArray().All(checkBox => char.IsDigit(checkBox) /*|| checkBox == '.' || checkBox == ','*/ || checkBox == DecimalSeparator);

        // if (!isValid)
        //        {
        //            this.Text = e.OldTextValue;
        //        }
        //        //else
        //        //{
        //        //    if(this.MaximumDecimalPlaces > 0)
        //        //    {
        //        //    var decimalDelimeterIndex = e.NewTextValue.IndexOf(DecimalSeparator);
        //        //    var hasDecimalDelimeter = decimalDelimeterIndex >= 0;

        // //    var decimalPlaces = hasDecimalDelimeter
        //        //            ? e.NewTextValue.Substring(decimalDelimeterIndex + 1, e.NewTextValue.Length - decimalDelimeterIndex - 1).Length
        //        //            : 0;

        // //        if (decimalPlaces > this.MaximumDecimalPlaces)
        //        //        {
        //        //            this.Text = e.OldTextValue;
        //        //        }
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    if (this.IsFocused)
        //        //    {
        //        //        this.Text = e.NewTextValue.ToString();
        //        //    }
        //        //    else
        //        //    {
        //        //        this.Text = e.NewTextValue.ConvertTo<decimal>().ToString(this.CustomFormat);
        //        //    }
        //        //}

        // // ((Entry)sender).Text = isValid ? args.NewTextValue : args.NewTextValue.Remove(args.NewTextValue.Length - 1);
        //    }
        // }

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
        /// The OnBorderColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnBorderColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        /// <summary>
        /// The OnBorderThicknessPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Thickness" />.</param>
        /// <param name="newValue">The newValue<see cref="Thickness" />.</param>
        private void OnBorderThicknessPropertyChanged(Thickness oldValue, Thickness newValue)
        {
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
                this.TextChanged += this.ExtendedEntry_CanCalculateTextChanged;
                this.Completed += this.ExtendedEntry_CanCalculatedCompleted;
            }
            else
            {
                this.TextChanged -= this.ExtendedEntry_CanCalculateTextChanged;
                this.Completed -= this.ExtendedEntry_CanCalculatedCompleted;
            }
        }

        #endregion
    }
}