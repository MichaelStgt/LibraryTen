// <copyright file="CustomerEditViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.LicenseTool.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using Library.LicenseTool.Model;
    using Library.LicenseTool.Repositories;
    using Library.LicenseTool.Model;
    using Library.LicenseTool.Repositories;
    using System.Collections.ObjectModel;

    /// <summary>
    /// Defines the <see cref="CustomerEditViewModel" />.
    /// </summary>
    [QueryProperty(nameof(CustomerId), "id")]
    public partial class CustomerEditViewModel : ObservableObject
    {
        #region Fields

        /// <summary>
        /// Defines the repo.
        /// </summary>
        private readonly CustomerRepository repo;

        /// <summary>
        /// Defines the customerId.
        /// </summary>
        [ObservableProperty]
        private int customerId;

        /// <summary>
        /// Defines the defaultExpiryMonths.
        /// </summary>
        [ObservableProperty]
        private int defaultExpiryMonths = 12;

        /// <summary>
        /// Defines the email.
        /// </summary>
        [ObservableProperty]
        private string? email;

        /// <summary>
        /// Defines the name.
        /// </summary>
        [ObservableProperty]
        private string name = string.Empty;

        /// <summary>
        /// Defines the note.
        /// </summary>
        [ObservableProperty]
        private string? note;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerEditViewModel"/> class.
        /// </summary>
        /// <param name="r">The r<see cref="CustomerRepository"/>.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0290:Use primary constructor", Justification = "<Pending>")]
        public CustomerEditViewModel(CustomerRepository r)
        {
            this.repo = r;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The LoadCustomerAsync.
        /// </summary>
        /// <param name="id">The id<see cref="int"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task LoadCustomerAsync(int id)
        {
            var c = await this.repo.GetAsync(id);
            if (c == null)
            {
                return;
            }

            this.Name = c.Name;
            this.Email = c.Email;
            this.Note = c.Note;
            this.DefaultExpiryMonths = c.DefaultExpiryMonths;
        }

        /// <summary>
        /// The OnCustomerIdChanged.
        /// </summary>
        /// <param name="value">The value<see cref="int"/>.</param>
        partial void OnCustomerIdChanged(int value)
        {
            if (value > 0)
                _ = LoadCustomerAsync(value);
        }

        /// <summary>
        /// The SaveAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                await Shell.Current.DisplayAlert("Error", "Name is required.", "OK");
                return;
            }

            if (this.CustomerId == 0)
            {
                _ = await this.repo.InsertAsync(new Customer
                {
                    Name = this.Name,
                    Email = this.Email,
                    Note = this.Note,
                    DefaultExpiryMonths = this.DefaultExpiryMonths,
                });
            }
            else
            {
                _ = await this.repo.UpdateAsync(new Customer
                {
                    Id = this.CustomerId,
                    Name = this.Name,
                    Email = this.Email,
                    Note = this.Note,
                    DefaultExpiryMonths = this.DefaultExpiryMonths,
                });
            }

            await Shell.Current.GoToAsync("..");
        }

        #endregion
    }
}
