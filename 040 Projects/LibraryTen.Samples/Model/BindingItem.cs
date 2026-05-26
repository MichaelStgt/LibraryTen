// <copyright file="BindingItem.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Model
{
    using CommunityToolkit.Mvvm.ComponentModel;

    /// <summary>
    /// Defines the <see cref="BindingItem" />.
    /// </summary>
    public partial class BindingItem : ObservableObject
    {
        #region Properties

        /// <summary>
        /// Gets or sets the Age.
        /// </summary>
        [ObservableProperty]
        public partial int? Age
        {
            get; set;
        }

        [ObservableProperty]
        public partial TimeSpan? ComeToWorldTime
        {
            get; set;
        }

        [ObservableProperty]
        public partial DateTime? BirthDate
        {
            get; set;
        }

        // private string? name;

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        [ObservableProperty]
        public partial int? Count
        {
            get; set;
        }

        [ObservableProperty]
        public partial double DoubleValue
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Country.
        /// </summary>
        [ObservableProperty]
        public partial string? Country
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [ObservableProperty]
        public partial string? Name
        {
            get; set;
        }

        #endregion
    }
}
