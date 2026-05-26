// <copyright file="ConverterSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using System.Collections.ObjectModel;
    using LibraryTen.Samples.Services;
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// The bool converts to object converter sample.
    /// </summary>
    public partial class ListItemToStringConverterPage : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the counter.
        /// </summary>
        private int counter = 0;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ListItemToStringConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public ListItemToStringConverterPage(ConverterSampleViewModel viewModel)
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
        /// The EmptyRowsButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void EmptyRowsButton_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.StringArray = Array.Empty<string>();
            this.ViewModel.ItemCollection = new ObservableCollection<BindingItem>();
        }

        /// <summary>
        /// The FillRowsButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void FillRowsButton_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.StringArray = FakeDataSource.GetStringArray();
            // this.ViewModel.StringArray = new string[] { "Apple", "Banana", "Cherry", "Date", "Elderberry" };
            this.ViewModel.ItemCollection = FakeDataSource.GetItemCollection();
            this.ViewModel.ItemCollection.AddRange(
                [
                new BindingItem() { Name = "Michael", DoubleValue = -1.8, Count = this.counter++, Age = 48, Country = "Germany" },
                new BindingItem() { Name = "Sarah", DoubleValue = 2.2, Count = this.counter++, Age = 35, Country = "USA" },
                new BindingItem() { Name = "Anna", DoubleValue = 3.9, Count = this.counter++, Age = 28, Country = "UK" },
                new BindingItem() { Name = "John", DoubleValue = -4.5, Count = this.counter++, Age = 52, Country = "Canada" },
                new BindingItem() { Name = "Linda", DoubleValue = -5.9, Count = this.counter++, Age = 41, Country = "Australia" },
                new BindingItem() { Name = "Thomas", DoubleValue = 0.0, Count = this.counter++, Age = 48, Country = "Germany" },
                ]);
        }

        #endregion
    }
}
