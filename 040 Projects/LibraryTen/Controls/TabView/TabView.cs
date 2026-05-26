// <copyright file="TabViewV1.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections.ObjectModel;

    /// <summary>
    /// Defines the <see cref="TabView" />.
    /// Todo: Add the Events once the TabItem selection changes
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "<Pending>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1101:Prefix local calls with this", Justification = "<Pending>")]
    [ContentProperty(nameof(TabItemCollection))]
    public partial class TabView : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the ContentContainer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private Grid? ContentContainer;

        /// <summary>
        /// Defines the isRendered.
        /// </summary>
        private bool isRendered;

        /// <summary>
        /// Defines the TabBar.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private HorizontalStackLayout TabBar = new HorizontalStackLayout { HorizontalOptions = LayoutOptions.Fill };

        /// <summary>
        /// Defines the TabBarScrollView.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private ScrollView TabBarScrollView = new ScrollView { Orientation = ScrollOrientation.Horizontal };

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TabView"/> class.
        /// </summary>
        public TabView()
        {
            this.TabItemCollection = new ObservableCollection<TabItem>();
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnHandlerChanged.
        /// </summary>
        protected async override void OnHandlerChanged()
        {
            base.OnHandlerChanged();

            if (!this.isRendered)
            {
                this.isRendered = await this.RenderTabItems().ConfigureAwait(false);
            }
        }

        /// <summary>
        /// The AddItem.
        /// </summary>
        /// <param name="tabItem">The tabItem<see cref="TabItem"/>.</param>
        private void AddItem(TabItem tabItem)
        {
            if (tabItem == null)
            {
                return;
            }

            var current = this.TabItemCollection.IndexOf(tabItem);
            tabItem.IsSelected = current == this.SelectedIndex;

            this.TabBar.Add(this.ViewForHeader(tabItem));

            this.ContentContainer.Add(tabItem.Content, 0, 1);
        }

        /// <summary>
        /// The InitializeComponent.
        /// </summary>
        private void InitializeComponent()
        {
            this.ContentContainer = new Grid
            {
                ColumnSpacing = 0,
                RowSpacing = 0,
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Star),
                },
            };
            this.TabBarScrollView.Content = this.TabBar;
            this.ContentContainer.Add(this.TabBarScrollView, 0, 0);
            this.Content = this.ContentContainer;
        }

        //private async Task<bool> Render()
        //{
        //    // Simulate some delay
        //    // await Task.Delay(1000);
        //    // this.Content = new Label { Text = "I have been rendered now" };
        //    // Label l = this.ContentContainer.OfType<Label>().FirstOrDefault();

        //    // if (l != null)
        //    // {
        //    //    l.Text += "I have been rendered now! "; // $" Tab Item {i} added ";
        //    // }

        //    this.RenderTabItems();
        //    // await Task.Yield();
        //    return true;
        //}

        /// <summary>
        /// The RenderTabItems.
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        private /* async */ Task<bool> RenderTabItems()
        {
            this.TabBar.Children.Clear();
            foreach (TabItem? item in this.TabItemCollection)
            {
                this.AddItem(item);
            }

            return Task.FromResult(true);
        }

        /// <summary>
        /// The ViewForHeader.
        /// </summary>
        /// <param name="tabItem">The tabItem<see cref="TabItem"/>.</param>
        /// <returns>The <see cref="View"/>.</returns>
        private View ViewForHeader(TabItem tabItem)
        {
            View? view = tabItem.HeaderContent;
            // Todo: Check what happens, once the TabItem is set back to visibile
            view?.IsVisible = tabItem.IsVisible;
            this.UpdateIndicatorVisual(tabItem);
            this.UpdateLabelVisual(tabItem);
            this.UpdateVisualState(tabItem);
            var itemIndex = this.TabItemCollection.IndexOf(tabItem);
            if (string.IsNullOrEmpty(tabItem.Title) && tabItem.ImageSource == null)
            {
                // If no Title and no ImageSource is set, we create a default Label
                tabItem.Title = $"Tab {itemIndex + 1}";
            }
            TapGestureRecognizer tgr = new TapGestureRecognizer();

            tgr.Command = new Command<TabItem>((ti) =>
            {
                // var itemIndex = this.TabItemCollection.IndexOf(ti);
                this.SelectedIndex = itemIndex;
            });

            tgr.CommandParameter = tabItem;
            view?.GestureRecognizers.Add(tgr);
            return view ?? throw new NotImplementedException();


        }

        #endregion
    }
}
