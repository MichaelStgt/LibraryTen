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

                    picker.Items.Clear();
                    picker.itemsSource = null;

                    if (newValue == null)
                    {
                        picker.SelectedIndex = -1;
                        return;
                    }

                    Type enumType = (Type)newValue;
                    if (!enumType.GetTypeInfo().IsEnum)
                    {
                        throw new ArgumentException("EnumPicker: EnumType property must be enumeration type");
                    }

                    picker.itemsSource = Enum.GetValues(enumType).ToList<object>();

                    foreach (object value in picker.itemsSource)
                    {
                        FieldInfo? fieldInfo = enumType.GetField(value.ToString());
                        DisplayAttribute? displayAttribute = fieldInfo?.GetCustomAttribute<DisplayAttribute>();

                        picker.Items.Add(displayAttribute?.GetName() ?? value.ToString());
                    }

                    picker.SyncSelectedIndexWithSelectedItem();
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

        private bool isUpdatingSelection;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EnumPicker"/> class.
        /// </summary>
        public EnumPicker()
        {
            this.SelectedIndexChanged += (s, e) =>
            {
                if (this.isUpdatingSelection)
                {
                    return;
                }

                if (this.SelectedIndex < 0 || this.itemsSource == null)
                {
                    return;
                }

                object selected = this.itemsSource[this.SelectedIndex];

                if (object.Equals(selected, this.SelectedItem))
                {
                    return;
                }

                this.isUpdatingSelection = true;
                try
                {
                    this.SelectedItem = selected;
                }
                finally
                {
                    this.isUpdatingSelection = false;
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
            set => this.SetValue(EnumTypeProperty, value);
            get => (Type)this.GetValue(EnumTypeProperty);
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

        private static void OnSelectedItemPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker declaringType = (EnumPicker)bindable;

            if (declaringType.isUpdatingSelection)
            {
                return;
            }

            if (object.Equals(newValue, oldValue))
            {
                return;
            }

            declaringType.isUpdatingSelection = true;
            try
            {
                declaringType.SyncSelectedIndexWithSelectedItem();
            }
            finally
            {
                declaringType.isUpdatingSelection = false;
            }
        }

        private void SyncSelectedIndexWithSelectedItem()
        {
            if (this.itemsSource == null || this.SelectedItem == null)
            {
                this.SelectedIndex = -1;
                return;
            }

            int index = this.itemsSource.IndexOf(this.SelectedItem);
            this.SelectedIndex = index;
        }

        #endregion
    }
}
