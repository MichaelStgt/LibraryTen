// <copyright file="EnumPicker.cs" company="Behr, Michael">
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

    public class EnumPicker : Picker
    {
        #region Fields

        public static readonly BindableProperty EnumTypeProperty =
            BindableProperty.Create(
                nameof(EnumType),
                typeof(Type),
                typeof(EnumPicker),
                defaultValue: default(Type),
                propertyChanged: OnEnumTypePropertyChanged);

        private static readonly IValueConverter EnumDisplayNameConverter = new EnumDisplayNameValueConverter();

        #endregion

        #region Properties

        public Type EnumType
        {
            get => (Type)this.GetValue(EnumTypeProperty);
            set => this.SetValue(EnumTypeProperty, value);
        }

        #endregion

        #region Methods

        private static void OnEnumTypePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (newValue is not Type enumType)
            {
                picker.ItemsSource = null;
                picker.SelectedItem = null;
                picker.SelectedIndex = -1;
                return;
            }

            if (!enumType.GetTypeInfo().IsEnum)
            {
                throw new ArgumentException("EnumPicker: EnumType property must be enumeration type");
            }

            picker.ItemDisplayBinding = new Binding(
                path: ".",
                converter: EnumDisplayNameConverter);

            picker.ItemsSource = Enum.GetValues(enumType);

            // picker.Dispatcher.Dispatch(picker.ClearAutoSelectionIfUnbound);
        }

        //private void ClearAutoSelectionIfUnbound()
        //{
        //    // If SelectedItem is bound, the VM owns the value. Don't interfere.
        //    if (this.GetBinding(SelectedItemProperty) != null)
        //    {
        //        return;
        //    }

        //    // If user code set SelectedItem locally, also don't interfere.
        //    // (This catches XAML/local values as opposed to handler auto-selection.)
        //    if (this.IsSet(SelectedItemProperty))
        //    {
        //        return;
        //    }

        //    // Handler/platform auto-selected first item -> remove selection.
        //    this.SelectedIndex = -1;
        //    this.SelectedItem = null;
        //}

        #endregion

        private sealed class EnumDisplayNameValueConverter : IValueConverter
        {
            #region Methods

            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                if (value == null)
                {
                    return string.Empty;
                }

                Type enumType = value.GetType();
                string? name = value.ToString();

                if (string.IsNullOrWhiteSpace(name))
                {
                    return string.Empty;
                }

                FieldInfo? field = enumType.GetField(name);
                DisplayAttribute? display = field?.GetCustomAttribute<DisplayAttribute>();

                return display?.GetName() ?? name;
            }

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }

            #endregion
        }
    }
}
