// <copyright file="MainWindowViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;

    /// <summary>
    /// The main window view model.
    /// </summary>
    public partial class MainWindowViewModel : ObservableViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
        /// </summary>
        public MainWindowViewModel()
        {
            this.Title = string.Empty;
        }

        public MainWindowViewModel(string? title = default, string? subTitle = default, bool showTitleBar = false)
        {
            this.Title = title;
            this.Subtitle = subTitle;
            this.ShowTitleBar = showTitleBar;
        }

        /// <summary>
        /// The subtitle.
        /// </summary>
        private string? subtitle = "TitleBar demo";

        /// <summary>
        /// Gets or sets the subtitle.
        /// </summary>
        /// <value>A string</value>
        public string? Subtitle
        {
            get
            {
                return this.subtitle;
            }

            set
            {
                this.SetProperty(ref this.subtitle, value);
            }
        }

        /// <summary>
        /// Show title bar.
        /// </summary>
        private bool showTitleBar = true;

        /// <summary>
        /// Gets or sets a value indicating whether show title bar.
        /// </summary>
        /// <value>A bool</value>
        public bool ShowTitleBar
        {
            get
            {
                return this.showTitleBar;
            }

            set
            {
                this.SetProperty(ref this.showTitleBar, value);
            }
        }
    }
}
