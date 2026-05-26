// <copyright file="ContextMenuButtonPopup.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Controls
{
    /// <summary>
    /// Defines the <see cref="ContextMenuButtonPopup" />.
    /// </summary>
    public class ContextMenuButtonPopup : CommunityToolkit.Maui.Views.Popup
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextMenuButtonPopup"/> class.
        /// </summary>
        public ContextMenuButtonPopup()
        {
            // this.CanBeDismissedByTappingOutsideOfPopup = true;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether SetBindingContextToAnchor.
        /// </summary>
        public bool SetBindingContextToAnchor { get; set; } = false;

        #endregion

        #region Methods

        /// <summary>
        /// The ContextMenuPopup_Closed.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="CommunityToolkit.Maui.Core.PopupClosedEventArgs"/>.</param>
        private void ContextMenuPopup_Closed(object? sender, CommunityToolkit.Maui.Core.PopupClosedEventArgs e)
        {
            //this.ContentContainer.Clear();
            //this.ContentBorder.Content = null;
            //this.Content = null;

            //return;

            //if (e.WasDismissedByTappingOutsideOfPopup)
            //{
            //    // var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            //    this.ContentContainer.Clear();
            //    this.Content = null;
            //    // if (this.Parent is View view)
            //    // {
            //    //    view.ClearLogicalChildren();
            //    // }
            //    // this.Parent = null;
            //    // await this.CloseAsync(null, token: cts.Token);
            //}
        }

        #endregion
    }
}
