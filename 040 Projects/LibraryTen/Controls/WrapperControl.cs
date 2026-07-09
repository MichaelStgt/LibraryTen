// <copyright file="WrapperControl.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="WrapperControl" />. Todo: Think about if we need this controls. Its lightweight, handy,
    /// but is redundant to LabeledContentView
    /// </summary>
    public class WrapperControl : ContentView
    {
        #region Fields

        // The property name on the viewmodel to read Display / DisplayName from

        /// <summary>
        /// Defines the BoundPropertyNameProperty.
        /// </summary>
        public static readonly BindableProperty BoundPropertyNameProperty =
            BindableProperty.Create(nameof(BoundPropertyName), typeof(string), typeof(WrapperControl),
                null,
                propertyChanged: (b, o, n) => ((WrapperControl)b).ApplyDisplayName());

        // The actual content (input) you assign from XAML

        /// <summary>
        /// Defines the ContentViewProperty.
        /// </summary>
        public static readonly BindableProperty ContentViewProperty =
            BindableProperty.Create(nameof(ContentView), typeof(View), typeof(WrapperControl),
                null,
                propertyChanged: OnContentViewChanged);

        // Explicit title override

        /// <summary>
        /// Defines the TitleProperty.
        /// </summary>
        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(nameof(Title), typeof(string), typeof(WrapperControl),
                null,
                propertyChanged: (b, o, n) => ((WrapperControl)b).ApplyDisplayName());

        /// <summary>
        /// Defines the _grid.
        /// </summary>
        private readonly Grid _grid;

        /// <summary>
        /// Defines the _titleLabel.
        /// </summary>
        private readonly Label _titleLabel;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperControl"/> class.
        /// </summary>
        public WrapperControl()
        {
            this._titleLabel = new Label { FontAttributes = FontAttributes.Bold };

            this._grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = GridLength.Auto }, // title
                    new RowDefinition { Height = GridLength.Auto }  // content
                }
            };

            this._grid.Add(this._titleLabel, 0, 0);

            // Set the actual control content to our grid
            base.Content = this._grid;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the BoundPropertyName.
        /// </summary>
        public string? BoundPropertyName
        {
            get => (string?)this.GetValue(BoundPropertyNameProperty); set => this.SetValue(BoundPropertyNameProperty, value);
        }

        /// <summary>
        /// Gets or sets the ContentView.
        /// </summary>
        public View? ContentView
        {
            get => (View?)this.GetValue(ContentViewProperty); set => this.SetValue(ContentViewProperty, value);
        }

        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string? Title
        {
            get => (string?)this.GetValue(TitleProperty); set => this.SetValue(TitleProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnBindingContextChanged.
        /// </summary>
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            // Ensure the child receives the same BindingContext
            if (this.ContentView != null)
            {
                this.ContentView.BindingContext = this.BindingContext;
            }

            this.ApplyDisplayName();
        }

        /// <summary>
        /// The OnContentViewChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnContentViewChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var ctrl = (WrapperControl)bindable;
            ctrl.UpdateGridContent(oldValue as View, newValue as View);
            // Ensure child inherits binding context
            if (newValue is View v)
            {
                v.BindingContext = ctrl.BindingContext;
            }

            ctrl.ApplyDisplayName();
        }

        /// <summary>
        /// The ApplyDisplayName.
        /// </summary>
        private void ApplyDisplayName()
        {
            // Todo: Either reimplement the same logic as in LabeledContentView or remove this conrol entirely. For now, we will implement a simple version that checks for Display / DisplayName attributes on the bound property.
            // 1) Explicit Title wins
            string? displayText = this.Title;

            // 2) If no explicit Title, use BoundPropertyName -> Display / DisplayName
            if (string.IsNullOrWhiteSpace(displayText) && !string.IsNullOrWhiteSpace(this.BoundPropertyName) && this.BindingContext != null)
            {
                var bcType = this.BindingContext.GetType();
                var prop = bcType.GetProperty(this.BoundPropertyName, BindingFlags.Public | BindingFlags.Instance);

                if (prop != null)
                {
                    // DisplayAttribute first
                    var disp = prop.GetCustomAttribute<DisplayAttribute>();
                    if (disp != null)
                    {
                        displayText = disp.GetName();
                    }

                    // fallback to DisplayNameAttribute
                    if (string.IsNullOrWhiteSpace(displayText))
                    {
                        var dn = prop.GetCustomAttribute<DisplayNameAttribute>();
                        if (dn != null)
                        {
                            displayText = dn.DisplayName;
                        }
                    }
                }

                // fallback to the raw property name if nothing found
                if (string.IsNullOrWhiteSpace(displayText))
                {
                    displayText = this.BoundPropertyName;
                }
            }

            if (!string.IsNullOrWhiteSpace(displayText))
            {
                this._titleLabel.Text = displayText;

                // Only set content properties for input-like controls
                if (this.ContentView != null)
                {
                    this.ApplyDisplayTextToInput(this.ContentView, displayText);
                }
            }
        }

        /// <summary>
        /// The ApplyDisplayTextToInput.
        /// </summary>
        /// <param name="input">The input<see cref="View"/>.</param>
        /// <param name="text">The text<see cref="string"/>.</param>
        private void ApplyDisplayTextToInput(View input, string text)
        {
            if (input == null)
            {
                return;
            }

            // Common case: Entry or any descendant of Entry
            if (input is Entry entry)
            {
                entry.Placeholder = text;
                return;
            }

            // Try reflection: if the control exposes a string "Placeholder" property set it
            var placeholderProp = input.GetType().GetProperty("Placeholder", BindingFlags.Public | BindingFlags.Instance);
            if (placeholderProp != null && placeholderProp.CanWrite && placeholderProp.PropertyType == typeof(string))
            {
                placeholderProp.SetValue(input, text);
                return;
            }

            // Try common alternative property names: Title, Header
            var altProp = input.GetType().GetProperty("Title", BindingFlags.Public | BindingFlags.Instance)
                       ?? input.GetType().GetProperty("Header", BindingFlags.Public | BindingFlags.Instance);

            if (altProp != null && altProp.CanWrite && altProp.PropertyType == typeof(string))
            {
                altProp.SetValue(input, text);
                return;
            }
        }

        /// <summary>
        /// The UpdateGridContent.
        /// </summary>
        /// <param name="oldView">The oldView<see cref="View"/>.</param>
        /// <param name="newView">The newView<see cref="View"/>.</param>
        private void UpdateGridContent(View? oldView, View? newView)
        {
            if (oldView != null)
            {
                this._grid.Children.Remove(oldView);
            }

            if (newView != null)
            {
                // Add new view to row 1 (below the title)
                this._grid.Add(newView, 0, 1);
            }
        }

        #endregion
    }
}
