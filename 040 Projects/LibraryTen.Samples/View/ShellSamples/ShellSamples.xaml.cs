// <copyright file="ShellSamples.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ShellSamples" />.
    /// </summary>
    public partial class ShellSamples : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellSamples"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ShellSampleViewModel"/>.</param>
        public ShellSamples(ShellSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.ViewModel = viewModel;
            this.BindingContext = this;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ShellSampleViewModel ViewModel
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The DefaultShellSampleButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void DefaultShellSampleButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellDefaultSample();
            this.ViewModel.OpenInNewWindow(p);
        }

        /// <summary>
        /// The ShellContentStylingSampleButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ShellContentStylingSampleButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellContentStyling();
            this.ViewModel.OpenInNewWindow(p);
        }

        /// <summary>
        /// The ShellCustomTemplateSampleButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ShellCustomTemplateSampleButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellCustomTemplateSample();
            this.ViewModel.OpenInNewWindow(p);
        }

        /// <summary>
        /// The ShellDefaultTemplateButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ShellDefaultTemplateButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellDefaultTemplateSample();
            this.ViewModel.OpenInNewWindow(p);
        }

        /// <summary>
        /// The ShellLockedFlyoutSampleButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ShellLockedFlyoutSampleButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellLockedSample();
            this.ViewModel.OpenInNewWindow(p);
        }

        /// <summary>
        /// The ShellReplaceContentSampleButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ShellReplaceContentSampleButton_Clicked(object sender, EventArgs e)
        {
            SampleBaseShell p = new ShellReplaceContentSample();
            this.ViewModel.OpenInNewWindow(p);
        }

        #endregion
    }
}