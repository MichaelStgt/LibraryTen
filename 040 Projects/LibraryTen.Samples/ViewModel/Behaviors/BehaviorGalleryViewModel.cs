// <copyright file="BehaviorGalleryViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Diagnostics;
    using System.Reflection;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Attributes;
    using LibraryTen.Samples.Model;

    /// <summary>
    /// Defines the <see cref="BehaviorGalleryViewModel" />.
    /// </summary>
    public partial class BehaviorGalleryViewModel : ObservableViewModel
    {
        #region Fields

        /// <summary>
        /// Defines the itemCollection.
        /// </summary>
        private ICollection<SampleItem>? itemCollection;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BehaviorGalleryViewModel"/> class.
        /// </summary>
        public BehaviorGalleryViewModel()
        {
            var list = new List<SampleItem>
            {
                // CreateItem<BottomSheetSample>(),
                SampleItem.CreateItem<BottomSheetSample>(),
                SampleItem.CreateItem<BehaviorTemplate>(),
                SampleItem.CreateItem<EventToCommandPage>(), // ❤️

            };

            foreach (var item in list)
            {
                Debug.WriteLine($"Sample Item: {item.Name}, Type: {item.TypeName}");
                Type t = Type.GetType($"LibraryTen.Samples.View.{item.TypeName}") ?? throw new NullReferenceException($"Type not found: LibraryTen.Samples.View.{item.TypeName}");
                // Routing.RegisterRoute(item.TypeName, Type.GetType($"LibraryTen.Samples.View.{item.TypeName}"));
                Routing.RegisterRoute(item.TypeName, t);
            }

            this.ItemCollection = new ObservableCollection<SampleItem>(list.OrderBy(ob => ob.Name));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        public ICollection<SampleItem>? ItemCollection
        {
            get => this.itemCollection; set => this.SetProperty(ref this.itemCollection, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsToggled.
        /// </summary>
        [ObservableProperty]
        private partial bool IsToggled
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
