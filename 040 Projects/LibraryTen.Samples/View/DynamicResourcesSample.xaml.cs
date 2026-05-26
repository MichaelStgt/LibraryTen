// <copyright file="DynamicResourcesSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.Resources;

    public enum Theme
    {
        Light,
        Dark
    }

    /// <summary>
    /// Defines the <see cref="DynamicResourcesSample" />.
    /// </summary>
    public partial class DynamicResourcesSample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicResourcesSample"/> class.
        /// </summary>
        public DynamicResourcesSample()
        {
            this.InitializeComponent();

            if (this.currentTheme is LightTheme)
            {
                this.ThemePicker.SelectedItem = Theme.Light;
            }
            else
            {

                this.ThemePicker.SelectedItem = Theme.Dark;
            }
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the currentTheme.
        /// </summary>
        private ResourceDictionary? currentTheme =>
            Application.Current!.Resources.MergedDictionaries
            .FirstOrDefault(md => md is LightTheme || md is DarkTheme);

        #endregion

        #region Methods

        /// <summary>
        /// The ReplaceTheme.
        /// </summary>
        /// <param name="theme">The theme<see cref="Theme"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task ReplaceTheme(Theme theme)
        {
            ICollection<ResourceDictionary>? mergedDictionaries = Application.Current!.Resources.MergedDictionaries;
            if (mergedDictionaries != null)
            {
                if (this.currentTheme != null)
                {
                    mergedDictionaries.Remove(this.currentTheme);
                }

                switch (theme)
                {
                    case Theme.Dark:
                        mergedDictionaries.Add(new DarkTheme());
                        break;
                    case Theme.Light:
                    default:
                        mergedDictionaries.Add(new LightTheme());
                        break;
                }
                this.StatusLabel.Text = $"{theme.ToString()} theme loaded.";
                // await Shell.Current.GoToAsync("..");
            }
        }

        /// <summary>
        /// The OnPickerSelectionChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private async void OnPickerSelectionChanged(object sender, EventArgs e)
        {
            Picker picker = (Picker)sender;
            if (picker != null)
            {
                Theme theme = (Theme)picker.SelectedItem;
                if ((this.currentTheme is LightTheme && theme == Theme.Light) || (this.currentTheme is DarkTheme && theme == Theme.Dark))
                {
                    this.StatusLabel.Text = $"{theme.ToString()} theme already loaded.";
                    return;
                }

                await this.ReplaceTheme(theme);
            }
        }

        #endregion
    }
}
