// <copyright file="SampleItem.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Model
{
    using System.Reflection;
    using CommunityToolkit.Mvvm.ComponentModel;
    using LibraryTen.Samples.Model;

    /// <summary>
    /// Defines the <see cref="SampleItem" />.
    /// </summary>
    public partial class SampleItem : BaseModel
    {
        public static SampleItem CreateItem<TView>(string name = "_ No display name defined _.", string description = "_ No description available _.")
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

        #region Properties

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [ObservableProperty]
        public partial string Description
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [ObservableProperty]
        public partial string TypeName
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [ObservableProperty]
        public partial string Name
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the PageName.
        /// </summary>
        [ObservableProperty]
        public partial string PageName
        {
            get; set;
        }

        [ObservableProperty]
        public partial Type Type
        {
            get; set;
        }

        #endregion
    }
}
