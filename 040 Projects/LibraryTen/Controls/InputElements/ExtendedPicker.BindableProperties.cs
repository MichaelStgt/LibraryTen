// <copyright file="ExtendedPicker.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;
    // using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="ExtendedPicker" />.
    /// this is a copy of the sample in
    /// maui-net7.0\src\Controls\samples\Controls.Sample\Controls\BorderlessEntry\.
    /// </summary>
    public partial class ExtendedPicker : Picker
    {

        #region SafeSelectedItemProperty

        /// <summary>
        /// Defines the SafeSelectedItemProperty.
        /// </summary>
        public static readonly BindableProperty SafeSelectedItemProperty =
            BindableProperty.Create(
            nameof(SafeSelectedItem),
            typeof(object),
            typeof(ExtendedPicker),
            defaultValue: default,
            propertyChanged: OnSafeSelectedItemPropertyChanged);

        /// <summary>
        /// Gets or sets the SafeSelectedItem.
        /// </summary>
        public object SafeSelectedItem
        {
            get
            {
                return (object)this.GetValue(SafeSelectedItemProperty);
            }

            set
            {
                this.SetValue(SafeSelectedItemProperty, value);
            }
        }

        /// <summary>
        /// The OnSafeSelectedItemPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSafeSelectedItemPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedPicker declaringType = (ExtendedPicker)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSafeSelectedItemPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSafeSelectedItemPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnSafeSelectedItemPropertyChanged(object oldValue, object newValue)
        {
            if (this.ItemsSource != null && this.SelectedItem != newValue)
            {
                this.SyncSelection();
            }

        }

        #endregion SafeSelectedItem


        #region Fields

        /// <summary>
        /// Defines the ItemSelectedCommandProperty.
        /// </summary>
        public static readonly BindableProperty ItemSelectedCommandProperty =
            BindableProperty.Create(
            nameof(ItemSelectedCommand),
            typeof(ICommand),
            typeof(ExtendedPicker),
            defaultValue: default,
            propertyChanged: OnItemSelectedCommandPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ItemSelectedCommand.
        /// </summary>
        public ICommand ItemSelectedCommand
        {
            get
            {
                return (ICommand)this.GetValue(ItemSelectedCommandProperty);
            }

            set
            {
                this.SetValue(ItemSelectedCommandProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnSelectionChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnItemSelectedCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedPicker declaringType = (ExtendedPicker)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemSelectedCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The ExtendedPicker_SelectedIndexChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ExtendedPicker_SelectedIndexChanged(object? sender, EventArgs? e)
        {
            if (this.ItemsSource != null)
            {
                object? item = this.ItemsSource[this.SelectedIndex];

                if (this.ItemSelectedCommand?.CanExecute(item) == true)
                {
                    this.ItemSelectedCommand?.Execute(item);
                }
            }
        }

        /// <summary>
        /// The OnSelectionChangedCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommandMapper" />.</param>
        /// <param name="newValue">The newValue<see cref="ICommandMapper" />.</param>
        private void OnItemSelectedCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {

        }

        #endregion
    }
}
