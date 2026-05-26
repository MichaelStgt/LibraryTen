// <copyright file="CustomerListViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.ViewModel
{
    // using System.Collections.ObjectModel;
    // using CommunityToolkit.Mvvm.ComponentModel;
    // using CommunityToolkit.Mvvm.Input;
    // using LibraryTen.LicenseTool.Model;
    // using LibraryTen.LicenseTool.Repositories;
    // using LibraryTen.LicenseTool.View;

    /// <summary>
    /// Defines the <see cref="CustomerListViewModel" />.
    /// </summary>
    public partial class CustomerListViewModel : ObservableObject
    {
        #region Fields

        /// <summary>
        /// Defines the licenseRepo.
        /// </summary>
        private readonly GeneratedLicenseRepository licenseRepo;

        /// <summary>
        /// Defines the repo.
        /// </summary>
        private readonly CustomerRepository repo;

        /// <summary>
        /// Defines the customers.
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Customer> customers = new();

        //public CustomerListViewModel(CustomerRepository repository)
        //{
        //    repo = repository;
        //    // LoadCustomersCommand.Execute(null);
        //}

        /// <summary>
        /// Defines the isFirstLoad.
        /// </summary>
        private bool isFirstLoad = true;

        /// <summary>
        /// Defines the isRefreshing.
        /// </summary>
        [ObservableProperty]
        private bool isRefreshing;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerListViewModel"/> class.
        /// </summary>
        /// <param name="repository">The repository<see cref="CustomerRepository"/>.</param>
        /// <param name="licenseRepository">The licenseRepository<see cref="GeneratedLicenseRepository"/>.</param>
        public CustomerListViewModel(
        CustomerRepository repository,
        GeneratedLicenseRepository licenseRepository)
        {
            this.repo = repository;
            this.licenseRepo = licenseRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The AddCustomerAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task AddCustomerAsync()
        {
            await Shell.Current.GoToAsync(nameof(CustomerEditPage));
        }

        /// <summary>
        /// The DeleteCustomerAsync.
        /// </summary>
        /// <param name="customer">The customer<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task DeleteCustomerAsync(Customer customer)
        {
            bool answer = await Shell.Current.DisplayAlert(
                "Delete Customer",
                $"Are you sure you want to delete '{customer.Name}'?",
                "Delete",
                "Cancel");

            if (!answer)
            {
                return;
            }

            _ = await this.repo.DeleteAsync(customer);
            await this.LoadCustomersAsync();
        }

        /// <summary>
        /// The EditCustomerAsync.
        /// </summary>
        /// <param name="customer">The customer<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task EditCustomerAsync(Customer customer)
        {
            await Shell.Current.GoToAsync($"{nameof(CustomerEditPage)}?id={customer.Id}");
        }

        /// <summary>
        /// The GenerateForCustomerAsync.
        /// </summary>
        /// <param name="customer">The customer<see cref="Customer"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task GenerateForCustomerAsync(Customer customer)
        {
            if (customer == null)
            {
                return;
            }

            //await Shell.Current.GoToAsync(
            //    $"{nameof(LicenseGenerationPage)}?id={customer.Id}");
            await Shell.Current.GoToAsync($"{nameof(LicenseGenerationPage)}?id={customer.Id}");
        }

        /// <summary>
        /// The LoadCustomersAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task LoadCustomersAsync()
        {
            if (this.IsRefreshing)
            {
                // this.IsRefreshing = false;  // Prevent multiple simultaneous refreshes
                return;
            }

            // First load should not show the ActivityIndicator
            if (!this.isFirstLoad)
            {
                this.IsRefreshing = true;
            }

            var list = await this.repo.GetAllAsync();

            this.Customers.Clear();
            //foreach (var c in list)
            //    Customers.Add(c);
            foreach (var c in list)
            {
                // Count generated licenses for this customer
                c.LicenseCount = await this.licenseRepo.CountForCustomerAsync(c.Id);

                this.Customers.Add(c);
            }

            this.IsRefreshing = false;
            this.isFirstLoad = false;
        }

        /// <summary>
        /// The LoadCustomersAsyncOld.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task LoadCustomersAsyncOld()
        {
            this.IsRefreshing = true;

            var list = await this.repo.GetAllAsync();
            this.Customers.Clear();

            foreach (var c in list)
            {
                // Count generated licenses for this customer
                c.LicenseCount = await this.licenseRepo.CountForCustomerAsync(c.Id);

                this.Customers.Add(c);
            }

            this.IsRefreshing = false;
            this.isFirstLoad = false;
        }

        #endregion
    }
}
