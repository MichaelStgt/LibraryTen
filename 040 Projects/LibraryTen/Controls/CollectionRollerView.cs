// <copyright file="CollectionRollerView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections.ObjectModel;
    using System.Linq;

    /// <summary>
    /// The collection roller view.
    /// </summary>
    public class CollectionRollerView : Microsoft.Maui.Controls.CollectionView
    {
        #region Fields

        /// <summary>
        /// Defines the ScrollingDeltaProperty.
        /// </summary>
        public static readonly BindableProperty ScrollingDeltaProperty =
            BindableProperty.Create(
            nameof(ScrollingDelta),
            typeof(int),
            typeof(CollectionRollerView),
            defaultValue: default,
            propertyChanged: OnScrollingDeltaPropertyChanged);

        /// <summary>
        /// Defines the itemCollection.
        /// </summary>
        private ObservableCollection<object> itemCollection = [];
        // private ICollection<object> itemCollection = new List<object>();
        // private ICollection<object> itemCollection = new ObservableCollection<object>();

        /// <summary>
        /// Defines the itemsSet.
        /// </summary>
        private bool itemsSet = false;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionRollerView"/> class.
        /// </summary>
        public CollectionRollerView()
        {
            // this.RemainingItemsThreshold = 10;
            this.SelectionChanged += this.CollectionRollerView_SelectionChanged;
            // this.Scrolled += this.CollectionRollerView_Scrolled;
            this.PropertyChanged += this.CollectionRollerView_PropertyChanged;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets ScrollingDelta.
        /// </summary>
        public int ScrollingDelta
        {
            get
            {
                return (int)this.GetValue(ScrollingDeltaProperty);
            }

            set
            {
                this.SetValue(ScrollingDeltaProperty, value);
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// On scrolling delta property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnScrollingDeltaPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            CollectionRollerView declaringType = (CollectionRollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnScrollingDeltaPropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// Collections the roller view selection changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void CollectionRollerView_SelectionChanged(object? sender, Microsoft.Maui.Controls.SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection != null && e.CurrentSelection.Count != 0)
            {
                this.ScrollTo(e.CurrentSelection[0], null, ScrollToPosition.Start, false);
            }
        }

        /// <summary>
        /// Collections the roller view property changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void CollectionRollerView_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(this.ItemsSource) && !this.itemsSet)
            {
                // List<object> checkBox = this.ItemsSource.Cast<object>().ToList();

                // //for (int i = 0; i < this.ScrollingDelta; i++)
                // //{
                // //    var item = checkBox[i];
                // //    checkBox.Remove(item);
                // //    checkBox.Insert(0, item);
                // //}

                // this.itemCollection = new ObservableCollection<object>();
                // this.itemCollection.AddRange(checkBox.TakeLast(this.ScrollingDelta));
                // this.itemCollection.AddRange(checkBox.Take(checkBox.Count() - this.ScrollingDelta));

                this.itemCollection = new ObservableCollection<object>(this.ItemsSource.Cast<object>().ToList());

                this.ItemsSource = this.itemCollection;
                this.itemsSet = true;
            }
        }

        /// <summary>
        /// On scrolled.
        /// </summary>
        /// <param name="e">The e <see cref="ItemsViewScrolledEventArgs"/>.</param>
        protected override void OnScrolled(ItemsViewScrolledEventArgs e)
        {
            base.OnScrolled(e);

            var first = e.FirstVisibleItemIndex;
            var last = e.LastVisibleItemIndex;

            if (this.itemCollection.Count > 0)
            {
                if (first <= 2)
                {
                    // var lastItem = this.itemCollection[this.itemCollection.Count() - 1];
                    var lastItem = this.itemCollection.Last();

                    //this.itemCollection.Remove(lastItem);
                    //this.itemCollection.Insert(0, lastItem);
                    // this.itemCollection.Move(first, 0);
                    this.itemCollection.Move(last, first);
                }

                if (last >= this.itemCollection.Count - 2)
                {
                    var firstItem = this.itemCollection.First();

                    // this.itemCollection.Remove(firstItem);
                    // this.itemCollection.Add(firstItem);
                    this.itemCollection.Move(first, last);
                }
            }
        }

        /// <summary>
        /// Collections the roller view scrolled.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        [Obsolete("Replaced by the above override.")]
        private void CollectionRollerView_Scrolled(object sender, ItemsViewScrolledEventArgs e)
        {
            // return;

            // this.CancelAnimations();

            var first = e.FirstVisibleItemIndex;
            var last = e.LastVisibleItemIndex;
            if (this.itemCollection.Count > 0)
            {
                if (first <= 1 /*&& this.itemCollection.Count() != 0*/)
                {
                    // var lastItem = this.itemCollection[this.itemCollection.Count() - 1];
                    var lastItem = this.itemCollection.Last();

                    this.itemCollection.Remove(lastItem);
                    this.itemCollection.Insert(0, lastItem);
                }

                if (last >= this.itemCollection.Count - 2 /* & this.itemCollection.Count() != 0 */)
                {
                    // var firstItem = this.itemCollection[0];
                    var firstItem = this.itemCollection.First();

                    this.itemCollection.Remove(firstItem);
                    this.itemCollection.Add(firstItem);
                }
            }

            return;

#pragma warning disable CS0162 // Unreachable code detected
            Debug.WriteLine($"FirstVisibleItemIndex: {first}, LastVisibleItemIndex: {last}");
#pragma warning restore CS0162 // Unreachable code detected

            // if (e.VerticalDelta < 0)
            // {
            //    var lastItem = this.itemCollection[this.itemCollection.Count() - 1];
            //    this.itemCollection.Remove(lastItem);
            //    this.itemCollection.Insert(0, lastItem);
            // }
            // else
            // {
            //    var firstItem = this.itemCollection[0];
            //    this.itemCollection.Remove(firstItem);
            //    this.itemCollection.Add(firstItem);
            // }

            // return;

            // int itemcounter = 0;
            if (this.itemCollection.Count != 0)
            {
                // if (first == 0 & this.itemCollection.Count() != 0)
                // if (first < this.ScrollingDelta / 2 && this.itemCollection.Count() != 0)
                // if (first <= this.ScrollingDelta && this.itemCollection.Count() != 0)
                if (first == this.ScrollingDelta && this.itemCollection.Count != 0)
                {
                    // var lastItem = this.itemCollection[this.itemCollection.Count - 1];
                    var lastItem = this.itemCollection[^1];
                    // int oldItemIndex = this.itemCollection.IndexOf(lastItem);
                    // this.itemCollection.Move(oldItemIndex, 0);
                    this.itemCollection.Remove(lastItem);
                    this.itemCollection.Insert(0, lastItem);
                    Debug.WriteLine($"Last item moved!");
                    // var lastItems = this.itemCollection.TakeLast(this.ScrollingDelta);

                    // foreach (var item in lastItems.OrderDescending())
                    // {
                    //    itemcounter++;
                    //    int oldItemIndex = this.itemCollection.IndexOf(item);
                    //    // this.itemCollection.Remove(item);
                    //    // this.itemCollection.Insert(0, item);
                    //    this.itemCollection.Move(oldItemIndex, 0);
                    //    Debug.WriteLine($"Items moved: ");
                    // }
                }
                else
                // if (last == (this.itemCollection.Count() - 1) && this.itemCollection.Count() != 0)
                if (last == this.itemCollection.Count - 1 && this.itemCollection.Count != 0)
                {
                    var firstItem = this.itemCollection[0];
                    // int oldItemIndex = this.itemCollection.IndexOf(firstItem);

                    // this.itemCollection.Move(0, this.itemCollection.Count() - 1);
                    this.itemCollection.Remove(firstItem);
                    this.itemCollection.Add(firstItem);
                    Debug.WriteLine($"First item moved!");
                    // var firstItems = this.itemCollection.Take(this.ScrollingDelta);

                    // foreach (var item in firstItems)
                    // {
                    //    itemcounter++;
                    //    int oldItemIndex = this.itemCollection.IndexOf(item);
                    //    // this.itemCollection.Remove(item);
                    //    // this.itemCollection.Insert(0, item);
                    //    this.itemCollection.Move(oldItemIndex, 0);
                    //    Debug.WriteLine($"Items moved: ");
                    // }
                }
            }

            return;

            // this.CancelAnimations();

            // var first = e.FirstVisibleItemIndex;
            // var last = e.LastVisibleItemIndex;

            if (e.VerticalDelta <= 0)
            {
                // if (first <= this.ScrollingDelta)
                // if (first == 0)
                // {
                //    List<object> lastitems = this.itemCollection.TakeLast(this.ScrollingDelta).ToList();

                // foreach (var item in lastitems.OrderDescending())
                //    {
                //        this.itemCollection.Remove(item);
                //        this.itemCollection.Insert(0, item);
                //    }
                // }
                // else

                if (first <= this.ScrollingDelta)
                {
                    // object lastItem = this.itemCollection.Last();

                    // this.itemCollection.Remove(lastItem);
                    // this.itemCollection.Insert(0, lastItem);
                    List<object> lastitems = this.itemCollection.TakeLast(this.ScrollingDelta).ToList();

                    foreach (var item in lastitems.OrderDescending())
                    {
                        this.itemCollection.Remove(item);
                        this.itemCollection.Insert(0, item);
                    }
                }
            }
            else if (e.VerticalDelta > 0)
            {
                if (last >= this.itemCollection.Count - /*1 + */this.ScrollingDelta)
                {
                    object firstItem = this.itemCollection.First();
                    this.itemCollection.Remove(firstItem);
                    this.itemCollection.Add(firstItem);
                }
            }
        }

        /// <summary>
        /// On scrolling delta property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnScrollingDeltaPropertyChanged(int oldValue, int newValue)
        {
        }
        #endregion Methods
    }
}
