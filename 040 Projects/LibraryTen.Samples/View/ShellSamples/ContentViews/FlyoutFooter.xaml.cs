// <copyright file="FlyoutFooter.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="FlyoutFooter" />.
    /// </summary>
    public partial class FlyoutFooter : ContentView
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FlyoutFooter"/> class.
        /// </summary>
        public FlyoutFooter()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        private void CloseApplicationGesture_Tapped(object sender, TappedEventArgs e)
        {
            IReadOnlyList<Window>? x = Application.Current?.Windows;
            if (x != null)
            {
                foreach (Window? w in x)
                {
                    if (w != null)
                    {
                        Application.Current?.CloseWindow(w);
                    }
                }
            }

            Application.Current?.Quit();
        }
        #endregion
    }
}
