// <copyright file="BottomSheet.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using LibraryTen.Extensions;
    // using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// Based on:
    /// https://github.com/VladislavAntonyuk/MauiSamples/blob/main/BottomSheet/Platforms/Windows/PageExtensions.cs.
    /// </summary>
    [ContentProperty(nameof(ItemTemplate))]
    public partial class BottomSheet : Microsoft.Maui.Controls.ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the page.
        /// </summary>
        private Microsoft.Maui.Controls.Page? page;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BottomSheet"/> class.
        /// </summary>
        public BottomSheet()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The Open.
        /// </summary>
        public void Open()
        {
            this.IsOpen = true;
        }

        /// <summary>
        /// The InitializeComponent.
        /// </summary>
        internal void InitializeComponent()
        {
            if (this.IsOpen)
            {
                this.IsVisible = false;
            }
        }

        // View? originalContent = default;

        /// <summary>
        /// The OnChildAdded.
        /// </summary>
        /// <param name="child">The child<see cref="Element"/>.</param>
        protected override void OnChildAdded(Element child)
        {
            if (child is View)
            {
                // this.originalContent = child as View;
                // base.OnChildAdded(child);
                base.Content = null;
                return;
            }
        }

        /// <summary>
        /// The OnHandlerChanged.
        /// </summary>
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();
            Window? x = this.FindParentOfType<IWindow>() as Window;

            var y = x?.Page;

            if (y is Shell s)
            {
                this.page = s.CurrentPage;
            }
        }

        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();
        }

        /// <summary>
        /// The OnIsOpenPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private async void OnIsOpenPropertyChanged(bool oldValue, bool newValue)
        {
            if (this.page == null)
            {
                ArgumentNullException.ThrowIfNull(this.page);
                //Window popOver = this.FindParentOfType<IWindow>() as Window;
                //var y = popOver?.Page;
                //if (y is Shell s)
                //{
                //    this.page = s.CurrentPage;
                //}
            }

            if (newValue)
            {
                //Window popOver = this.FindParentOfType<IWindow>() as Window;

                //var y = popOver?.Page;
                //if (y is Shell s)
                //{
                //    y = s.CurrentPage;
                //}

                //
                View? view = await this.ViewFor(this.BindingContext).ConfigureAwait(false);
                if (view != null)
                {
                    _ = await this.ShowBottomSheet(this.page, view, true);
                }


                // _ = await this.ShowBottomSheet(this.page, this.originalContent, true);

                //if (this.originalContent is View v)
                //{
                //    _ = await this.ShowBottomSheet(this.page, v, true);
                //}
                //else if (this.ItemTemplate != null)
                //{
                //    //View? view = await this.ViewFor(this.BindingContext).ConfigureAwait(false);
                //    //_ = await this.ShowBottomSheet(this.page, view, true);
                //}

                // _ = await this.ShowBottomSheet(Application.Current.MainPage, view, true);
            }
            else if (newValue == false)
            {
                this.Close();
            }
        }

        #endregion
    }
}
