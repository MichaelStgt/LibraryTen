// <copyright file="ConverterSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using System;
    using System.Globalization;
    using System.Text;
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// The bool converts to object converter sample.
    /// </summary>
    public partial class DateToStringConverterPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DateToStringConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public DateToStringConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the view model.
        /// </summary>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();

        #endregion

        #region Methods

        /// <summary>
        /// The PropertyPicker_SelectedIndexChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void PropertyPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            Picker? p = sender as Picker;

            if (p != null && p.SelectedIndex != -1)
            {
                string s = p.SelectedItem as string ?? string.Empty;
                if (s != null)
                {
                    string selectedRegion = this.RegionPicker.SelectedItem as string ?? "en-US";
                    CultureInfo cultureInfo = new CultureInfo(selectedRegion);

                    string? returnValue = null;

                    DateTime today = DateTime.Now;
                    DateTimeFormatInfo dateTimeFormat = cultureInfo.DateTimeFormat;



                    if (dateTimeFormat != null)
                    {
                        // string pattern = dateTimeFormat.FullDateTimePattern;
                        // returnValue = today.ToString(pattern, dateTimeFormat);
                        // this.FullDateTimePatternLabel.Text = $"{s}:{Environment.NewLine}{returnValue}";
                        var x = dateTimeFormat.GetType().GetProperties()
                            .FirstOrDefault(p => p.Name == s && p.CanRead);
                        if (x != null)
                        {
                            var dateTimePattern = x.GetValue(dateTimeFormat) as string;
                            returnValue = today.ToString(dateTimePattern, dateTimeFormat);
                            this.FullDateTimePatternLabel.Text = $"{s}:{Environment.NewLine}{returnValue}";
                            if (this.ViewModel is ConverterSampleViewModel vm)
                            {
                                vm.DateTimeFormatInfo = dateTimeFormat;
                                // vm.DateTimePattern = dateTimeFormat.FullDateTimePattern;
                                vm.DateTimePattern = dateTimePattern;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The RegionPicker_SelectedIndexChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void RegionPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ViewModel is ConverterSampleViewModel vm)
            {
                string selectedRegion = this.RegionPicker.SelectedItem as string ?? "en-US";
                CultureInfo cultureInfo = new CultureInfo(selectedRegion);

                DateTime today = DateTime.Today;
                DateTimeFormatInfo dateTimeFormat = cultureInfo.DateTimeFormat;

                if (dateTimeFormat != null)
                {
                    List<string> propertyList = new List<string>();
                    var sb = new StringBuilder();
                    var valueStringBuilder = new StringBuilder();

                    sb.AppendLine($"Culture: {cultureInfo.Name} - {cultureInfo.EnglishName}");

                    // var datetimeProperties = dateTimeFormat.GetType().GetProperties().Where(p => p.PropertyType == typeof(string) && p.CanRead)
                    //    .OrderBy(p => p.Name);

                    // foreach (var propertyInfo in datetimeProperties)
                    // {
                    //    string? value = propertyInfo.GetValue(dateTimeFormat) as string;

                    //    if (!string.IsNullOrEmpty(value))
                    //    {
                    //        // sb.AppendLine($"{propertyInfo.Name}: {value}");
                    //        propertyList.Add($"{propertyInfo.Name}");
                    //    }
                    // }

                    string s = dateTimeFormat.GetType().GetProperties()
                        .Where(p => p.PropertyType == typeof(string) && p.CanRead)
                        .OrderBy(p => p.Name)
                        .Aggregate(sb, (current, propertyInfo) =>
                        {
                            string? value = propertyInfo.GetValue(dateTimeFormat) as string;

                            if (!string.IsNullOrEmpty(value))
                            {
                                //if (propertyInfo.Name == "FullDateTimePattern")
                                //{
                                //    DateTime dt = DateTime.Now;
                                //    string formatted = dt.ToString(value/*, dateTimeFormat*/);
                                //    current.AppendLine($"{propertyInfo.Name} (Now): {formatted}");
                                //    // current.AppendLine(string.Empty);
                                //}

                                if (propertyInfo.Name.Contains("Pattern"))
                                {
                                    if (propertyInfo.Name.Contains("Time"))
                                    {
                                        Debug.WriteLine($"{propertyInfo.Name}");

                                    }

                                    propertyList.Add($"{propertyInfo.Name}");

                                    current.AppendLine($"{propertyInfo.Name}: {value}");
                                    DateTime dt = DateTime.Now.AddHours(13.8);
                                    string formatted = dt.ToString(value/*, dateTimeFormat*/);
                                    valueStringBuilder.AppendLine($"({propertyInfo.Name}) Formatted Value: {formatted}");
                                }
                            }
                            return current;
                        })
                        .ToString();
                    // this.PropertyPicker.ItemsSource = null;
                    this.PropertyPicker.SelectedIndex = -1;
                    this.Dispatcher.Dispatch(async () =>
                    {
                        await Task.Delay(50);
                        this.PropertyPicker.ItemsSource = propertyList;
                        // this.SetFormatedDate();
                        // this.PropertyPicker.SelectedIndex = 0;
                        this.PropertyPicker.SelectedItem = propertyList.FirstOrDefault();
                    });

                    Debug.WriteLine(sb.ToString());
                    this.DateTimeFormatInfo.Text = sb.ToString(); // + Environment.NewLine + valueStringBuilder.ToString();
                }
            }
        }

        #endregion
    }
}
