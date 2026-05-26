// using ControlGallery.Models;

namespace LibraryTen.VisualAssets.ViewModel
{
    using LibraryTen.VisualAssets.Model;
    // using Microsoft.Maui.Controls;
    using Microsoft.Maui.Graphics;
    using System;
    using System.Collections.ObjectModel;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="RefreshViewDemoPageViewModel" />.
    /// </summary>
    public partial class RefreshViewDemoPageViewModel : MVVMBaseTen.ViewModel.ObservableViewModel
    {
        #region Constants

        /// <summary>
        /// Defines the RefreshDuration.
        /// </summary>
        const double RefreshDuration = 0.5;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the random.
        /// </summary>
        readonly Random random;

        /// <summary>
        /// Defines the itemNumber.
        /// </summary>
        int itemNumber = 1;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RefreshViewDemoPageViewModel"/> class.
        /// </summary>
        public RefreshViewDemoPageViewModel()
        {
            this.random = new Random();
            this.Items = new ObservableCollection<RefreshItem>();
            this.AddItems();
            // this.RefreshCommand = new Command(async () => await RefreshItemsAsync());
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether IsRefreshing.
        /// </summary>
        [ObservableProperty]
        public partial bool IsRefreshing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the Items.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<RefreshItem> Items { get; private set; }

        /// <summary>
        /// Gets the RefreshCommand.
        /// </summary>
        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await Task.Delay(TimeSpan.FromSeconds(RefreshDuration));
            AddItems();
            IsRefreshing = false;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The AddItems.
        /// </summary>
        void AddItems()
        {
            for (int i = 0; i < 50; i++)
            {
                Items.Add(new RefreshItem
                {
                    Color = Color.FromRgb(random.NextDouble(), random.NextDouble(), random.NextDouble()),
                    Name = $"Item {itemNumber++}"
                });
            }
        }

        ///// <summary>
        ///// The RefreshItemsAsync.
        ///// </summary>
        ///// <returns>The <see cref="Task"/>.</returns>
        //async Task RefreshItemsAsync()
        //{
        //    IsRefreshing = true;
        //    await Task.Delay(TimeSpan.FromSeconds(RefreshDuration));
        //    AddItems();
        //    IsRefreshing = false;
        //}

        #endregion
    }
}
