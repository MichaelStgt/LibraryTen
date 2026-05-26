// <copyright file="EnumPicker1.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen._archive.Controls.EnumPicker
{
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="EnumPicker1" />.
    /// </summary>
    [Obsolete("EnumPicker1 is obsolete. Please use EnumPicker instead.")]
    public partial class EnumPicker1 : Picker
    {
        #region Fields

        /// <summary>
        /// Defines the EnumTypeProperty.
        /// </summary>
        public static readonly BindableProperty EnumTypeProperty =
            BindableProperty.Create(
                nameof(EnumType),
                typeof(Type),
                typeof(EnumPicker1),
                defaultValue: default(Type),
                propertyChanged: OnEnumTypePropertyChanged);

        /// <summary>
        /// Defines the SelectedEnumProperty.
        /// </summary>
        public static readonly BindableProperty SelectedEnumProperty =
            BindableProperty.Create(
                nameof(SelectedEnum),
                typeof(Enum),
                typeof(EnumPicker1),
                defaultValue: default(Enum),
                defaultBindingMode: BindingMode.TwoWay,
                propertyChanged: OnSelectedEnumPropertyChanged);

        /// <summary>
        /// Defines the EnumDisplayNameConverter.
        /// </summary>
        private static readonly IValueConverter EnumDisplayNameConverter = new EnumDisplayNameValueConverter();

        /// <summary>
        /// Defines the isUpdatingSelection.
        /// </summary>
        private bool isUpdatingSelection;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the EnumType.
        /// </summary>
        public Type EnumType
        {
            get => (Type)this.GetValue(EnumTypeProperty); set => this.SetValue(EnumTypeProperty, value);
        }

        /// <summary>
        /// Gets or sets the selected enum value.
        /// </summary>
        public Enum? SelectedEnum
        {
            get => (Enum?)this.GetValue(SelectedEnumProperty); set => this.SetValue(SelectedEnumProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnPropertyChanged.
        /// </summary>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        protected override void OnPropertyChanged(string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == nameof(Picker.SelectedItem))
            {
                this.SyncSelectedEnumFromPickerSelectedItem();
            }
        }

        /// <summary>
        /// The OnEnumTypePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnEnumTypePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker1 picker = (EnumPicker1)bindable;

            if (newValue is not Type enumType)
            {
                picker.ItemsSource = null;
                picker.SelectedItem = null;
                return;
            }

            if (!enumType.GetTypeInfo().IsEnum)
            {
                throw new ArgumentException("EnumPicker1: EnumType property must be enumeration type");
            }

            picker.ItemDisplayBinding = new Binding(path: ".", converter: EnumDisplayNameConverter);
            picker.ItemsSource = Enum.GetValues(enumType);

            picker.SyncPickerSelectedItemFromSelectedEnum();
        }

        /// <summary>
        /// The OnSelectedEnumPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnSelectedEnumPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker1 picker = (EnumPicker1)bindable;

            if (picker.isUpdatingSelection)
            {
                return;
            }

            if (object.Equals(oldValue, newValue))
            {
                return;
            }

            picker.isUpdatingSelection = true;
            try
            {
                picker.SyncPickerSelectedItemFromSelectedEnum();
            }
            finally
            {
                picker.isUpdatingSelection = false;
            }
        }

        /// <summary>
        /// The SyncPickerSelectedItemFromSelectedEnum.
        /// </summary>
        private void SyncPickerSelectedItemFromSelectedEnum()
        {
            if (this.ItemsSource == null)
            {
                return;
            }

            if (this.SelectedEnum == null)
            {
                this.SelectedItem = null;
                return;
            }

            if (this.EnumType != null && this.SelectedEnum.GetType() != this.EnumType)
            {
                this.SelectedItem = null;
                return;
            }

            this.SelectedItem = this.SelectedEnum;
        }

        /// <summary>
        /// The SyncSelectedEnumFromPickerSelectedItem.
        /// </summary>
        private void SyncSelectedEnumFromPickerSelectedItem()
        {
            if (this.isUpdatingSelection)
            {
                return;
            }

            if (this.SelectedItem is not Enum selected)
            {
                if (this.SelectedEnum != null)
                {
                    this.isUpdatingSelection = true;
                    try
                    {
                        this.SelectedEnum = null;
                    }
                    finally
                    {
                        this.isUpdatingSelection = false;
                    }
                }

                return;
            }

            if (object.Equals(this.SelectedEnum, selected))
            {
                return;
            }

            this.isUpdatingSelection = true;
            try
            {
                this.SelectedEnum = selected;
            }
            finally
            {
                this.isUpdatingSelection = false;
            }
        }

        #endregion
    }
}
