// <copyright file="RollerView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="RollerView" />.
    /// </summary>
    public partial class RollerView : ContentView
    {
        #region Constants

        /// <summary>
        /// Defines the ResetThreshold.
        /// </summary>
        private const int ResetThreshold = 10;

        #endregion

        #region Fields

        /// <summary>
        /// Defines the collection.
        /// </summary>
        private readonly CustomCollectionView collection;

        /// <summary>
        /// Defines the looped.
        /// </summary>
        private readonly List<object> looped = new();

        /// <summary>
        /// Defines the RepeatCount.
        /// </summary>
        public int RepeatCount = 10;

        /// <summary>
        /// Defines the collectionChildren.
        /// </summary>
        private List<VisualElement> collectionChildren = new List<VisualElement>();

        /// <summary>
        /// Defines the isScrolling.
        /// </summary>
        private bool isScrolling;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RollerView"/> class.
        /// </summary>
        public RollerView()
        {
            this.collection = new CustomCollectionView
            {
                ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical),
                HeightRequest = 120,
                MinimumWidthRequest = 10,
                HorizontalOptions = LayoutOptions.Center,
                VerticalScrollBarVisibility = ScrollBarVisibility.Never,
                SelectionMode = SelectionMode.Single,
            };

            this.collection.SelectionChangedCommandParameter = this;

            // Replace this with a ItemTemplate BindableProperty
            this.collection.ItemTemplate = new DataTemplate(() =>
            {
                var lbl = new Label
                {
                    // Todo: Replace this with BinableProperties
                    Margin = new Thickness(12, 8),
                    FontSize = this.ItemFontSize,
                    TextColor = this.ItemTextColor,
                    BackgroundColor = Colors.Transparent, // this.ItemBackgroundColor,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                };

                lbl.SetBinding(Label.TextProperty, ".");
                // return a TabItemLabel to easily be able to set the TextColor
                var grid = new Grid { Padding = 4, HorizontalOptions = LayoutOptions.Center };
                grid.Children.Add(lbl);
                return grid; //  lbl;
            });

            this.collection.Scrolled += this.Collection_Scrolled;
            this.collection.SelectionChanged += this.Collection_SelectionChanged1;
            this.Content = this.collection;
        }

        #endregion

        #region Events

        /// <summary>
        /// Defines the Scrolled.
        /// </summary>
        public event EventHandler<ItemsViewScrolledEventArgs>? Scrolled;

        /// <summary>
        /// Defines the SelectionChanged.
        /// </summary>
        public event EventHandler<Microsoft.Maui.Controls.SelectionChangedEventArgs>? SelectionChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CollectionChildren.
        /// </summary>
        public List<VisualElement> CollectionChildren
        {
            get => this.collectionChildren;
            set
            {
                this.collectionChildren = value;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The Collection_Scrolled.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="ItemsViewScrolledEventArgs"/>.</param>
        private void Collection_Scrolled(object? sender, ItemsViewScrolledEventArgs e)
        {
            this.isScrolling = true;

            if (this.looped.Count == 0)
            {
                return;
            }

            var midVisible = e.CenterItemIndex;
            if (midVisible < 0 || midVisible >= this.looped.Count)
            {
                return;
            }

            if (this.SelectedItem != this.looped[midVisible])
            {
                this.SelectedItem = this.looped[midVisible];
            }

            if (midVisible < ResetThreshold || midVisible > this.looped.Count - ResetThreshold)
            {
                if (this.SelectedItem != null)
                {
                    var middleIndex = this.looped.Count / 2;

                    this.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);
                }
            }

            this.isScrolling = false;
            // Todo: Test this, once we test the DateTimeRollerPicker
            // I just added this to let the DateTimeRollerPicker compile without errors
            this.Scrolled?.Invoke(this, e);
        }

        /// <summary>
        /// The Collection_SelectionChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="SelectionChangedEventArgs"/>.</param>
        private void Collection_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            this.Dispatcher.Dispatch(() =>
            {
                if (e.CurrentSelection != null && this.SelectedItem != e.CurrentSelection.FirstOrDefault())
                {
                    this.SetValue(SelectedItemProperty, e.CurrentSelection.FirstOrDefault());

                }
            });
        }

        /// <summary>
        /// The Collection_SelectionChanged1.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="Microsoft.Maui.Controls.SelectionChangedEventArgs"/>.</param>
        private void Collection_SelectionChanged1(object? sender, Microsoft.Maui.Controls.SelectionChangedEventArgs e)
        {
            // this.SelectionChanged?.Invoke(sender, new SelectionChangedEventArgs(e.PreviousSelection, e.CurrentSelection));
            this.SelectionChanged?.Invoke(sender, e);
        }

        /// <summary>
        /// The OnScrolled.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="ItemsViewScrolledEventArgs"/>.</param>
        private void OnScrolled(object? sender, ItemsViewScrolledEventArgs e)
        {
            this.isScrolling = true;

            if (this.looped.Count == 0)
            {
                return;
            }

            var midVisible = e.CenterItemIndex;
            if (midVisible < 0 || midVisible >= this.looped.Count)
            {
                return;
            }

            if (this.SelectedItem != this.looped[midVisible])
            {
                this.SelectedItem = this.looped[midVisible];
            }

            if (midVisible < ResetThreshold || midVisible > this.looped.Count - ResetThreshold)
            {
                if (this.SelectedItem != null)
                {
                    var middleIndex = this.looped.Count / 2;

                    this.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);
                }
            }

            this.isScrolling = false;
        }

        #endregion
    }
}
