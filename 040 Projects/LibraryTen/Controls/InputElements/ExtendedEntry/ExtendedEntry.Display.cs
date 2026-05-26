// <copyright file="ExtendedEntry.Display.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="ExtendedEntry" />.
    /// </summary>
    public partial class ExtendedEntry : Entry, IEntry
    {
        #region Fields

        /// <summary>
        /// Defines the BindToPropertyNameProperty.
        /// </summary>
        public static readonly BindableProperty BindToPropertyNameProperty =
            BindableProperty.Create(nameof(BindToPropertyName), typeof(string), typeof(ExtendedEntry),
                propertyChanged: OnBindToPropertyNameChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the BindToPropertyName.
        /// </summary>
        public string BindToPropertyName { get => (string)this.GetValue(BindToPropertyNameProperty); set => this.SetValue(BindToPropertyNameProperty, value); }

        #endregion

        #region Methods

        /// <summary>
        /// The OnBindingContextChanged.
        /// </summary>
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            this.ApplyDisplayAttribute(this.BindToPropertyName);
        }

        /// <summary>
        /// The OnBindToPropertyNameChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnBindToPropertyNameChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is ExtendedEntry control && newValue is string propertyName)
            {
                control.ApplyDisplayAttribute(propertyName);
            }
        }

        /// <summary>
        /// The ApplyDisplayAttribute.
        /// </summary>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        private void ApplyDisplayAttribute(string propertyName)
        {
            if (this.BindingContext == null || string.IsNullOrEmpty(propertyName))
            {
                return;
            }

            var propertyInfo = this.BindingContext.GetType().GetProperty(propertyName);

            if (propertyInfo == null)
            {
                return;
            }

            // Get Display attribute
            var displayAttribute = propertyInfo.GetCustomAttribute<DisplayAttribute>();
            if (displayAttribute != null)
            {
                var displayName = displayAttribute.GetName();
                if (!string.IsNullOrEmpty(displayName))
                {
                    this.Placeholder = displayName;
                }
            }
        }

        #endregion
    }
}