// <copyright file="NavigationPageDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="NavigationPageDemoPage" />.
    /// </summary>
    public partial class NavigationPageDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationPageDemoPage"/> class.
        /// </summary>
        public NavigationPageDemoPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnButtonClicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        async void OnButtonClicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string id = btn.StyleId;

            Assembly assembly = GetType().GetTypeInfo().Assembly;
            Type pageType = assembly.GetType("LibraryTen.VisualAssets.View." + id);
            Page page = (Page)Activator.CreateInstance(pageType);
            await Navigation.PushAsync(page);
        }

        #endregion
    }
}
