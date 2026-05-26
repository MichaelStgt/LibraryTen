// <copyright file="ColorSamplesViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Samples.Model;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;

    /// <summary>
    /// Defines the <see cref="ColorSamplesViewModel" />.
    /// </summary>
    public partial class ColorSamplesViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ColorSamplesViewModel"/> class.
        /// </summary>
        public ColorSamplesViewModel()
        {
            var list = new List<SampleItem>
            {
                SampleItem.CreateItem<SolidColorBrushPage>(),
                SampleItem.CreateItem<ThemeColorsPage>(),
            };

            foreach (var item in list)
            {
                Debug.WriteLine($"Sample Item: {item.Name}, Type: {item.TypeName}");
                Type t = Type.GetType($"LibraryTen.Samples.View.{item.TypeName}") ?? throw new NullReferenceException($"Type not found: LibraryTen.Samples.View.{item.TypeName}");
                Routing.RegisterRoute(item.TypeName, t);
            }

            this.ItemCollection = new ObservableCollection<SampleItem>(list.OrderBy(ob => ob.Name));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ICollection<SampleItem>? ItemCollection
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The SetProduct.
        /// </summary>
        /// <param name="item">The item<see cref="SampleItem?"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task PageSelected(SampleItem? item)
        {
            string route = item?.TypeName ?? string.Empty;
            var navigationParameter = new ShellNavigationQueryParameters
            {
                { "Title", item?.Name ?? string.Empty },
                { "Description", item?.Description ?? string.Empty }
            };

            if (!string.IsNullOrEmpty(route))
            {
                await Shell.Current.GoToAsync(route, navigationParameter);
            }
        }

        #endregion
    }
}
