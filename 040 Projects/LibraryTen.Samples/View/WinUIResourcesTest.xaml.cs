// <copyright file="WinUIResourcesTest.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Defines the <see cref="WinUIResourcesTest" />.
    /// </summary>
    public partial class WinUIResourcesTest : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the time.
        /// </summary>
        private TimeSpan time = DateTime.Now.TimeOfDay;

        /// <summary>
        /// Defines the count.
        /// </summary>
        private int count = 0;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WinUIResourcesTest"/> class.
        /// </summary>
        public WinUIResourcesTest()
        {
            this.InitializeComponent();
            this.BindingContext = this;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Count.
        /// </summary>
        [Display(Name = "Count", Description = "CountDescription", ResourceType = typeof(Resources.Strings.AppResources))]
        [DisplayName("Test the Count Property")]
        public int Count
        {
            get => this.count;
            set
            {
                this.count = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        /// Gets or sets the Time.
        /// </summary>
        [Display(Name = "ChooseTime", Description = "ChooseTime", ResourceType = typeof(Resources.Strings.AppResources))]

        public TimeSpan Time
        {
            get
            {
                return this.time;
            }
            set
            {
                this.time = value;
                this.OnPropertyChanged();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCounterClicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            this.count++;

            if (this.count == 1)
            {
                this.CounterBtn.Text = $"Clicked {this.count} time";
            }
            else
            {
                this.CounterBtn.Text = $"Clicked {this.count} times";
            }

            SemanticScreenReader.Announce(this.CounterBtn.Text);
        }

        #endregion
    }
}
