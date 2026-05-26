// <copyright file="ControlsSampleViewModel.cs" company="Behr, Michael">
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
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Samples.Model;

    /// <summary>
    /// Defines the <see cref="ControlsSampleViewModel" />.
    /// </summary>
    public partial class ControlsSampleViewModel : ObservableViewModel
    {
        [ObservableProperty]
        public partial bool IsContextButtonVisible
        {
            get; set;
        } = false;

        [RelayCommand]
        private void FirstContextMenu()
        {
            // this.IsContextButtonVisible = true;
            Debug.WriteLine("Show Context Menu executed");
        }

        [RelayCommand]
        private void SecondContextMenu()
        {
            // this.IsContextButtonVisible = false;
            Debug.WriteLine("Hide Context Menu executed");
        }

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void ShowContextMenu()
        {
            this.IsContextButtonVisible = true;
            Debug.WriteLine("Show Context Menu executed");
        }

        [RelayCommand]
        private void HideContextMenu()
        {
            this.IsContextButtonVisible = false;
            Debug.WriteLine("Hide Context Menu executed");
        }

        #region Fields

        /// <summary>
        /// Defines the counter.
        /// </summary>
        private int counter = 0;

        /// <summary>
        /// Defines the isToggled.
        /// </summary>
        private bool isToggled = false;

        /// <summary>
        /// Defines the selectedDate.
        /// </summary>
        private DateTime? selectedDate = DateTime.Now.Date;

        /// <summary>
        /// Defines the selectedPaymentState.
        /// </summary>
        private PaymentState? selectedPaymentState = PaymentState.Pending;

        /// <summary>
        /// Defines the selectedTime.
        /// </summary>
        private TimeSpan? selectedTime = DateTime.Now.TimeOfDay;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlsSampleViewModel"/> class.
        /// </summary>
        public ControlsSampleViewModel()
        {
            this.Count = 10;
            this.ItemCollection = new ObservableCollection<BindingItem>();
            this.ItemCollection =
            [
                new BindingItem() { Name = "Michael", Count = this.counter++, Age = 48, Country = "Germany" },
                new BindingItem() { Name = "Sarah", Count = this.counter++, Age = 35, Country = "USA" },
                new BindingItem() { Name = "Anna", Count = this.counter++, Age = 28, Country = "UK" },
                new BindingItem() { Name = "John", Count = this.counter++, Age = 52, Country = "Canada" },
                new BindingItem() { Name = "Linda", Count = this.counter++, Age = 41, Country = "Australia" },
                new BindingItem() { Name = "Thomas", Count = this.counter++, Age = 48, Country = "Germany" },
                new BindingItem() { Name = "Alina", Count = this.counter++, Age = 35, Country = "USA" },
                new BindingItem() { Name = "Malena", Count = this.counter++, Age = 28, Country = "UK" },
                new BindingItem() { Name = "Jonny", Count = this.counter++, Age = 17, Country = "Canada" },
                new BindingItem() { Name = "Lindi", Count = this.counter++, Age = 41, Country = "Australia" },
            ];
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        [ObservableProperty]
        public partial long Count
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsToggled.
        /// </summary>
        public bool IsToggled
        {
            get => this.isToggled;
            set
            {
                this.SetProperty(ref this.isToggled, value);
            }
        }

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<BindingItem> ItemCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the SelectedDate.
        /// </summary>
        public DateTime? SelectedDate
        {
            get => this.selectedDate; set => this.SetProperty(ref this.selectedDate, value);
        }

        // [ObservableProperty]

        /// <summary>
        /// Gets or sets the SelectedPaymentState.
        /// </summary>
        public /*partial*/ PaymentState? SelectedPaymentState
        {
            get
            {
                return this.selectedPaymentState;
            }

            set
            {
                this.SetProperty(ref this.selectedPaymentState, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedTime.
        /// </summary>
        public TimeSpan? SelectedTime
        {
            get => this.selectedTime; set => this.SetProperty(ref this.selectedTime, value);
        }

        /// <summary>
        /// Gets or sets the slider value.
        /// </summary>
        [ObservableProperty]
        public partial double SliderValue { get; set; } = 50;

        #endregion

        #region Methods

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void AddItem()
        {
            this.ItemCollection.Add(new Model.BindingItem
            {
                Name = $"Item {this.counter}",
                Count = this.counter
            });

            this.counter++;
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

        /// <summary>
        /// The Toggle.
        /// </summary>
        [RelayCommand]
        private void Toggle()
        {
            this.IsToggled = !this.IsToggled;
        }

        #endregion
    }
}
