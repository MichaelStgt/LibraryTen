// <copyright file="ProductsViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using MVVMBaseTen.Common;
    using MVVMBaseTen.ViewModel;
    using System.Collections.ObjectModel;

    /// <summary>
    /// Defines the <see cref="ProductsViewModel" />.
    /// </summary>
    public partial class ProductsViewModel : ObservableViewModel, ISingletonDependency
    {
        #region Fields

        /// <summary>
        /// Defines the context.
        /// </summary>
        private readonly DatabaseContext context;

        /// <summary>
        /// Defines the selectedItem.
        /// </summary>
        private Product? selectedItem;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductsViewModel"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="DatabaseContext"/>.</param>
        public ProductsViewModel(DatabaseContext context)
        {
            this.context = context;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the BusyText.
        /// </summary>
        [ObservableProperty]
        public partial string? BusyText
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the IsBusy.
        /// </summary>
        [ObservableProperty]
        public partial bool? IsBusy
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the OperatingProduct.
        /// </summary>
        [ObservableProperty]
        public partial Product? OperatingProduct { get; set; } = new();

        /// <summary>
        /// Gets or sets the Products.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<Product> Products { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether ProductSelected.
        /// </summary>
        [ObservableProperty]
        public partial bool ProductSelected
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the SelectedItem.
        /// </summary>
        public Product? SelectedItem
        {
            get
            {
                return this.selectedItem;
            }
            set
            {
                this.SetProperty(ref this.selectedItem, value);
                this.ProductSelected = value != null;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The LoadProductsAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task LoadProductsAsync()
        {
            await this.ExecuteAsync(async () =>
            {
                var products = await this.context.GetAllAsync<Product>();
                // Debug.WriteLine(products.Count());
                if (products is not null && products.Any())
                {
                    // this.Products ??= new ObservableCollection<Product>();
                    // Todo: Find a better way to initialize this
                    this.Products = new ObservableCollection<Product>();

                    foreach (var product in products)
                    {
                        this.Products.Add(product);
                    }
                }
            }, "Fetching products...");
        }

        /// <summary>
        /// The DeleteProductAsync.
        /// </summary>
        /// <param name="id">The id<see cref="string"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        // private async Task DeleteProductAsync(int id)
        private async Task DeleteProductAsync(string id)
        {
            await this.ExecuteAsync(async () =>
            {
                if (await this.context.DeleteItemByKeyAsync<Product>(id))
                {
                    var product = this.Products.FirstOrDefault(p => p.Id == id);
                    if (product is not null)
                    {
                        _ = this.Products.Remove(product);
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Delete Error", "Product was not deleted", "Ok");
                }
            }, "Deleting product...");
        }

        /// <summary>
        /// The ExecuteAsync.
        /// </summary>
        /// <param name="operation">The operation<see cref="Func{Task}?"/>.</param>
        /// <param name="busyText">The busyText<see cref="string?"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task ExecuteAsync(Func<Task>? operation, string? busyText = null)
        {
            this.IsBusy = true;
            this.BusyText = busyText ?? "Processing...";
            try
            {
                if (operation is not null)
                {
                    await operation.Invoke();
                    await Task.Delay(50);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally
            {
                this.IsBusy = false;
                this.BusyText = "Processing...";
            }
        }

        /// <summary>
        /// The SaveProductAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task SaveProductAsync()
        {
            if (this.SelectedItem is null)
            {
                await Shell.Current.DisplayAlertAsync("Error", "No product selected", "Ok");
                return;
            }

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            (bool? isValid, string? errorMessage) = this.SelectedItem.Validate();
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            if (!isValid == true)
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", errorMessage, "Ok");
                return;
            }

            var busyText = this.SelectedItem.Id == string.Empty ? "Creating product..." : "Updating product...";
            await this.ExecuteAsync(async () =>
            {
                var x = await this.context.Exists<Product>(this.SelectedItem?.Id);
                if (x)
                {
                    // Update product

                    if (!await this.context.UpdateItemAsync<Product>(this.SelectedItem!))
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Product updation error", "Ok");
                        return;
                    }

                    await Shell.Current.DisplayAlertAsync("OK", "Product updated successfully", "Ok");
                    // return;
                }
                else
                {
                    // this.SelectedItem?.Id = Guid.NewGuid().ToString("N");
                    await this.context.AddItemAsync<Product>(this.SelectedItem!);
                    await Shell.Current.DisplayAlertAsync("OK", "Product created successfully", "Ok");
                    // return;
                }

                return;
                if (await this.context.Exists<Product>(w => w.Id == this.SelectedItem.Id))
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Product with the same ID already exists", "Ok");
                    return;
                }

                if (string.IsNullOrWhiteSpace(this.SelectedItem.Id))
                {
                    this.SelectedItem.Id = Guid.NewGuid().ToString("N");
                    await this.context.AddItemAsync<Product>(this.SelectedItem);
                }
                else
                {
                    // Update product

                    if (!await this.context.UpdateItemAsync<Product>(this.SelectedItem))
                    {
                        await Shell.Current.DisplayAlertAsync("Error", "Product updation error", "Ok");
                        return;
                    }
                }
                // this.SetOperatingProductCommand.Execute(new());
            }, busyText);
            this.SelectedItem = null;
            await this.LoadProductsAsync();
        }

        ///// <summary>
        ///// The SaveProductAsyncOld.
        ///// </summary>
        ///// <returns>The <see cref="Task"/>.</returns>
        //[RelayCommand]
        //private async Task SaveProductAsyncOld()
        //{
        //    //if (this.SelectedItem is null)
        //    //{
        //    //    await Shell.Current.DisplayAlertAsync("Error", "No product selected", "Ok");
        //    //    return;
        //    //}

        //    if (this.OperatingProduct is null)
        //    {
        //        return;
        //    }

        //    (bool isValid, string? errorMessage) = this.OperatingProduct.Validate();
        //    // (bool isValid, string? errorMessage) = this.SelectedItem.Validate();
        //    if (!isValid)
        //    {
        //        await Shell.Current.DisplayAlertAsync("Validation Error", errorMessage, "Ok");
        //        return;
        //    }

        //    // var busyText = this.OperatingProduct.Id == 0 ? "Creating product..." : "Updating product...";
        //    var busyText = this.OperatingProduct.Id == string.Empty ? "Creating product..." : "Updating product...";
        //    await this.ExecuteAsync(async () =>
        //    {
        //        if (string.IsNullOrWhiteSpace(this.OperatingProduct.Id))
        //        {
        //            // this.OperatingProduct.Id = Guid.NewGuid().ToString("N");
        //            this.SelectedItem.Id = Guid.NewGuid().ToString("N");
        //            // Create product
        //            // await this.context.AddItemAsync<Product>(this.OperatingProduct);
        //            await this.context.AddItemAsync<Product>(this.SelectedItem);
        //            // this.Products.Add(this.OperatingProduct);
        //        }
        //        // else 
        //        //if (this.OperatingProduct.Id == 0)
        //        //{
        //        //    // this.OperatingProduct.Id = Guid.NewGuid().ToString("N");
        //        //    // Create product
        //        //    await this.context.AddItemAsync<Product>(this.OperatingProduct);
        //        //    this.Products.Add(this.OperatingProduct);
        //        //}
        //        else
        //        {
        //            // Update product
        //            // if (await this.context.UpdateItemAsync<Product>(this.OperatingProduct))
        //            if (await this.context.UpdateItemAsync<Product>(this.SelectedItem))
        //            {
        //                //Product? productCopy = this.OperatingProduct.Clone();
        //                //if (productCopy is null)
        //                //{
        //                //    await Shell.Current.DisplayAlertAsync("Error", "Product updation error", "Ok");
        //                //    return;
        //                //}

        //                //var index = this.Products.IndexOf(this.OperatingProduct);
        //                //this.Products.RemoveAt(index);

        //                //this.Products.Insert(index, item: productCopy);
        //                // await this.LoadProductsAsync().ConfigureAwait(false);
        //            }
        //            else
        //            {
        //                await Shell.Current.DisplayAlertAsync("Error", "Product updation error", "Ok");
        //                return;
        //            }
        //        }
        //        // this.SetOperatingProductCommand.Execute(new());
        //    }, busyText);
        //    // this.OperatingProduct = null;
        //    this.SelectedItem = null;
        //    await this.LoadProductsAsync();
        //}

        ///// <summary>
        ///// The SetOperatingProduct.
        ///// </summary>
        ///// <param name="product">The product<see cref="Product?"/>.</param>
        //[RelayCommand]
        //private void SetOperatingProduct(Product? product)
        //{
        //    Application.Current?.Dispatcher.Dispatch(() =>
        //     {
        //         if (product == null)
        //         {
        //             this.OperatingProduct = new();
        //             return;
        //         }
        //         else
        //         {
        //             this.OperatingProduct = product;
        //         }
        //     });
        //}

        /// <summary>
        /// The SetProduct.
        /// </summary>
        /// <param name="item">The item<see cref="Product?"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task SetProduct(Product? item)
        {
            Application.Current?.Dispatcher.Dispatch(() =>
            {
                if (item == null)
                {
                    this.SelectedItem = new();
                    return;
                }
                else
                {
                    this.SelectedItem = item;
                }
            });
        }

        #endregion
    }
}
