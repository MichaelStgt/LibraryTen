// <copyright file="CurrencyCollectionViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using MVVMBaseTen.Common;
    using MVVMBaseTen.ViewModel;

    public class CurrencyCollectionViewModel
        : MVVMBase.ViewModel.BaseCollectionViewModel<CurrencyModel>, ITransientDependency
    {
        protected override async Task LoadItemCollectionCommandImplementation()
        {
            this.IsBusy = true;

            try
            {
                try
                {
                    IEnumerable<CurrencyModel> itemCollection = await this.ItemTable!.ReadItemsAsync().ConfigureAwait(false);
                    this.ItemCollection = new System.Collections.ObjectModel.ObservableCollection<CurrencyModel>(itemCollection.OrderBy(ob => ob.ItemOrder));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            catch (Exception)
            {
                Debug.WriteLine("Error occurred");
            }
            finally
            {
                this.IsBusy = false;
            }
        }

        #region Constructors

        public CurrencyCollectionViewModel(MVVMBase.Abstractions.ICloudService? cloudService)
        : base(cloudService)
        {
            this.Title = "Default Currencies";
            this.SelectionMode = SelectionMode.Single;
        }

        #endregion
    }
}
