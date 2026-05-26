// <copyright file="FormatDateUtilityViewModel.cs" company="Behr, Michael">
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
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="FormatDateUtilityViewModel" />.
    /// see
    /// https://learn.microsoft.com/en-us/samples/dotnet/samples/windowsforms-formatting-utility-cs/
    /// https://github.com/dotnet/samples/tree/main/windowsforms/formatting-utility
    /// </summary>
    public class FormatDateUtilityViewModel : ObservableViewModel
    {
        #region Constants

        /// <summary>
        /// Defines the DefaultSelection.
        /// </summary>
        private const int DefaultSelection = 5;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the aDesignator.
        /// </summary>
        private string aDesignator;

        /// <summary>
        /// Defines the amDesignator.
        /// </summary>
        private string amDesignator;

        /// <summary>
        /// Defines the customFormatString.
        /// </summary>
        private string customFormatString = string.Empty;

        /// <summary>
        /// Defines the date.
        /// </summary>
        private DateTime date;

        /// <summary>
        /// Defines the dateFormats.
        /// </summary>
        private string[] dateFormats = { "d", "D", "f", "F", "g", "G", "m", "M", "o", "O", "r", "R", "s", "t", "T", "u", "U", "y", "Y", string.Empty };

        /// <summary>
        /// Defines the dateTimeFormatInfoProperties.
        /// </summary>
        private IDictionary<string, object> dateTimeFormatInfoProperties = new Dictionary<string, object>();

        /// <summary>
        /// Defines the dateTimeFormat.
        /// </summary>
        private DateTimeFormat? dateTimeFormat;

        /// <summary>
        /// Defines the dateTimeFormatInfo.
        /// </summary>
        private DateTimeFormatInfo? dateTimeFormatInfo;

        /// <summary>
        /// Defines the DecimalSeparator.
        /// </summary>
        private string decimalSeparator;

        /// <summary>
        /// Defines the pattern.
        /// </summary>
        private string pattern;

        /// <summary>
        /// Defines the pDesignator.
        /// </summary>
        private string pDesignator;

        /// <summary>
        /// Defines the pmDesignator.
        /// </summary>
        private string pmDesignator;

        /// <summary>
        /// Defines the result.
        /// </summary>
        private string? result = string.Empty;

        /// <summary>
        /// Defines the selectedCulture.
        /// </summary>
        private CultureInfo? selectedCulture;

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
        /// Initializes a new instance of the <see cref="FormatDateUtilityViewModel"/> class.
        /// </summary>
        public FormatDateUtilityViewModel()
            : base()
        {
            this.Title = "Format DateTime Utility";

            this.FormatPatternTappedCommand = new Command<string>((s) =>
            {
                this.ApplyFormat(s);
            });

            this.MaintainNumberFormatList();

            // this.DateTimeFormatList = new List<DateTimeFormat>()
            // {
            //    new DateTimeFormat("d", "Short date pattern", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
            //    new DateTimeFormat("D", "Long date pattern", "The long date (\"D\") format specifier", "Monday, June 15, 2009 (en-US)"),
            //    new DateTimeFormat("f", "Full date/time pattern (short time)", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
            //    new DateTimeFormat("F", "Full date/time pattern (long time)", string.Empty, "2009-06-15T13:45:30 -> Monday, June 15, 2009 1:45:30 PM (en-US)"),
            //    new DateTimeFormat("g", "General date/time pattern (short time)", "The general date short time (\"g\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45 PM (en-US)"),
            //    new DateTimeFormat("G", "General date/time pattern (long time)", "The general date long time (\"G\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45:30 PM (en-US)"),
            //    new DateTimeFormat("m", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
            //    new DateTimeFormat("M", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
            //    new DateTimeFormat("o", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
            //    new DateTimeFormat("O", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
            //    new DateTimeFormat("r", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
            //    new DateTimeFormat("R", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
            //    new DateTimeFormat("s", "Sortable date/time pattern", "The sortable (\"s\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) -> 2009-06-15T13:45:30, 2009-06-15T13:45:30 (DateTimeKind.Utc) -> 2009-06-15T13:45:30"),
            //    new DateTimeFormat("t", "Short time pattern.", "The short time (\"t\") format specifier", "2009-06-15T13:45:30 -> 1:45 PM (en-US), 2009-06-15T13:45:30 -> 13:45 (hr-HR)"),
            //    new DateTimeFormat("T", "Long time pattern", "The long time (\"T\") format specifier", "2009-06-15T13:45:30 -> 1:45:30 PM (en-US), 2009-06-15T13:45:30 -> 13:45:30 (hr-HR)"),
            //    new DateTimeFormat("u", "Universal sortable date/time pattern", "The universal sortable (\"u\") format specifier", "With a DateTime value: 2009-06-15T13:45:30 -> 2009-06-15 13:45:30Z, With a DateTimeOffset value: 2009-06-15T13:45:30 -> 2009-06-15 20:45:30Z"),
            //    new DateTimeFormat("U", "Universal full date/time pattern", "The universal full (\"U\") format specifier", "2009-06-15T13:45:30 -> Monday, June 15, 2009 8:45:30 PM (en-US), 2009-06-15T13:45:30 -> den 15 juni 2009 20:45:30 (sv-SE)"),
            //    new DateTimeFormat("y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
            //    new DateTimeFormat("Y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
            //    new DateTimeFormat("Unknown specifier", "Throws a run-time FormatException", string.Empty, "2009-06-15T13:45:30 -> June 2009 (en-US)"),
            // };

            this.FormatCollection = new ObservableCollection<string>(this.dateFormats.ToList());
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

#pragma warning disable CS8601 // Possible null reference assignment.
            this.SelectedCulture = this.CultureCollection.FirstOrDefault(fod => fod.Name.Equals(CultureInfo.CurrentUICulture.Name));
#pragma warning restore CS8601 // Possible null reference assignment.
#pragma warning disable CS8604 // Possible null reference argument.
            this.selectedCultureIndex = this.CultureCollection.IndexOf(this.SelectedCulture);
#pragma warning restore CS8604 // Possible null reference argument.

            this.PropertyChanged += this.FormatDateUtilityViewModel_PropertyChanged;
            this.ApplyFormatCommand = new Command<string>(async (s) =>
            {
                if (this.Value != string.Empty && this.SelectedFormat != string.Empty && this.SelectedCulture != null/* && this.Value != null*/)
                {
                    await this.ApplyFormat();
                }
            });

            // Get decimal separator.
            this.decimalSeparator = NumberFormatInfo.CurrentInfo.NumberDecimalSeparator;

            // Get am, pm designators.
            this.amDesignator = DateTimeFormatInfo.CurrentInfo.AMDesignator;

            if (this.amDesignator.Length >= 1)
            {
                this.aDesignator = this.amDesignator.Substring(0, 1);
            }
            else
            {
                this.aDesignator = string.Empty;
            }

            this.pmDesignator = DateTimeFormatInfo.CurrentInfo.PMDesignator;
            if (this.pmDesignator.Length >= 1)
            {
                this.pDesignator = this.pmDesignator.Substring(0, 1);
            }
            else
            {
                this.pDesignator = string.Empty;
            }

            // For regex pattern for date and time components.
            this.pattern = @$"^\s*\S+\s+\S+\s+\S+(\s+\S+)?(?<!{this.amDesignator}|{this.aDesignator}|{this.pmDesignator}|{this.pDesignator})\s*$";

            this.Date = DateTime.Now;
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
        /// Gets or sets the Date.
        /// </summary>
        public DateTime Date
        {
            get
            {
                return this.date;
            }

            set
            {
                this.SetProperty(ref this.date, value);

                if (this.Value.ToString() == string.Empty)
                {
                    this.Value = this.Date.ToString(/*this.SelectedFormat, this.SelectedCulture*/);
                }

                if (DateTime.TryParse(this.Value, out DateTime valueDate))
                {
                    if (valueDate != this.date.Date)
                    {
                        this.Value = this.Date.ToString(/*this.SelectedFormat, this.SelectedCulture*/);
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the DateTimeFormat.
        /// </summary>
        public DateTimeFormat? DateTimeFormat
        {
            get
            {
                return this.dateTimeFormat;
            }

            set
            {
                this.SetProperty(ref this.dateTimeFormat, value);
            }
        }

        /// <summary>
        /// Gets or sets the DateTimeFormatInfo.
        /// </summary>
        public DateTimeFormatInfo? DateTimeFormatInfo
        {
            get
            {
                return this.dateTimeFormatInfo;
            }

            set
            {
                this.SetProperty(ref this.dateTimeFormatInfo, value);
                if (value != null)
                {
                    this.dateTimeFormatInfoProperties = value.ToDictionary();
                }
                // value.ToDebugWindow();
            }
        }

        /// <summary>
        /// Gets or sets the DateTimeFormatList.
        /// </summary>
        public List<DateTimeFormat>? DateTimeFormatList
        {
            get; set;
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
        public Command<string> FormatPatternTappedCommand
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Result.
        /// </summary>
        public string? Result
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
        public CultureInfo? SelectedCulture
        {
            get
            {
                return this.selectedCulture;
            }

            set
            {
                this.SetProperty(ref this.selectedCulture, value);
                if (value != null)
                {
                    // this.DateTimeFormatInfo = this.SelectedCulture.DateTimeFormat;
                    this.DateTimeFormatInfo = value.DateTimeFormat;
                }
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

                this.DateTimeFormat = DateTimeFormats.Current.GetFormat(value);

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

                if (DateTime.TryParse(value.ToString(this.SelectedCulture), out DateTime newDate))
                {
                    if (this.Date.Date != newDate.Date)
                    {
                        this.Date = newDate;
                    }
                }

                // if (this.ApplyFormatCommand?.CanExecute(null) == true)
                // {
                //    this.ApplyFormatCommand.Execute(null);
                // }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ApplyFormat.
        /// </summary>
        /// <param name="formatPattern">The formatPattern<see cref="string"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private Task ApplyFormat(string? formatPattern = null)
        {
            // if (this.SelectedCulture != null && this.SelectedFormat != string.Empty)
            // {
            //    this.DateTimeFormatInfo = this.SelectedCulture.DateTimeFormat;
            // }

            DateTime dat = DateTime.MinValue;
            DateTimeOffset dto = DateTimeOffset.MinValue;
            long ticks;
            bool hasOffset = false;

            // Is the date a number expressed in ticks?
            if (long.TryParse(this.Value, out ticks))
            {
                dat = new DateTime(ticks);
                dat = dat.SetTime(DateTime.Now.TimeOfDay);
            }
            else
            {
                // Does the date have three components (date, time offset), or fewer than 3?
                if (Regex.IsMatch(this.Value, this.pattern, RegexOptions.IgnoreCase))
                {
                    if (DateTimeOffset.TryParse(this.Value, out dto))
                    {
                        dto = dto.Date.SetTime(DateTime.Now.TimeOfDay);
                        hasOffset = true;
                    }
                    else
                    {
                        this.Result = Resources.Strings.AppResources.MSG_InvalidDTO;
                        return Task.CompletedTask;
                    }
                }
                else
                {
                    // The string is to be interpreted as a DateTime, not a DateTimeOffset.
                    if (DateTime.TryParse(this.Value, out dat))
                    {
                        hasOffset = false;
                    }
                    else
                    {
                        this.Result = Resources.Strings.AppResources.MSG_InvalidDate; // $"Value Decimal Divider {res} does not fit the Selected Culture";
                        return Task.CompletedTask;
                    }
                }
            }

            // Format date value.
            // this.Result = (hasOffset ? dto : dat).ToString(this.FormatStrings.Text, culture);
            string formatString = this.CustomFormatString == string.Empty ? this.SelectedFormat : this.CustomFormatString;
            if (formatPattern != null)
            {
                formatString = formatPattern;
            }

            this.Result = (hasOffset ? dto : dat).ToString(formatString, this.SelectedCulture);

            return Task.CompletedTask;
        }

        /// <summary>
        /// The FormatDateUtilityViewModel_PropertyChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="System.ComponentModel.PropertyChangedEventArgs"/>.</param>
        private void FormatDateUtilityViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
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
            this.DateTimeFormatList = new List<DateTimeFormat>()
            {
                new DateTimeFormat("d", "Short date pattern", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
                new DateTimeFormat("D", "Long date pattern", "The long date (\"D\") format specifier", "Monday, June 15, 2009 (en-US)"),
                new DateTimeFormat("f", "Full date/time pattern (short time)", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
                new DateTimeFormat("F", "Full date/time pattern (long time)", string.Empty, "2009-06-15T13:45:30 -> Monday, June 15, 2009 1:45:30 PM (en-US)"),
                new DateTimeFormat("g", "General date/time pattern (short time)", "The general date short time (\"g\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45 PM (en-US)"),
                new DateTimeFormat("G", "General date/time pattern (long time)", "The general date long time (\"G\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45:30 PM (en-US)"),
                new DateTimeFormat("m", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
                new DateTimeFormat("M", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
                new DateTimeFormat("o", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
                new DateTimeFormat("O", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
                new DateTimeFormat("r", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
                new DateTimeFormat("R", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
                new DateTimeFormat("s", "Sortable date/time pattern", "The sortable (\"s\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) -> 2009-06-15T13:45:30, 2009-06-15T13:45:30 (DateTimeKind.Utc) -> 2009-06-15T13:45:30"),
                new DateTimeFormat("t", "Short time pattern.", "The short time (\"t\") format specifier", "2009-06-15T13:45:30 -> 1:45 PM (en-US), 2009-06-15T13:45:30 -> 13:45 (hr-HR)"),
                new DateTimeFormat("T", "Long time pattern", "The long time (\"T\") format specifier", "2009-06-15T13:45:30 -> 1:45:30 PM (en-US), 2009-06-15T13:45:30 -> 13:45:30 (hr-HR)"),
                new DateTimeFormat("u", "Universal sortable date/time pattern", "The universal sortable (\"u\") format specifier", "With a DateTime value: 2009-06-15T13:45:30 -> 2009-06-15 13:45:30Z, With a DateTimeOffset value: 2009-06-15T13:45:30 -> 2009-06-15 20:45:30Z"),
                new DateTimeFormat("U", "Universal full date/time pattern", "The universal full (\"U\") format specifier", "2009-06-15T13:45:30 -> Monday, June 15, 2009 8:45:30 PM (en-US), 2009-06-15T13:45:30 -> den 15 juni 2009 20:45:30 (sv-SE)"),
                new DateTimeFormat("y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
                new DateTimeFormat("Y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
                new DateTimeFormat("Unknown specifier", "Throws a run-time FormatException", string.Empty, "2009-06-15T13:45:30 -> June 2009 (en-US)"),
            };
        }

        /// <summary>
        /// The SetDateValue.
        /// </summary>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private Task SetDateValue(DateTime date = default)
        {
            this.Value = date.ToString(this.SelectedFormat, this.SelectedCulture);

            return Task.CompletedTask;
        }
        #endregion
    }
}