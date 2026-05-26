// <copyright file="SimplyfiedControlGalleryView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using System.Reflection;

    // using LibraryTen.VisualAssets.ViewModel;

    /// <summary>
    /// The simplyfied control gallery view.
    /// </summary>
    public partial class SimplyfiedControlGalleryView : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the timer.
        /// </summary>
        IDispatcherTimer? timer;

        #endregion

        /// <summary>
        /// Gets or sets the view model.
        /// </summary>
        /// <value>A MauiControlSamplesViewModel</value>
        public MauiControlSamplesViewModel? ViewModel
        {
            get; set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SimplyfiedControlGalleryView"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public SimplyfiedControlGalleryView(MauiControlSamplesViewModel viewModel)
        {
            this.InitializeComponent();
            this.ViewModel = viewModel; // new SimplyfiedControlGalleryViewModel();
            this.ViewModel.GroupName = "ColorsGroup";
            this.ViewModel.SelectedValue = "Red";

            BindingContext = this.ViewModel;
        }

        // ~SimplyfiedControlGalleryView() => timer?.Tick -= OnTimerTick;
        ~SimplyfiedControlGalleryView()
        {
            progressBar.Progress = 0.5;
            timer?.Tick -= OnTimerTick;
            timer = null;

        }

        /// <summary>
        /// On appearing.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Tick += this.OnTimerTick;
            timer.Start();
        }

        /// <summary>
        /// The OnTimerTick.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        void OnTimerTick(object? sender, EventArgs e)
        {
            try
            {
                progressBar.Progress += 0.025;
                if (progressBar.Progress == 1)
                {
                    progressBar.Progress = 0;
                    // timer.Stop();
                }
            }
            catch (Exception)
            {
                Debug.WriteLine("An error occurred while updating the progress bar.");
            }


        }

        /// <summary>
        /// On picker selected index changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void OnPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;

            if (picker.SelectedIndex == -1)
            {
                BoxViewSample.Color = Colors.Black;
            }
            else
            {
                string colorName = picker.Items[picker.SelectedIndex];
                FieldInfo? colorField = typeof(Colors).GetRuntimeField(colorName);
                BoxViewSample.Color = (Color)(colorField?.GetValue(null) ?? Colors.Transparent);
            }
        }

        ///// <summary>
        ///// On colors radio button checked changed.
        ///// </summary>
        ///// <param name="sender">The sender.</param>
        ///// <param name="e">The E.</param>
        //void OnColorsRadioButtonCheckedChanged(object? sender, CheckedChangedEventArgs e)
        //{
        //    RadioButton? button = sender as RadioButton;
        //    if (button != null)
        //    {
        //        colorLabel.Text = $"You have chosen: {button.Content}";
        //    }
        //}

        /// <summary>
        /// On fruits radio button checked changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        void OnFruitsRadioButtonCheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            RadioButton? button = sender as RadioButton;
            if (button != null)
            {
                fruitLabel.Text = $"You have chosen: {button.Content}";
            }
        }

        //private void RadioColorsStacklayoutGroupButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        //{
        //    RadioButton? button = sender as RadioButton;
        //    if (button != null)
        //    {
        //        colorsLabel.Text = $"You have chosen: {button.Content}";
        //    }
        //}
    }
}
