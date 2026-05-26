// <copyright file="TemplatedContentView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="TemplatedContentView" />.
    /// Todo: think about to devide this into two Controls, one Triggered on PropertyChanged,
    /// Todo: and another one triggered by a value
    /// </summary>
    [ContentProperty(nameof(DataTemplate))]
    public partial class TemplatedContentView : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the observableObject.
        /// </summary>
        private INotifyPropertyChanged? observableObject = null;

        #endregion

        #region Methods

        /// <summary>
        /// The OnBindingContextChanged.
        /// </summary>
        protected async override void OnBindingContextChanged()
        {
            // Make sure this runs only, if there is not Content already set
            if (this.Content == null && this.TriggerValue == default)
            {
                // If the TriggerPropertyName is Set and is a valid Property of the BindingContext,
                // track any change on that Property
                if (this.TriggerPropertyName != null && this.BindingContext.GetType().GetProperty(this.TriggerPropertyName) != null)
                {
                    await this.CreateContent().ConfigureAwait(false);

                    if (this.BindingContext is INotifyPropertyChanged inpc)
                    {
                        this.observableObject = inpc;
                        this.observableObject.PropertyChanged += this.ObservableObject_PropertyChanged;
                    }
                }
            }

            base.OnBindingContextChanged();
        }

        /// <summary>
        /// The CreateContent.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task CreateContent()
        {
            View? v = await this.ViewFor(this.BindingContext);
            this.Content = v;
        }

        /// <summary>
        /// The ObservableObject_PropertyChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="PropertyChangedEventArgs"/>.</param>
        private async void ObservableObject_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(this.TriggerPropertyName) && e.PropertyName != null && e.PropertyName.Equals(this.TriggerPropertyName))
            {
                await this.CreateContent().ConfigureAwait(false);
            }
        }

        #endregion
    }
}