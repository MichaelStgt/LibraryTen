// <copyright file="ExtendedEntry.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// The ExtendedEntry entry.
    /// this is a copy of the sample in
    /// maui-net7.0\src\Controls\samples\Controls.Sample\Controls\BordelessEntry\.
    /// </summary>
    public partial class ExtendedEntry : Entry, IEntry
    {
        #region Constants

        /// <summary>
        /// Defines the IsFocusedVisualState.
        /// </summary>
        // public const string IsFocusedVisualState = "IsFocused";
        public const string IsFocusedVisualState = "Focused";

        /// <summary>
        /// Defines the IsUnfocusedVisualState.
        /// </summary>
        // public const string IsUnfocusedVisualState = "IsUnfocused";
        public const string IsUnfocusedVisualState = "Unfocused";

        /// <summary>
        /// Defines the NormalVisualState.
        /// </summary>
        public const string NormalVisualState = "Normal";

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedEntry"/> class.
        /// </summary>
        public ExtendedEntry()
        {
            this.Focused += this.ExtendedEntry_Focused;
            this.Unfocused += this.ExtendedEntry_Unfocused;
            this.Loaded += this.ExtendedEntry_Loaded;
            this.Unloaded += this.ExtendedEntry_Unloaded;
            this.HandlerChanged += this.ExtendedEntry_HandlerChanged;
        }



        private void ExtendedEntry_HandlerChanged(object? sender, EventArgs e)
        {
            // throw new NotImplementedException();
        }

        // private void ExtendedEntry_Unloaded(object? sender, EventArgs e)
        // {
        //    this.TextChanged -= this.ExtendedEntry_TextChanged;
        // }

        #endregion

        #region Methods

        /// <summary>
        /// The ExtendedEntry_Focused.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="FocusEventArgs"/>.</param>
        private void ExtendedEntry_Focused(object? sender, FocusEventArgs e)
        {
            // throw new NotImplementedException("Check if the original Entry is already handling the Visual State like expected");
            // base.ChangeVisualState();
            // VisualStateManager.GoToState(this, IsFocusedVisualState);
        }

        /// <summary>
        /// The ExtendedEntryAutoSelect_Focused.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="FocusEventArgs"/>.</param>
        private async void ExtendedEntryAutoSelect_Focused(object? sender, FocusEventArgs e)
        {
            if (this.AutoSelect && this.SelectionLength == 0)
            {
                await this.Dispatcher.DispatchAsync(() =>
                {
                    this.CursorPosition = 0;
                    this.SelectionLength = this.Text != null ? this.Text.Length : 0;
                });
            }
        }

        /// <summary>
        /// The ExtendedEntry_Unfocused.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="FocusEventArgs"/>.</param>
        private void ExtendedEntry_Unfocused(object? sender, FocusEventArgs e)
        {
            // throw new NotImplementedException("Check if the original Entry is already handling the Visual State like expected");

            // VisualStateManager.GoToState(this, IsUnfocusedVisualState);
        }

        #endregion
    }
}
