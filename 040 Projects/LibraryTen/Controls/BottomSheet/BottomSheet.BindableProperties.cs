// <copyright file="BottomSheet.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="BottomSheet" />.
    /// </summary>
    public partial class BottomSheet // : Microsoft.Maui.Controls.ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the IsOpenProperty.
        /// </summary>
        public static readonly BindableProperty IsOpenProperty =
            BindableProperty.Create(
            nameof(IsOpen),
            typeof(bool),
            typeof(BottomSheet),
            defaultValue: default,
            propertyChanged: OnIsOpenPropertyChanged);

        /// <summary>
        /// Defines the ItemTemplateProperty.
        /// </summary>
        public static readonly BindableProperty ItemTemplateProperty =
            BindableProperty.Create(
            nameof(ItemTemplate),
            typeof(DataTemplate),
            typeof(BottomSheet),
            defaultValueCreator: ItemTemplateDefaultValueCreator);

        /// <summary>
        /// Defines the ItemTemplateSelectorProperty.
        /// </summary>
        public static readonly BindableProperty ItemTemplateSelectorProperty =
            BindableProperty.Create(
            nameof(ItemTemplateSelector),
            typeof(DataTemplateSelector),
            typeof(BottomSheet));

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether IsOpen.
        /// Gets or sets the IsOpen.
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return (bool)this.GetValue(IsOpenProperty);
            }

            set
            {
                this.SetValue(IsOpenProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ItemTemplate.
        /// </summary>
        public DataTemplate ItemTemplate
        {
            get
            {
                return (DataTemplate)this.GetValue(ItemTemplateProperty);
            }

            set
            {
                this.SetValue(ItemTemplateProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ItemTemplateSelector.
        /// </summary>
        public DataTemplateSelector ItemTemplateSelector
        {
            get
            {
                return (DataTemplateSelector)this.GetValue(ItemTemplateSelectorProperty);
            }

            set
            {
                this.SetValue(ItemTemplateSelectorProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ViewFor.
        /// </summary>
        /// <param name="item">The item<see cref="object?"/>.</param>
        /// <returns>The <see cref="Task{View?}"/>.</returns>
        protected Task<View?> ViewFor(object? item)
        {
            View? view = null;

            if (this.ItemTemplateSelector != null)
            {
                var content = this.ItemTemplateSelector.SelectTemplate(item, this).CreateContent();
                view = content as View;

                // view = content is View ? content as View : ((ViewCell)content).View;
                view?.BindingContext = item;
            }
            else if (this.ItemTemplate != null)
            {
                var content = this.ItemTemplate.CreateContent();
                view = content as View;
                // view = content is View ? content as View : ((ViewCell)content).View;
                view?.BindingContext = item;
            }

            return Task.FromResult(view);
        }

        /// <summary>
        /// The ItemTemplateDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="DataTemplate"/>.</returns>
        private static DataTemplate? ItemTemplateDefaultValueCreator(BindableObject bindable)
        {
            BottomSheet declaringType = (BottomSheet)bindable;

            if (declaringType != null)
            {
                DataTemplate dt = new DataTemplate(() =>
                {
                    Label l = new Label { Text = $"[{declaringType.GetType().Name}.ItemTemplate]" };
                    return l;
                });

                return dt;
            }

            return null;
        }

        /// <summary>
        /// The OnIsOpenPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIsOpenPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            BottomSheet declaringType = (BottomSheet)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsOpenPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        #endregion
    }
}
