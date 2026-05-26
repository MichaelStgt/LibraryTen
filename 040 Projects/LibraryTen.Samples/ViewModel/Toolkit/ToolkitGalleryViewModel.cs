// <copyright file="ToolkitGalleryViewModel.cs" company="Behr, Michael">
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
    /// Defines the <see cref="ToolkitGalleryViewModel" />.
    /// </summary>
    public partial class ToolkitGalleryViewModel : ObservableViewModel
    {
        private static SampleItem CreateItem<TView>(string name = "_ No display name defined _.", string description = "_ No description available _.")
            where TView : NavigableElement
        {
            //Type type = typeof(T);
            Type viewType = typeof(TView);

            var attribute = viewType.GetCustomAttribute<Attributes.SampleInfoAttribute>();

            return new SampleItem
            {
                // Use the friendly DisplayName from the attribute, 
                // or fall back to the class name if the attribute is missing.
                Name = attribute?.DisplayName ?? name, // "No display name defined.",
                TypeName = viewType.Name,
                Description = attribute?.Description ?? description, // "No description available.",
                PageName = viewType.Name,
            };
        }

        #region Fields

        // [ObservableProperty]

        /// <summary>
        /// Defines the converterCollection.
        /// </summary>
        private ICollection<SampleItem>? itemCollection;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolkitGalleryViewModel"/> class.
        /// </summary>
        public ToolkitGalleryViewModel()
        {
            var list = new List<SampleItem>
            {
                CreateItem<SfTimePickerSamplesPage>(),
                CreateItem<SfColorsPage>(),
            };

            this.ItemCollection = new ObservableCollection<SampleItem>(list.OrderBy(ob => ob.Name));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        public ICollection<SampleItem>? ItemCollection
        {
            get => this.itemCollection;
            set => this.SetProperty(ref this.itemCollection, value);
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
