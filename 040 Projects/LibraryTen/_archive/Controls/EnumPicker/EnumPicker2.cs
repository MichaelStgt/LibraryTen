// <copyright file="EnumPicker.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen._archive.Controls.EnumPicker
{
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="EnumPicker" />.
    /// </summary>
    public class EnumPicker : Picker
    {
        #region Fields

        /// <summary>
        /// Defines the EnumTypeProperty.
        /// </summary>
        public static readonly BindableProperty EnumTypeProperty =
            BindableProperty.Create(nameof(EnumType), typeof(Type), typeof(EnumPicker),
                propertyChanged: (bindable, oldValue, newValue) =>
                {
                    EnumPicker picker = (EnumPicker)bindable;

                    if (oldValue != null)
                    {
                        picker.ItemsSource = null;
                    }
                    if (newValue != null)
                    {
                        if (!((Type)newValue).GetTypeInfo().IsEnum)
                        {
                            throw new ArgumentException("EnumPicker: EnumType property must be enumeration type");
                        }

                        picker.itemsSource = Enum.GetValues((Type)newValue).ToList<object>();

                        foreach (object value in picker.itemsSource)
                        {
                            FieldInfo? fieldInfo = ((Type)newValue).GetField(value.ToString());
                            DisplayAttribute? displayAttribute = fieldInfo?.GetCustomAttribute<System.ComponentModel.DataAnnotations.DisplayAttribute>();
                            if (displayAttribute != null)
                            {
                                picker.Items.Add(displayAttribute.GetName() ?? value.ToString());
                            }
                            else
                            {
                                picker.Items.Add(value.ToString());
                            }
                        }
                        if (picker.SelectedItem != null)
                        {
                            var x = picker.itemsSource.IndexOf(picker.SelectedItem);
                            // int index = Array.IndexOf(picker.itemsSource, picker.SelectedItem);
                            picker.SelectedIndex = x;
                        }

                        // picker.ItemsSource = Enum.GetValues((Type)newValue);
                    }
                });

        /// <summary>
        /// Defines the SelectedItemProperty.
        /// </summary>
        public new static readonly BindableProperty SelectedItemProperty =
            BindableProperty.Create(
            nameof(SelectedItem),
            typeof(object),
            typeof(EnumPicker),
            defaultValue: default,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnSelectedItemPropertyChanged);

        /// <summary>
        /// Defines the itemsSource.
        /// </summary>
        private System.Collections.Generic.List<object> itemsSource;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumPicker"/> class.
        /// </summary>
        public EnumPicker()
        {
            this.SelectedIndexChanged += (s, e) =>
            {
                if (this.SelectedIndex >= 0 && this.itemsSource != null)
                {
                    // var selected = ((Array)this.itemsSource).GetValue(this.SelectedIndex);
                    object selected = this.itemsSource[this.SelectedIndex];
                    if (selected != null && selected.ToString() != this.SelectedItem.ToString())
                    {
                        this.SelectedItem = selected;

                        return;
                    }
                    // this.SelectedItem = ((Array)this.ItemsSource).GetValue(this.SelectedIndex);
                }
                else
                {
                    // this.SelectedItem = null;
                }
            };
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the EnumType.
        /// </summary>
        public Type EnumType
        {
            set => this.SetValue(EnumTypeProperty, value); get => (Type)this.GetValue(EnumTypeProperty);
        }

        /// <summary>
        /// Gets or sets the SelectedItem.
        /// </summary>
        public new object SelectedItem
        {
            get
            {
                return (object)this.GetValue(SelectedItemProperty);
            }

            set
            {
                this.SetValue(SelectedItemProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnSelectedItemPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnSelectedItemPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker declaringType = (EnumPicker)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSelectedItemPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSelectedItemPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private void OnSelectedItemPropertyChanged(object oldValue, object newValue)
        {
            if (newValue != null && this.itemsSource != null)
            {
                var x = this.itemsSource.IndexOf(newValue);
                if (this.SelectedIndex != x)
                {
                    // to avoid selecting again the same index
                    // to avoid stack overflow
                    this.SelectedIndex = x;
                }
                // int index = Array.IndexOf(this.itemsSource, newValue);

            }
            else
            {
                this.SelectedIndex = -1;
            }
        }

        #endregion
    }
}
