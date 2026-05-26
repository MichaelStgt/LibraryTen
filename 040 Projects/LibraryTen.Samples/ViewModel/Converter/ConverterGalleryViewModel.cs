// <copyright file="ConverterGalleryViewModel.cs" company="Behr, Michael">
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
    using LibraryTen.Converter;
    using LibraryTen.Samples.Model;

    /// <summary>
    /// Defines the <see cref="ConverterGalleryViewModel" />.
    /// </summary>
    public partial class ConverterGalleryViewModel : ObservableViewModel
    {
        #region Fields

        /// <summary>
        /// Defines the converterCollection.
        /// </summary>
        private ICollection<SampleItem>? converterCollection;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ConverterGalleryViewModel"/> class.
        /// </summary>
        public ConverterGalleryViewModel()
        {
            var list = new List<SampleItem>
            {
                CreateItem<BoolToObjectConverter, BoolToObjectConverterPage>(),
                CreateItem<ColorsConverterPage, ColorsConverterPage>(),
                CreateItem<CompareConverter<IComparable, object>, CompareConverterPage>(),
                CreateItem<CryptographyConverter, CryptographyConverterSamplePage>(),
                CreateItem<DateToStringConverter, DateToStringConverterPage>(),
                CreateItem<DebuggerAttachedConverter, DebuggerAttachedConverterPage>(),
                CreateItem<DoubleToIntConverter, DoubleToIntConverterPage>(),
                CreateItem<EnumToBoolConverter, EnumToBoolConverterPage>(),
                CreateItem<EnumToColorConverter, EnumToColorConverterPage>(),
                CreateItem<EnumToIntConverter, EnumToIntConverterPage>(),
                CreateItem<FlaggedEnumToBoolConverter, FlaggedEnumToBoolConverterPage>(),
                CreateItem<FuncValueToBoolConverter, BindToFuncConverterPage>(),
                CreateItem<GeneralRoundConverter, GeneralRoundConverterPage>(),
                CreateItem<GeneralRoundConverter2  , GeneralRoundConverterPage2>(),
                CreateItem<GeneralRoundConverter3, GeneralRoundConverterPage3>(),
                CreateItem<InvertBooleanConverter, InvertBooleanConverterPage>(),
                CreateItem<IsEqualConverter, IsEqualConveterPage>(),
                CreateItem<IsNotEqualConverter, IsNotEqualConveterPage>(),
                CreateItem<IndexToArrayItemConverter, IndexToArrayItemConverterPage>(),
                CreateItem<ListToStringConverter, ListItemToStringConverterPage>(),
                CreateItem<MathExpressionConverter, MathExpressionConverterPage>(),
                CreateItem<MultiMathExpressionConverter, MultiMathExpressionConverterPage>(),
                CreateItem<MathExpressionConverter, MathExpressionConverterPage>(),
                CreateItem<RoundAnyConverter, RoundAnyConverterPage>(),

                CreateItem<TimeToStringConverter, TimeToStringConverterPage>(),
            };

            foreach (var item in list)
            {
                Debug.WriteLine($"Sample Item: {item.Name}, Type: {item.TypeName}");
                Type t = Type.GetType($"LibraryTen.Samples.View.{item.PageName}") ?? throw new NullReferenceException($"Type not found: LibraryTen.Samples.View.{item.TypeName}");
                Routing.RegisterRoute(item.PageName, t);
            }

            this.ConverterCollection = new ObservableCollection<SampleItem>(list.OrderBy(ob => ob.Name));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ConverterCollection.
        /// </summary>
        public ICollection<SampleItem>? ConverterCollection
        {
            get => this.converterCollection; set => this.SetProperty(ref this.converterCollection, value);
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
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TView">.</typeparam>
        /// <param name="name">The name<see cref="string"/>.</param>
        /// <param name="description">The description<see cref="string"/>.</param>
        /// <returns>The <see cref="SampleItem"/>.</returns>
        private static SampleItem CreateItem<T, TView>(/*string pageName,*/ string name = "_ No display name defined _.", string description = "_ No description available _.")
        where TView : NavigableElement
        {
            Type type = typeof(T);
            Type viewType = typeof(TView);

            // todo: Add stuff to use the service helper if needed
            // erviceHelper.SetService<TView>();
            // ServiceHelper.SetService<IView, BindableObject>(type.Name, new ConverterSampleViewModel());
            var attribute = type.GetCustomAttribute<ConverterInfoAttribute>();

            return new SampleItem
            {
                // Use the friendly DisplayName from the attribute, 
                // or fall back to the class name if the attribute is missing.
                Name = attribute?.DisplayName ?? name, // "No display name defined.",
                TypeName = type.Name,
                Description = attribute?.Description ?? description, // "No description available.",
                PageName = viewType.Name,
                Type = type,
            };
        }

        ///// <summary>
        ///// Creates the item.
        ///// </summary>
        ///// <typeparam name="T">.</typeparam>
        ///// <param name="pageName">The page name.</param>
        ///// <param name="name">The name.</param>
        ///// <param name="description">The description.</param>
        ///// <returns>A SampleItem.</returns>
        //private static SampleItem CreateItem<T>(string pageName, string name = "_ No display name defined _.", string description = "_ No description available _.")
        //{
        //    Type type = typeof(T);
        //    Type t = Type.GetType($"LibraryTen.Samples.View.{pageName}") ?? throw new NullReferenceException($"Type not found: LibraryTen.Samples.View.{pageName}");
        //    // todo: Add stuff to use the service helper if needed
        //    // ServiceHelper.SetService<T>(pageName);
        //    // ServiceHelper.SetService<IView, BindableObject>(type.Name, new ConverterSampleViewModel());
        //    var attribute = type.GetCustomAttribute<ConverterInfoAttribute>();

        //    return new SampleItem
        //    {
        //        // Use the friendly DisplayName from the attribute, 
        //        // or fall back to the class name if the attribute is missing.
        //        Name = attribute?.DisplayName ?? name, // "No display name defined.",
        //        TypeName = type.Name,
        //        Description = attribute?.Description ?? description, // "No description available.",
        //        PageName = pageName,
        //        Type = t,
        //    };
        //}

        ///// <summary>
        ///// Creates the item.
        ///// </summary>
        ///// <param name="pageName">The page name.</param>
        ///// <param name="name">The name.</param>
        ///// <param name="description">The description.</param>
        ///// <returns>A SampleItem.</returns>
        //private static SampleItem CreateItem(string pageName, string name = "No display name defined.", string description = "No description available.")
        //{
        //    //Type type = typeof(T);
        //    //var attribute = type.GetCustomAttribute<ConverterInfoAttribute>();

        //    return new SampleItem
        //    {
        //        // Use the friendly DisplayName from the attribute, 
        //        // or fall back to the class name if the attribute is missing.
        //        Name = name, // "No display name defined.",
        //        TypeName = "No type defined",
        //        Description = description, // "No description available.",
        //        PageName = pageName,
        //        Type = typeof(object)   
        //    };
        //}

        /// <summary>
        /// The SetProduct.
        /// </summary>
        /// <param name="item">The item<see cref="SampleItem?"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task PageSelected(SampleItem? item)
        {
            string route = item?.PageName ?? string.Empty;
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
