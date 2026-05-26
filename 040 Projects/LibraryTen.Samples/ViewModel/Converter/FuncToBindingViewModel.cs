// <copyright file="FuncToBindingViewModel.cs" company="Behr, Michael">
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
    using MVVMBaseTen.Common;
    using System.Collections.ObjectModel;

    /// <summary>
    /// Defines the <see cref="FuncToBindingViewModel" />.
    /// </summary>
    public partial class FuncToBindingViewModel : ObservableObject, ITransientDependency
    {
        #region Fields

        /// <summary>
        /// Defines the _counter.
        /// </summary>
        private int _counter = 0;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FuncToBindingViewModel"/> class.
        /// </summary>
        public FuncToBindingViewModel()
        {
            this.ItemCollection = new ObservableCollection<BindingItem>();
            for (var i = 0; i < 10; i++)
            {
                this.ItemCollection.Add(new Model.BindingItem
                {
                    Name = $"Item {this._counter}",
                    Count = this._counter
                });
                this._counter++;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the IsPrimeFunc.
        /// </summary>
        [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "<Resolved>")]
        public Func<object, bool> IsPrimeFunc => IsPrime;

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<BindingItem> ItemCollection
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The IsPrime.
        /// </summary>
        /// <param name="number">The number<see cref="object"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        private static bool IsPrime(object number)
        {
            if (number is not int intNumber || intNumber < 2)
            {
                return false;
            }

            for (var i = 2; i <= Math.Sqrt(intNumber); i++)
            {
                if (intNumber % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void AddItem()
        {
            this.ItemCollection.Add(new Model.BindingItem
            {
                Name = $"Item {this._counter}",
                Count = this._counter
            });

            this._counter++;
        }

        /// <summary>
        /// The RemoveItem.
        /// </summary>
        /// <param name="item">The item<see cref="BindingItem?"/>.</param>
        [RelayCommand]
        private void RemoveItem(BindingItem? item = null)
        {
            if (this.ItemCollection.Count == 0)
            {
                return;
            }

            if (item is null)
            {
                this.ItemCollection.Remove(this.ItemCollection.Last());
                return;
            }

            this.ItemCollection.Remove(item);
        }

        #endregion
    }
}
