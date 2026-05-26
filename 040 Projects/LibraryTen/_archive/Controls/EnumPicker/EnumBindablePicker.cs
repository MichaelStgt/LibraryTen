// <copyright file="EnumBindablePicker.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen._archive.Controls.EnumPicker
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Reflection;
    using LibraryTen.Controls;

    /// <summary>
    /// Defines the <see cref="EnumBindablePicker{T}" />.
    /// the original source for this can be found in:
    /// https://github.com/creasewp/BlogSamples
    /// think about to add functionality to use itemDisplayBinding to get rid of
    /// the new SelectedItemProperty
    /// If the Picker can be bound to any list of displayList, why just don't use the itemDisplayBinding???.
    /// </summary>
    /// <typeparam name="T">.</typeparam>
    [Obsolete("Use the EnumPicker instead. It's easier to use, stable and easy maintainable")]
    public class EnumBindablePicker<T> : ExtendedPicker
        where T : struct
    {
        #region Fields

        /// <summary>
        /// Defines the ResourceManagerProperty.
        /// </summary>
        public static readonly BindableProperty ResourceManagerProperty =
            BindableProperty.Create(
            nameof(ResourceManager),
            typeof(System.Resources.ResourceManager),
            typeof(EnumBindablePicker<T>),
            defaultValue: default,
            propertyChanged: OnResourceManagerPropertyChanged);

        /// <summary>
        /// Defines the SelectedItemProperty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:Fields should be private", Justification = "<Pending>")]
        public static new BindableProperty SelectedItemProperty =
            BindableProperty.Create(nameof(SelectedItem), typeof(T), typeof(EnumBindablePicker<T>), default(T), propertyChanged: OnSelectedItemChanged, defaultBindingMode: BindingMode.TwoWay);

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumBindablePicker{T}"/> class.
        /// </summary>
        public EnumBindablePicker()
        {
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the ResourceManager.
        /// </summary>
        public System.Resources.ResourceManager ResourceManager
        {
            get
            {
                return (System.Resources.ResourceManager)this.GetValue(ResourceManagerProperty);
            }

            set
            {
                this.SetValue(ResourceManagerProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the SelectedItem.
        /// </summary>
        public new T SelectedItem
        {
            get
            {
                return (T)this.GetValue(SelectedItemProperty);
            }

            set
            {
                this.SetValue(SelectedItemProperty, value);
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The OnParentSet.
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            foreach (var value in Enum.GetValues(typeof(T)))
            {
                this.Items.Add(GetEnumDescription(this, value));
            }

            this.SelectedIndexChanged += this.OnSelectedIndexChanged;
            this.BindingContextChanged += this.EnumBindablePicker_BindingContextChanged;
        }

        /// <summary>
        /// The GetEnumDescription.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        private static string GetEnumDescription(BindableObject bindable, object value)
        {
            var picker = bindable as EnumBindablePicker<T>;

            string result = value?.ToString();

            if (picker.ResourceManager != null)
            {
                // Try to get the Values from the ResourceManager
                try
                {
                    var match = picker.ResourceManager.GetString(value.ToString());

                    if (!string.IsNullOrWhiteSpace(match))
                    {
                        result = match;
                    }
                }
                catch (Exception)
                {
                    result = "Resource Value not found";
                }
            }
            else
            {
                var runtimeField = typeof(T).GetRuntimeField(value.ToString());
                {
                    // Make sure, the value exists inside the Enum
                    if (runtimeField != null)
                    {
                        DisplayAttribute attribute = runtimeField.GetCustomAttributes<DisplayAttribute>(false).SingleOrDefault();
                        if (attribute != null)
                        {
                            try
                            {
                                // will fail, if the resource can not be found
                                // result = attribute.GetDescription();
                                // this retrieves the Value of the current UI Language. If there is no resource found,
                                // its giving back the Description Property
                                // result = attribute.GetName();
                                result = attribute.Description;
                            }
                            catch (InvalidOperationException)
                            {
                                result = "Resource not found for enum: " + attribute.Description;
                            }

                            // result = attribute.Description;
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// The OnResourceManagerPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnResourceManagerPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumBindablePicker<T> declaringType = (EnumBindablePicker<T>)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnResourceManagerPropertyChanged((System.Resources.ResourceManager)oldValue, (System.Resources.ResourceManager)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSelectedItemChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldvalue">The oldvalue<see cref="object"/>.</param>
        /// <param name="newvalue">The newvalue<see cref="object"/>.</param>
        private static void OnSelectedItemChanged(BindableObject bindable, object oldvalue, object newvalue)
        {
            var picker = bindable as EnumBindablePicker<T>;
            if (newvalue != null)
            {
                picker.SelectedIndex = picker.Items.IndexOf(GetEnumDescription(bindable, newvalue));
            }
        }

        /// <summary>
        /// The EnumBindablePicker_BindingContextChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void EnumBindablePicker_BindingContextChanged(object? sender, EventArgs e)
        {
            OnSelectedItemChanged(this, this.SelectedItem, this.SelectedItem);
        }

        /// <summary>
        /// The GetEnumByDescription.
        /// </summary>
        /// <param name="description">The description<see cref="string"/>.</param>
        /// <returns>The Description attribute of the enum.</returns>
        private T GetEnumByDescription(string description)
        {
            return Enum.GetValues(typeof(T)).Cast<T>().FirstOrDefault(x => string.Equals(GetEnumDescription(this, x), description));
        }

        /// <summary>
        /// The OnResourceManagerPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="System.Resources.ResourceManager" />.</param>
        /// <param name="newValue">The newValue<see cref="System.Resources.ResourceManager" />.</param>
        private void OnResourceManagerPropertyChanged(System.Resources.ResourceManager oldValue, System.Resources.ResourceManager newValue)
        {
        }

        /// <summary>
        /// The OnSelectedIndexChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="eventArgs">The eventArgs<see cref="EventArgs"/>.</param>
        private void OnSelectedIndexChanged(object? sender, EventArgs eventArgs)
        {
            if (this.SelectedIndex < 0 || this.SelectedIndex > this.Items.Count - 1)
            {
                this.SelectedItem = default;
            }
            else
            {
                // try parsing, if using description this will fail
                if (!Enum.TryParse<T>(this.Items[this.SelectedIndex], out T match))
                {
                    // find enumeration by Description
                    match = this.GetEnumByDescription(this.Items[this.SelectedIndex]);
                }

                this.SelectedItem = (T)Enum.Parse(typeof(T), match.ToString());
            }
        }

        #endregion Methods
    }
}