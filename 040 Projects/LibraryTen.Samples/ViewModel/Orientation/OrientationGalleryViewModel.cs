// <copyright file="OrientationGalleryViewModel.cs" company="Behr, Michael">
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
    /// Defines the <see cref="OrientationGalleryViewModel" />.
    /// </summary>
    public partial class OrientationGalleryViewModel : ObservableViewModel
    {
        #region Fields

        // [ObservableProperty]

        /// <summary>
        /// Defines the itemCollection.
        /// </summary>
        private ICollection<SampleItem>? itemCollection;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationGalleryViewModel"/> class.
        /// </summary>
        public OrientationGalleryViewModel()
        {
            var list = new List<SampleItem>
            {
                // The DevicePlugin is not supported on Windows and Mac Catalyst
                // as well as the DeviceOrientationService which uses it.
                // do only use it on Android and iOS.
                // There, the Device Orientation can also be locked.
                // Try, which one will work better on the platform, either the Service or the Plugin.
                CreateItem<DeviceOrientationServicePage>(),
                CreateItem<DeviceOrientationPluginPage>(),
                CreateItem<DeviceDisplayInfoPage>(),
                CreateItem<DisplayOrientationExample>(),
                CreateItem<OrientationExample>(),
                CreateItem<OrientationMixedExample>(),
                CreateItem<PageOrientationExample>(),
                CreateItem<ViewOrientationExample>(),
                // CreateItem<SfColorsPage>(),
            };
            foreach (var item in list)
            {
                Debug.WriteLine($"Sample Item: {item.Name}, Type: {item.TypeName}");
                Type t = Type.GetType($"LibraryTen.Samples.View.{item.TypeName}") ?? throw new NullReferenceException($"Type not found: LibraryTen.Samples.View.{item.TypeName}");
                // Routing.RegisterRoute(item.TypeName, Type.GetType($"LibraryTen.Samples.View.{item.TypeName}"));
                Routing.RegisterRoute(item.TypeName, t);

                //Routing.RegisterRoute(item.TypeName, Type.GetType($"LibraryTen.Samples.View.{item.TypeName}"));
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
        /// The CreateItem.
        /// </summary>
        /// <typeparam name="TView">.</typeparam>
        /// <param name="name">The name<see cref="string"/>.</param>
        /// <param name="description">The description<see cref="string"/>.</param>
        /// <returns>The <see cref="SampleItem"/>.</returns>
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
                try
                {
                    await Shell.Current.GoToAsync(route, navigationParameter);
                }
                catch (Exception)
                {

                    throw;
                }

            }
        }

        #endregion
    }
}
