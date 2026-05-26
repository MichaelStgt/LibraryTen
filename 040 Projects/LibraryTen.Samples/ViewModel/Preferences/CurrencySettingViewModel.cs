// <copyright file="CurrencySettingViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System.Collections.ObjectModel;
    using MVVMBase.Abstractions;

    /// <summary>
    /// Defines the <see cref="CurrencySettingViewModel" />.
    /// </summary>
    public partial class CurrencySettingViewModel : MVVMBase.ViewModel.BaseCollectionViewModel<CurrencyModel> // : ObservableObject
    {
        #region Fields

        /// <summary>
        /// Defines the currencies.
        /// </summary>
        private ObservableCollection<CurrencyModel> currencies;

        /// <summary>
        /// Defines the preferences1.
        /// </summary>
        private IPreferences preferences1;

        // private ICloudService cloudService;

        //[ObservableProperty]
        //private CurrencyModel _selectedCurrency;

        /// <summary>
        /// Defines the selectedCurrency.
        /// </summary>
        private CurrencyModel? selectedCurrency;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencySettingViewModel"/> class.
        /// </summary>
        /// <param name="cloudService">The cloudService<see cref="ICloudService"/>.</param>
        /// <param name="preferences">The preferences<see cref="IPreferences"/>.</param>
        public CurrencySettingViewModel(MVVMBase.Abstractions.ICloudService cloudService, IPreferences preferences/*,*/ /*CurrencyDatabase currencyDatabase,*/ /*SettingsService settingsService*/)
            : base(cloudService)
        {
            this.preferences1 = preferences;
            // this.cloudService = cloudService;

            // this._currencyDatabase = currencyDatabase;
            // this._settingsService = settingsService;
            this.currencies = new ObservableCollection<CurrencyModel>();

            // Fire-and-forget initialization
            _ = this.InitializeAsync();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Currencies.
        /// </summary>
        public ObservableCollection<CurrencyModel> Currencies
        {
            get
            {
                return this.currencies;
            }
            set
            {
                this.SetProperty(ref this.currencies, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedCurrency.
        /// </summary>
        public CurrencyModel? SelectedCurrency
        {
            get
            {
                return this.selectedCurrency;
            }

            set
            {
                // this.selectedCurrency = value;
                //this.OnPropertyChanged(nameof(SelectedCurrency));
                this.SetProperty(ref this.selectedCurrency, value);
                this.OnSelectedCurrencyChanged(value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Loads all necessary data when the ViewModel is created.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task InitializeAsync()
        {
            // 1. Ensure the database is seeded with currency data
            // await this._currencyDatabase.LoadCurrenciesIfNeededAsync();

            // 2. Fetch all currencies to populate the picker
            ICloudTable<CurrencyModel>? currencyTable = this.CloudService?.GetTable<CurrencyModel>();
            if (currencyTable != null)
            {
                // var currencyList = await this._currencyDatabase.GetCurrenciesAsync();
                var currencyList = await currencyTable.ReadItemsAsync();

                var sortedAndDistinctCurrencies = currencyList/*.Where(w => w.AlphabeticCode == "USD")*/
                    .OrderByDescending(c => c.Priority)
                    .DistinctBy(db => db.AlphabeticCode)
                    .Select(g => g)
                    .OrderByDescending(db => db.Priority)
                    .ThenBy(tb => tb.AlphabeticCode);
                //var distinctList = currencyList
                //    .GroupBy(c => c.AlphabeticCode)
                //    .Select(g => g.First())
                //    .OrderBy(c => c.Name)
                //    .ToList();

                //var sortedAndDistinctCurrencies = currencyList
                //        // 1. Group all entries by the 3-character currency code.
                //        .GroupBy(c => c.AlphabeticCode)
                //        // 2. From each group, select only the first item to get a distinct list.
                //        .Select(g => g.First())
                //        // 3. Sort the distinct list. First, by Priority in DESCENDING order (1 comes before 0).
                //        .OrderByDescending(c => c.Priority)
                //        // 4. For items with the same priority, sort them by Name alphabetically.
                //        .ThenBy(c => c.Name)
                //        // 5. Execute the query and convert the result to a List.
                //        .ToList();

                // var sortedAndDistinctCurrencies2 = currencyList
                //    // 1. Group all entries by the clean 3-character currency code.
                //    .GroupBy(c => c.AlphabeticCode)
                //    // 2. From each group, select a single, definitive representative.
                //    //    We do this by ordering the items within the group by Priority and taking the top one.
                //    .Select(g => g.OrderByDescending(c => c.Priority).First())
                //    // 3. Now that we have a truly distinct list, sort the entire list.
                //    //    First, by Priority in DESCENDING order (1 comes before 0).
                //    .OrderByDescending(c => c.Priority)
                //    // 4. For items with the same priority, sort them by Name alphabetically.
                //    .ThenBy(c => c.Name)
                //    // 5. Execute the query.
                //    .ToList();

                // this.Currencies = new ObservableCollection<CurrencyModel>(currencyList);
                this.Currencies = new ObservableCollection<CurrencyModel>(sortedAndDistinctCurrencies);

                // 3. Get the user's saved default currency code
                // var defaultCode = this._settingsService.DefaultCurrencyCode;
                var defaultCode = PreferencesService.Current.DefaultCurrency;
                // 4. Set the picker's selected item to the user's default
                // this.SelectedCurrency = this.Currencies!.FirstOrDefault(c => c.AlphabeticCode == defaultCode) ?? this.Currencies!.FirstOrDefault();
                this.SelectedCurrency = this.Currencies!.FirstOrDefault(c => c.Symbol == defaultCode) ?? this.Currencies!.FirstOrDefault();
                // this.SelectedCurrency = this.Currencies!.FirstOrDefault(c => c.AlphabeticCode == defaultCode) ?? this.Currencies!.FirstOrDefault();
            }
        }

        /// <summary>
        /// Handles changes to the SelectedCurrency property.
        /// When the user picks a new currency, this saves it as their new default.
        /// </summary>
        /// <param name="value">The value<see cref="CurrencyModel"/>.</param>
        private void OnSelectedCurrencyChanged(CurrencyModel? value)
        {
            if (value == null)
            {
                return;
                // throw new NotImplementedException();
            }

            if (value != null)
            {
                //if (!Debugger.IsAttached)
                //{
                // _settingsService.DefaultCurrencyCode = value.AlphabeticCode;
                // PreferencesService.Current.DefaultCurrency = value.AlphabeticCode;
                PreferencesService.Current.DefaultCurrency = value.Symbol;
                //}
            }
        }

        #endregion
    }
}
