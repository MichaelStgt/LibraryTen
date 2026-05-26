// <copyright file="FormatNumberUtilityViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Globalization;
    using System.Linq;
    using System.Numerics;
    using System.Threading.Tasks;
    using LibraryTen.Samples.Resources.Strings;

    /// <summary>
    /// Defines the <see cref="FormatNumberUtilityViewModel" />.
    /// </summary>
    public class FormatNumberUtilityViewModel : ObservableViewModel
    {
        #region Constants

        /// <summary>
        /// Defines the DefaultSelection.
        /// </summary>
        private const int DefaultSelection = 5;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the customFormatString.
        /// </summary>
        private string customFormatString = string.Empty;

        /// <summary>
        /// Defines the formatPatternTappedCommand.
        /// </summary>
        private Command formatPatternTappedCommand;

        /// <summary>
        /// Defines the numberFormat.
        /// </summary>
        private NumberFormat numberFormat;

        /// <summary>
        /// Defines the numberFormatInfo.
        /// </summary>
        private NumberFormatInfo numberFormatInfo;

        /// <summary>
        /// Defines the numberFormats.
        /// </summary>
        private string[] numberFormats = { "C", "D", "E", "e", "F", "G", "N", "P", "R", "X", "x" };

        /// <summary>
        /// Defines the result.
        /// </summary>
        private string result = string.Empty;

        /// <summary>
        /// Defines the selectedCulture.
        /// </summary>
        private CultureInfo selectedCulture;

        /// <summary>
        /// Defines the selectedCultureIndex.
        /// </summary>
        private int selectedCultureIndex;

        /// <summary>
        /// Defines the selectedFormat.
        /// </summary>
        private string selectedFormat = string.Empty;

        /// <summary>
        /// Defines the selectedFormatIndex.
        /// </summary>
        private int selectedFormatIndex;

        /// <summary>
        /// Defines the value.
        /// </summary>
        private string value = string.Empty;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FormatNumberUtilityViewModel"/> class.
        /// </summary>
        public FormatNumberUtilityViewModel()
            : base()
        {
            this.Title = "Format Value Utility";

            // Initialize formatPatternTappedCommand
            this.formatPatternTappedCommand = new Command((s) =>
            {
                this.ApplyFormat(s?.ToString() ?? string.Empty);
            });

            // Initialize NumberFormatList before using it
            this.MaintainNumberFormatList();

            this.FormatCollection = new ObservableCollection<string>(this.numberFormats.ToList());
            this.CultureCollection = new ObservableCollection<CultureInfo>();

            CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.AllCultures);

            foreach (var culture in cultures)
            {
                if (culture.Name == System.Globalization.CultureInfo.CurrentUICulture.Name || culture.Name == "de-DE")
                {
                    this.CultureCollection.Insert(0, culture);
                }
                else
                {
                    this.CultureCollection.Add(culture);
                }
            }

            this.SelectedFormat = this.FormatCollection[DefaultSelection];
            this.SelectedFormatIndex = this.FormatCollection.IndexOf(this.SelectedFormat);

            // Initialize selectedCulture and numberFormatInfo
            this.selectedCulture = this.CultureCollection.FirstOrDefault(fod => fod.Name.Equals(System.Globalization.CultureInfo.CurrentUICulture.Name))
                ?? CultureInfo.InvariantCulture;
            this.numberFormatInfo = this.selectedCulture.NumberFormat;

            // Initialize numberFormat
#pragma warning disable CS8604 // Possible null reference argument.
            this.numberFormat = this.NumberFormatList.FirstOrDefault(w => w.Identifier.Equals(this.SelectedFormat))
                ?? new NumberFormat("Unknown", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
#pragma warning restore CS8604 // Possible null reference argument.

            this.selectedCultureIndex = this.CultureCollection.IndexOf(this.selectedCulture);

            this.PropertyChanged += this.FormatNumberUtilityViewModel_PropertyChanged;

            this.ApplyFormatCommand = new Command<string>(async (s) =>
            {
                if (this.Value != string.Empty && this.SelectedFormat != string.Empty && this.SelectedCulture != null)
                {
                    await this.ApplyFormat();
                }
            });
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ApplyFormatCommand.
        /// </summary>
        public Command<string>? ApplyFormatCommand
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the CultureCollection.
        /// </summary>
        public ObservableCollection<CultureInfo> CultureCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the CustomFormatString.
        /// </summary>
        public string CustomFormatString
        {
            get
            {
                return this.customFormatString;
            }

            set
            {
                this.SetProperty(ref this.customFormatString, value);
            }
        }

        /// <summary>
        /// Gets or sets the FormatCollection.
        /// </summary>
        public ObservableCollection<string> FormatCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the FormatPatternTappedCommand.
        /// </summary>
        public Command FormatPatternTappedCommand
        {
            get
            {
                return this.formatPatternTappedCommand;
            }
            set
            {
                this.SetProperty(ref this.formatPatternTappedCommand, value);
            }
        }

        /// <summary>
        /// Gets or sets the NumberFormat.
        /// </summary>
        public NumberFormat NumberFormat
        {
            get
            {
                return this.numberFormat;
            }

            set
            {
                this.SetProperty(ref this.numberFormat, value);
            }
        }

        /// <summary>
        /// Gets or sets the NumberFormatInfo.
        /// </summary>
        public NumberFormatInfo NumberFormatInfo
        {
            get
            {
                return this.numberFormatInfo;
            }

            set
            {
                this.SetProperty(ref this.numberFormatInfo, value);
            }
        }

        /// <summary>
        /// Gets or sets the NumberFormatList.
        /// </summary>
        public List<NumberFormat> NumberFormatList
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Result.
        /// </summary>
        public string Result
        {
            get
            {
                return this.result;
            }

            set
            {
                this.SetProperty(ref this.result, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedCulture.
        /// </summary>
        public CultureInfo SelectedCulture
        {
            get
            {
                return this.selectedCulture;
            }

            set
            {
                this.SetProperty(ref this.selectedCulture, value);
                this.NumberFormatInfo = value.NumberFormat;
            }
        }

        /// <summary>
        /// Gets or sets the SelectedCultureIndex.
        /// </summary>
        public int SelectedCultureIndex
        {
            get
            {
                return this.selectedCultureIndex;
            }

            set
            {
                this.SetProperty(ref this.selectedCultureIndex, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedFormat.
        /// </summary>
        public string SelectedFormat
        {
            get
            {
                return this.selectedFormat;
            }

            set
            {
                this.SetProperty(ref this.selectedFormat, value);

                // this.NumberFormat = NumberFormatList.Current.GetFormat(value);
#pragma warning disable CS8601 // Possible null reference assignment.
                this.NumberFormat = this.NumberFormatList?.FirstOrDefault(w => w.Identifier.Equals(value));
#pragma warning restore CS8601 // Possible null reference assignment.

                if (this.ApplyFormatCommand?.CanExecute(null) == true)
                {
                    this.ApplyFormatCommand?.Execute(null);
                }
            }
        }

        /// <summary>
        /// Gets or sets the SelectedFormatIndex.
        /// </summary>
        public int SelectedFormatIndex
        {
            get
            {
                return this.selectedFormatIndex;
            }

            set
            {
                this.SetProperty(ref this.selectedFormatIndex, value);
            }
        }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public string Value
        {
            get
            {
                return this.value;
            }

            set
            {
                this.SetProperty(ref this.value, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ApplyFormat.
        /// </summary>
        /// <param name="formatPattern">The formatPattern<see cref="string"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private /*async*/ Task ApplyFormat(string? formatPattern = null)
        {
            // if (this.SelectedCulture != null && this.SelectedFormat != string.Empty)
            // {
            //    this.NumberFormatInfo = this.SelectedCulture.NumberFormat;
            // }

            string decimalSeparator = this.NumberFormatInfo.NumberDecimalSeparator;
            string uiDecimalSeparator = Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            string[] decimalSeparators = { ",", "." };
            string formatString = this.CustomFormatString == string.Empty ? this.SelectedFormat : this.CustomFormatString;

            if (formatPattern != null)
            {
                formatString = formatPattern;
            }

            // char[] decimalSeparators2 = { ',', '.' };
            if (this.Value.ContainsAny(decimalSeparators))
            {
                // var test = this.Value.ContainsAll(",.", StringComparison.OrdinalIgnoreCase);
                // test = this.Value.ContainsAll(decimalSeparators, StringComparison.OrdinalIgnoreCase);
                // test = this.Value.ContainsAll(decimalSeparators2, StringComparison.OrdinalIgnoreCase);
                int count = this.Value.Count(f => f == decimalSeparator.ToCharArray().FirstOrDefault());

                if (count > 1)
                {
                    this.Result = $"Do not add more then one '{decimalSeparator}' Decimal Divider to the Value.";
                    return Task.CompletedTask;
                }
                else if (this.Value.ContainsAll(decimalSeparators))
                {
                    var x = decimalSeparators.Where(w => !w.Equals(decimalSeparator)).FirstOrDefault();
                    this.Result = $"Please don't add thousand separator to the value field";
                    return Task.CompletedTask;
                }
                else if (!this.Value.Contains(decimalSeparator))
                {
                    var x = decimalSeparators.Where(w => !w.Equals(decimalSeparator));
                    // var res = x.Aggregate(
                    //   // "", // start with empty string to handle empty list case.
                    //   func:
                    //   (current, next) => current + ", " + next);
                    var res = x.Aggregate(
                       func:
                       (current, next) => current + ", " + next);

                    // or
                    res = x.Aggregate(
                       (current, next) =>
                       {
                           return current + ", " + next;
                       });

                    this.Result = $"Value Decimal Divider {res} does not fit the Selected Culture";
                    return Task.CompletedTask;
                }
            }

            if (this.Value.Contains(decimalSeparator) || this.Value.ToUpper(CultureInfo.InvariantCulture).Contains("E"))
            {
                int count = this.Value.Count(f => f == decimalSeparator.ToCharArray().FirstOrDefault());

                if (count > 1)
                {
                    this.Result = $"Do not add more then one '{decimalSeparator}' Decimal Divider to the Value.";
                    return Task.CompletedTask;
                }

                double floatToFormat;

                try
                {
                    if (!double.TryParse(this.Value, out floatToFormat))
                    {
                        this.Result = AppResources.MSG_InvalidFloat;
                    }
                    else
                    {
                        this.Result = floatToFormat.ToString(formatString, this.SelectedCulture);
                    }
                }
                catch (FormatException)
                {
                    this.Result = string.Format(AppResources.MSG_FormatSpecifier, this.SelectedFormat);
                }
            }
            else
            {
                // Handle formatting of a number.
                long intToFormat;
                BigInteger bigintToFormat = BigInteger.Zero;

                // Handle formatting an integer.
                // Determine whether value is out of range of an Int64
                if (!BigInteger.TryParse(this.Value, out bigintToFormat))
                {
                    this.Result = AppResources.MSG_InvalidInteger;
                }
                else
                {
                    // Format an Int64
                    if (bigintToFormat >= long.MinValue && bigintToFormat <= long.MaxValue)
                    {
                        intToFormat = (long)bigintToFormat;
                        try
                        {
                            this.Result = intToFormat.ToString(formatString, this.SelectedCulture);
                        }
                        catch (FormatException fe)
                        {
                            this.Result = $"{AppResources.MSG_InvalidFormat + Environment.NewLine}{fe.Message}";
                        }
                    }
                    else
                    {
                        // Format a BigInteger
                        try
                        {
                            this.Result = bigintToFormat.ToString(formatString, this.SelectedCulture);
                        }
                        catch (FormatException fe)
                        {
                            this.Result = $"{AppResources.MSG_InvalidFormat + Environment.NewLine}{fe.Message}";
                        }
                    }
                }
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// The FormatNumberUtilityViewModel_PropertyChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="System.ComponentModel.PropertyChangedEventArgs"/>.</param>
        private void FormatNumberUtilityViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(this.SelectedCulture)
                || e.PropertyName == nameof(this.SelectedFormat)
                || e.PropertyName == nameof(this.Value))
            {
                if (this.ApplyFormatCommand?.CanExecute(null) == true)
                {
                    this.ApplyFormatCommand.Execute(null);
                }
            }
        }

        /// <summary>
        /// The MaintainNumberFormatList.
        /// </summary>
        private void MaintainNumberFormatList()
        {
            // <remarks>
            // Property             Default Description
            // PositiveSign           '+'   Character used to indicate positive values.
            // NegativeSign           '-'   Character used to indicate negative values.
            // NumberDecimalSeparator '.'   The character used as the decimal separator.
            // NumberGroupSeparator   ','   The character used to separate groups of
            //                              digits to the left of the decimal point.
            // NumberDecimalDigits    2     The default number of decimal places.
            // NumberGroupSizes       3     The number of digits in each group to the
            //                              left of the decimal point.
            // NaNSymbol             "NaN"  The string used to represent NaN values.
            // PositiveInfinitySymbol"Infinity" The string used to represent positive
            //                              infinities.
            // NegativeInfinitySymbol"-Infinity" The string used to represent negative
            //                              infinities.
            //
            // Property                  Default  Description
            // CurrencyDecimalSeparator  '.'      The character used as the decimal
            //                                    separator.
            // CurrencyGroupSeparator    ','      The character used to separate groups
            //                                    of digits to the left of the decimal
            //                                    point.
            // CurrencyDecimalDigits     2        The default number of decimal places.
            // CurrencyGroupSizes        3        The number of digits in each group to
            //                                    the left of the decimal point.
            // CurrencyPositivePattern   0        The format of positive values.
            // CurrencyNegativePattern   0        The format of negative values.
            // CurrencySymbol            "$"      String used as local monetary symbol.
            // </remarks>
            this.NumberFormatList = new List<NumberFormat>()
            {
                new NumberFormat("C", "A currency value", "All numeric types", "Value of decimal digits", "Defined by NumberFormatInfo.CurrencyDecimalDigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#CFormatString", "123.456 (\"C\", en-US)\r\n-> $123.46", "description"),
                new NumberFormat("c", "A currency value", "All numeric types", "Value of decimal digits", "Defined by NumberFormatInfo.CurrencyDecimalDigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#CFormatString", "123.456 (\"C\", en-US)\r\n-> $123.46", "description"),

                new NumberFormat("D", "Integer digits with optional negative sign", "Integral types only", "Minimum number of digits", "Minimum number of digits required", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#DFormatString", "1234 (\"D\")\r\n-> 1234, -1234 (\"D6\")\r\n-> -001234", "description"),
                new NumberFormat("d", "Integer digits with optional negative sign", "Integral types only", "Minimum number of digits", "Minimum number of digits required", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#DFormatString", "1234 (\"D\")\r\n-> 1234, -1234 (\"D6\")\r\n-> -001234", "description"),

                new NumberFormat("E", "Exponential notation", "All numeric types", "Value of decimal digits", "6", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#EFormatString", "1052.0329112756 (\"E\", en-US)\r\n-> 1.052033E+003, -1052.0329112756 (\"E2\", en-US)\r\n-> -1.05e+003", "description"),
                new NumberFormat("e", "Exponential notation", "All numeric types", "Value of decimal digits", "6", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#EFormatString", "1052.0329112756 (\"e\", en-US)\r\n-> 1.052033e+003, -1052.0329112756 (\"e2\", en-US)\r\n-> -1.05e+003", "description"),

                new NumberFormat("F", "Integral and decimal digits with optional negative sign", "All numeric types", "Value of decimal digits", "Defined by NumberFormatInfo.NumberDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.numberdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#FFormatString", "1234.567 (\"F\", en-US)\r\n-> 1234.57, -1234.56 (\"F4\", en-US)\r\n-> -1234.5600", "description"),
                new NumberFormat("f", "Integral and decimal digits with optional negative sign", "All numeric types", "Value of decimal digits", "Defined by NumberFormatInfo.NumberDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.numberdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#FFormatString", "1234.567 (\"f\", en-US)\r\n-> 1234.57, -1234.56 (\"f4\", en-US)\r\n-> -1234.5600", "description"),

                new NumberFormat("G", "The more compact of either fixed-point or scientific notation", "All numeric types", "Value of significant digits", "Depends on numeric type", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#GFormatString", "-123.456 (\"G\", en-US)\r\n-> -123.456, 123.4546 (\"G4\", en-US)\r\n-> 123.5", "description"),
                new NumberFormat("g", "The more compact of either fixed-point or scientific notation", "All numeric types", "Value of significant digits", "Depends on numeric type", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#GFormatString", "-123.456 (\"g\", en-US)\r\n-> -123.456, 123.4546 (\"g4\", en-US)\r\n-> 123.5", "description"),

                new NumberFormat("N", "Integral and decimal digits, group separators, and a decimal separator with optional negative sign", "All numeric types", "Desired number of decimal places", "Defined by NumberFormatInfo.NumberDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.numberdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#NFormatString", "1234.567 (\"N\", en-US)\r\n-> 1,234.57, -1234.56 (\"N3\", en-US)\r\n-> -1,234.560", "description"),
                new NumberFormat("n", "Integral and decimal digits, group separators, and a decimal separator with optional negative sign", "All numeric types", "Desired number of decimal places", "Defined by NumberFormatInfo.NumberDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.numberdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#NFormatString", "1234.567 (\"N\", en-US)\r\n-> 1,234.57, -1234.56 (\"N3\", en-US)\r\n-> -1,234.560", "description"),

                new NumberFormat("P", "Value multiplied by 100 and displayed with a percent symbol.", "All numeric types", "Desired number of decimal places", "Defined by NumberFormatInfo.PercentDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.percentdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#PFormatString", "1 (\"P\", en-US)\r\n-> 100.00 %, -0.39678 (\"P1\", en-US)\r\n-> -39.7 %", "description"),
                new NumberFormat("p", "Value multiplied by 100 and displayed with a percent symbol.", "All numeric types", "Desired number of decimal places", "Defined by NumberFormatInfo.PercentDecimalDigits, https://learn.microsoft.com/en-us/dotnet/api/system.globalization.numberformatinfo.percentdecimaldigits", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#PFormatString", "1 (\"p\", en-US)\r\n-> 100.00 %, -0.39678 (\"p1\", en-US)\r\n-> -39.7 %", "description"),

                new NumberFormat("R", "A string that can round-trip to an identical number", "Single, Double, and BigInteger", "Ignored", "Ignored", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#RFormatString", "123456789.12345678 (\"R\")\r\n-> 123456789.12345678", "Note: Recommended for the BigInteger type only. For Double types, use \"G17\"; for Single types, use \"G9\""),
                new NumberFormat("r", "A string that can round-trip to an identical number", "Single, Double, and BigInteger", "Ignored", "Ignored", "https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings#RFormatString", "123456789.12345678 (\"R\")\r\n-> 123456789.12345678", "Note: Recommended for the BigInteger type only. For Double types, use \"G17\"; for Single types, use \"G9\""),

                new NumberFormat("X", "A hexadecimal string", "Integral types only", "Value of digits in the result string", string.Empty, "-0.39678 (\"P1\", en-US)\r\n-> -39.7 %", "255 (\"X\")\r\n-> FF, 255 (\"X4\")\r\n-> 00FF", "description"),
                new NumberFormat("x", "A hexadecimal string", "Integral types only", "Value of digits in the result string", string.Empty, "-0.39678 (\"P1\", en-US)\r\n-> -39.7 %", "255 (\"x\")\r\n-> ff, , 255 (\"x4\")\r\n-> 00ff", "description"),
                new NumberFormat("Unknown specifier", "Throws a FormatException at run time", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty),
            };
        }
        #endregion
    }
}