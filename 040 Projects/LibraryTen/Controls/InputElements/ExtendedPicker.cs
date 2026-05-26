// <copyright file="ExtendedPicker.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// The ExtendedPicker entry.
    /// </summary>
    public partial class ExtendedPicker : Picker
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedPicker"/> class.
        /// </summary>
        public ExtendedPicker()
        {
            this.SelectedIndexChanged += this.ExtendedPicker_SelectedIndexChanged;
        }

        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == ItemsSourceProperty.PropertyName)
            {
                // SCENARIO A: The items just arrived from the database.
                if (this.ItemsSource != null && this.SafeSelectedItem != null)
                {
                    this.Dispatcher.Dispatch(this.SyncSelection);
                }
            }
            else if (propertyName == SelectedItemProperty.PropertyName)
            {
                if (this.SelectedItem != null)
                {
                    // SCENARIO B: The user physically picked a valid item.
                    if (this.SafeSelectedItem != this.SelectedItem)
                    {
                        this.SafeSelectedItem = this.SelectedItem;
                    }
                }
                else if (this.SelectedItem == null && this.SafeSelectedItem != null)
                {
                    // SCENARIO C: MAUI forcefully nulled the native picker.
                    if (this.ItemsSource != null)
                    {
                        this.Dispatcher.Dispatch(this.SyncSelection);
                    }
                }
            }
        }

        private void SyncSelection()
        {
            if (this.SafeSelectedItem != null && this.ItemsSource != null)
            {
                var items = this.ItemsSource.Cast<object>().ToList();

                if (items.Contains(this.SafeSelectedItem) && this.SelectedItem != this.SafeSelectedItem)
                {
                    this.SelectedItem = this.SafeSelectedItem;
                }
            }
        }

        // object? x = null;

        //protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        //{
        //    base.OnPropertyChanged(propertyName);

        //    if (propertyName == nameof(this.ItemsSource))
        //    {
        //        Debug.WriteLine($"{propertyName} property changed");

        //        if (this.ItemsSource is INotifyCollectionChanged incc)
        //        {
        //            if (this.x != null)
        //            {
        //                this.OnPropertyChanged(nameof(this.SelectedItem));
        //            }

        //            //incc.CollectionChanged += this.Incc_CollectionChanged;
        //            //incc.CollectionChanged += (s, e) =>
        //            //{
        //            //    Debug.WriteLine($"ItemsSource collection changed: {e.Action}");
        //            //    if (this.x != null)
        //            //    {
        //            //        this.SelectedItem = this.x;
        //            //    }
        //            //};
        //        }
        //    }


        //    if (propertyName == nameof(this.SelectedItem))
        //    {
        //        if (this.SelectedItem != null)
        //        {
        //            {
        //                this.x = this.SelectedItem;
        //            }
        //            Debug.WriteLine($"{propertyName} property changed");
        //        }

        //    }
        //}

        //private void Incc_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        //{
        //    switch (e.Action)
        //    {
        //        case NotifyCollectionChangedAction.Reset:
        //            // this.contextMenuButtonPopup.VerticalStackLayout.Children.Clear();
        //            // this.contextMenuButtonPopup.contentContainer.Children.Clear();
        //            Debug.WriteLine($"ItemsSource collection changed: {e.Action}");
        //            if (this.x != null)
        //            {
        //                this.SelectedItem = this.x;
        //            }
        //            break;

        //        case NotifyCollectionChangedAction.Add:
        //            break;

        //        case NotifyCollectionChangedAction.Remove:
        //            break;
        //    }
        //}
        #endregion
    }
}
