// <copyright file="MainPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace ControlGallery
{
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="MainPage" />.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainPage"/> class.
        /// </summary>
        public MainPage()
        {
            this.InitializeComponent();

            NavigateCommand = new Command<Type>(
                async (Type pageType) =>
                {
                    Page page = (Page)Activator.CreateInstance(pageType);
                    await Navigation.PushAsync(page);
                });

            BindingContext = this;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the NavigateCommand.
        /// </summary>
        public ICommand NavigateCommand { get; private set; }

        #endregion
    }
}
