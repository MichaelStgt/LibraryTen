// <copyright file="ExtendedEntry.Validation.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Globalization;

    /// <summary>
    /// Defines the <see cref="ExtendedEntry" />.
    /// </summary>
    public partial class ExtendedEntry
    {

        #region AllowEmptyValueProperty

        /// <summary>
        /// Defines the AllowEmptyValueProperty.
        /// </summary>
        public static readonly BindableProperty AllowEmptyValueProperty =
            BindableProperty.Create(
            nameof(AllowEmptyValue),
            typeof(bool),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnAllowEmptyValuePropertyChanged);

        /// <summary>
        /// Gets or sets the AllowEmptyValue.
        /// </summary>
        public bool AllowEmptyValue
        {
            get
            {
                return (bool)this.GetValue(AllowEmptyValueProperty);
            }

            set
            {
                this.SetValue(AllowEmptyValueProperty, value);
            }
        }

        /// <summary>
        /// The OnAllowEmptyValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnAllowEmptyValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnAllowEmptyValuePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnAllowEmptyValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" /></param>
        /// <param name="newValue">The newValue<see cref="bool" /></param>
        private void OnAllowEmptyValuePropertyChanged(bool oldValue, bool newValue)
        {
        }

        #endregion AllowEmptyValue


        #region Methods

        /// <summary>
        /// The ValidateNumericCopilot.
        /// Todo: Think about the best way, when to validate.
        /// Right now we:
        /// - We set the IsNumeric Property to true, once the MaximumDecimalPlaces is set
        /// to something else then -1
        /// - We do only call this Method if either the IsNumeric is true or
        /// the MaximumDecimalPlaces is set to something else than -1
        /// </summary>
        /// <param name="inputValue">The inputValue<see cref="string?"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        internal void ValidateNumericCopilot(string? inputValue, string oldValue)
        {
            // do not validate, once calculation is possible
            //if (this.CanCalculate)
            //{
            //    return;
            //}

            //// do not validate, once this is not set to "IsNumeric" and the number of MaximumDecimalPlaces is set to -1
            //if (!this.IsNumeric && this.MaximumDecimalPlaces == -1)
            //{
            //    return;
            //}

            try
            {
                var trimmedInput = inputValue?.Trim() ?? string.Empty;

                // detect user typing a trailing decimal separator (e.g. "123." or "123,")
                var userHasTrailingDecimal = trimmedInput.Length > 0 && (trimmedInput.EndsWith('.') || trimmedInput.EndsWith(','));

                var normalized = inputValue.NormalizeForInvariant(); // inputValue.NormalizeForInvariant(); // NormalizeForInvariant(inputValue);

                // nothing to validate
                if (string.IsNullOrEmpty(normalized))
                {
                    if (this.AllowEmptyValue)
                    {
                        this.Value = default(decimal);
                    }

                    // this.Text = string.Empty;

                    // Todo: carefully test these, as we do want to allow the user to clear the field (which results in empty string) without restoring old value, but if they enter something invalid (e.g. just a "-" or ".") we want to restore old value if it is valid numeric.
                    return;
                }

                // Try parse normalized using invariant culture (decimal separator = '.')
                if (!decimal.TryParse(normalized, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
                {
                    // not numeric -> restore oldValue if it is a valid numeric (preserve formatting),
                    // otherwise clear
                    var normalizedOld = oldValue.NormalizeForInvariant(); // NormalizeForInvariant(oldValue);
                    if (!string.IsNullOrEmpty(normalizedOld) &&
                        decimal.TryParse(normalizedOld, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var oldParsed))
                    {
                        this.Text = oldValue;
                        if (this.Value != oldParsed)
                        {
                            this.Value = oldParsed;
                        }

                        return;
                    }

                    this.Text = string.Empty;
                    return;
                }

                // count decimal places in the normalized invariant string
                var dotIndex = normalized.IndexOf('.');
                var decimalPlaces = dotIndex >= 0 ? normalized.Length - dotIndex - 1 : 0;

                // If the value exceeds allowed decimal places, truncate the fractional part
                if (this.MaximumDecimalPlaces >= 0 && decimalPlaces > this.MaximumDecimalPlaces)
                {
                    if (dotIndex >= 0)
                    {
                        var keepLength = dotIndex + 1 + this.MaximumDecimalPlaces;
                        if (keepLength < normalized.Length)
                        {
                            var truncated = normalized.Substring(0, keepLength);
                            if (decimal.TryParse(truncated, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var truncatedValue))
                            {
                                if (this.Value != truncatedValue)
                                {
                                    this.Value = truncatedValue;
                                }

                                // display truncated value in current culture
                                var display = truncatedValue.ToString(CultureInfo.CurrentCulture);
                                this.Text = display;
                                return;
                            }
                        }
                    }

                    // fallback to old numeric if truncation failed
                    var normalizedOldFallback = oldValue.NormalizeForInvariant(); // NormalizeForInvariant(oldValue);
                    if (!string.IsNullOrEmpty(normalizedOldFallback) &&
                        decimal.TryParse(normalizedOldFallback, System.Globalization.NumberStyles.Number, CultureInfo.InvariantCulture, out var oldFallbackParsed))
                    {
                        this.Text = oldValue;
                        if (this.Value != oldFallbackParsed)
                        {
                            this.Value = oldFallbackParsed;
                        }

                        return;
                    }

                    this.Text = string.Empty;
                    return;
                }

                // Successfully parsed and within decimal limits.
                // Important: preserve a trailing decimal separator while the user is typing ("123.")
                // so we do not replace their input with a formatted "123" which would remove the separator.
                if (userHasTrailingDecimal)
                {
                    // If decimals are not allowed at all, treat as invalid and restore/format.
                    if (this.MaximumDecimalPlaces == 0)
                    {
                        // restore as integer (no decimal allowed)
                        if (this.Value != parsed)
                        {
                            this.Value = parsed;
                        }

                        var formattedInt = parsed.ToString(CultureInfo.CurrentCulture);
                        if (this.Text != formattedInt)
                        {
                            this.Text = formattedInt;
                        }

                        return;
                    }

                    // Otherwise keep the user's raw text (so they can continue typing fractional digits),
                    // but update the Value to the parsed numeric part (parsed will be the integer part).
                    if (this.Value != parsed)
                    {
                        this.Value = parsed;
                    }

                    if (this.Text != inputValue && !string.IsNullOrEmpty(inputValue))
                    {
                        // preserve user's currently-typed representation (includes trailing separator)
                        this.Text = inputValue;
                    }

                    return;
                }

                // Normal case: update Value and display formatted to current culture
                if (this.Value != parsed)
                {
                    this.Value = parsed;
                }

                var formatted = parsed.ToString(CultureInfo.CurrentCulture);
                if (this.Text != formatted)
                {
                    this.Text = formatted;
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

        /// <summary>
        /// The ExtendedEntry_Loaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ExtendedEntry_Loaded(object? sender, EventArgs e)
        {
            if (this.Text != null)
            {
                if ((this.IsNumeric || this.MaximumDecimalPlaces != -1) && !this.CanCalculate)
                {
                    this.ValidateNumericCopilot(this.Text, this.Text.ToString(CultureInfo.InvariantCulture));
                }

                // this.ValidateNumericCopilot(this.Text, this.Text.ToString(CultureInfo.InvariantCulture));
            }

            this.TextChanged += this.ExtendedEntry_TextChanged;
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
                // this.ValidateNumeric(e.NewTextValue, e.OldTextValue);
                if ((this.IsNumeric || this.MaximumDecimalPlaces != -1) && !this.CanCalculate)
                {
                    this.ValidateNumericCopilot(e.NewTextValue, e.OldTextValue);
                }

                // this.ValidateNumericCopilot(e.NewTextValue, e.OldTextValue);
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

        /// <summary>
        /// The ExtendedEntry_Unloaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ExtendedEntry_Unloaded(object? sender, EventArgs e)
        {
            this.TextChanged -= this.ExtendedEntry_TextChanged;
        }

        #endregion
    }
}
