// <copyright file="PersonalInformationViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System.Collections.ObjectModel;

    /// <summary>
    /// The personal information view model.
    /// </summary>
    public partial class PersonalInformationViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PersonalInformationViewModel"/> class.
        /// </summary>
        public PersonalInformationViewModel()
        {
            this.SelectedItems = new ObservableCollection<object>();
            this.SelectedItems.CollectionChanged += (s, e) =>
            {
                Debug.WriteLine($"SelectedItems CollectionChanged: Action={e.Action}, NewItems={e.NewItems?.Count}, OldItems={e.OldItems?.Count}");
            };

            if (Services.FakeDataSource.Current != null)
            {
                this.ItemCollection = Services.FakeDataSource.Current.ItemCollection;
            }
            else
            {
                this.ItemCollection = new Collection<BindingItem>();
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the IsEvenOrOdd.
        /// </summary>
        public Func<object, bool> IsEvenOrOddFunc
        {
            get
            {
                return this.IsEvenOrOdd;
            }
        }

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ICollection<BindingItem> ItemCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<object> SelectedItems
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the SelectedItem.
        /// </summary>
        [ObservableProperty]
        public partial BindingItem? SelectedItem
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the SelectedItemBorder.
        /// </summary>
        [ObservableProperty]
        public partial Brush? SelectedItemBorder
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The IsEvenOrOdd.
        /// </summary>
        /// <param name="number">The number<see cref="object"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        private /*static*/ bool IsEvenOrOdd(object number)
        {
            if (number is not int intNumber || intNumber % 2 == 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// The ExpanderTapped.
        /// </summary>
        /// <param name="pi">The bi<see cref="BindingItem"/>.</param>
        [RelayCommand]
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "<Pending>")]
        private void ExpanderTapped(BindingItem? pi)
        {
            if (pi == null)
            {
                Debug.WriteLine($"Expander was Tapped, but there's no CommandParameter defined!");
            }
            else
            {
                Debug.WriteLine($"Expander was Tapped, Hello {pi.Name}!");
            }
        }

        /// <summary>
        /// Long the pressed.
        /// </summary>
        /// <param name="pi">The bi.</param>
        [RelayCommand]
        private void LongPressed(BindingItem? pi)
        {
            //if (this.SelectedItems.Contains(pi!))
            //{
            //    this.SelectedItems.Remove(pi!);
            //}
            //else
            //{
            //    this.SelectedItems.Add(pi!);
            //}
            // this.SelectedItem = pi;
            ArgumentNullException.ThrowIfNull(pi);
            Debug.WriteLine($"Hello long pressed {pi.Name}!");
            this.SelectedItemBorder = new SolidColorBrush(Colors.Red);
        }

        /// <summary>
        /// The SelectionChanged.
        /// </summary>
        /// <param name="bi">The bi<see cref="BindingItem"/>.</param>
        [RelayCommand]
        private void SelectionChanged(BindingItem bi)
        {
            if (bi != null)
            {
                // Debug.WriteLine($"Hello selected {bi.Name}!");
                this.SelectedItemBorder = new SolidColorBrush(Colors.Transparent);
            }
        }

        #endregion
    }
}
