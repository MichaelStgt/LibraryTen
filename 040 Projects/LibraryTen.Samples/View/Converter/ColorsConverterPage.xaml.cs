// <copyright file="ColorsConverterPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using System.Reflection;
    using System.Security.Cryptography;
    using LibraryTen.Attributes;
    using LibraryTen.Samples.ViewModel;
    /// <summary>
    /// The bool converts to object converter sample.
    /// </summary>
    [ConverterInfo("Colors Conversion", "A group of converters that convert a Color to your strings values (RGB, HEX, HSL, etc).")]
    public partial class ColorsConverterPage : ContentPage
    {
        // IReadOnlyDictionary<string, Color> colors = ColorExtensions.GetNamedColorList();

        //readonly IReadOnlyDictionary<string, Color> colors = typeof(Colors)
        //    .GetFields(BindingFlags.Static | BindingFlags.Public)
        //    .ToDictionary(c => c.Name.SplitByUpperCaseToString(), c => (Color)(c.GetValue(null) ?? throw new InvalidOperationException()));

        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();
        /// <summary>
        /// Initializes a new instance of the <see cref="ColorsConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public ColorsConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        //protected override void OnAppearing()
        //{
        //    // this.ColorPicker.ItemsSource = colors.Keys.ToList();
        //    this.ColorPicker.ItemsSource = this.ViewModel.Colors.Keys.ToList();
        //    // this.ExtendedColorPicker.ItemsSource = this.ViewModel.Colors.Keys.ToList();
        //    // this.ColorPicker.ItemsSource = ColorExtensions.GetNamedColorList().Keys.ToList();
        //    int i = RandomNumberGenerator.GetInt32(this.ColorPicker.ItemsSource.Count);
        //    // this.ColorPicker.SelectedIndex = i; // RandomNumberGenerator.GetInt32(this.ColorPicker.ItemsSource.Count);
        //    // this.ExtendedColorPicker.SelectedIndex = i; // RandomNumberGenerator.GetInt32(this.ColorPicker.ItemsSource.Count);
        //}

        //void HandleSelectedIndexChanged(object? sender, EventArgs e)
        //{
        //    // Todo: Add a Extended Picker Control with a SelectionChangedCommand and CommandParameter
        //    // Use that one here to test and move this to the ViewModel
        //    string s = this.ColorPicker.SelectedItem as string ?? string.Empty;
        //    // s = this.ExtendedColorPicker.SelectedItem as string ?? string.Empty;
        //    // var colors = ColorExtensions.GetNamedColorList();
        //    if (!string.IsNullOrWhiteSpace(s))
        //    {
        //        // s = s.RemoveWhitespace();
        //        // if (colors.TryGetValue((string)this.ColorPicker.SelectedItem, out var color))

        //        // if (colors.TryGetValue(s, out var color))
        //        if (this.ViewModel.Colors.TryGetValue(s, out var color))
        //        {
        //            this.ColorBoxView.BackgroundColor = color;
        //        }
        //    }

        //}

        ///// <summary>
        ///// On toggle toolbar item clicked.
        ///// </summary>
        ///// <param name="sender">The sender.</param>
        ///// <param name="e">The E.</param>
        //private void OnToggleToolbarItemClicked(object sender, EventArgs e)
        //{
        //    this.ViewModel.IsToggled = !this.ViewModel.IsToggled;
        //}
    }
}
