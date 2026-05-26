// <copyright file="EnumPicker.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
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

        public static readonly BindableProperty EnumDisplayMemberProperty =
            BindableProperty.Create(
                nameof(EnumDisplayMember),
                typeof(DisplayMember),
                typeof(EnumPicker),
                defaultValue: DisplayMember.Name,
                propertyChanged: OnEnumDisplayMemberPropertyChanged);

        public static readonly BindableProperty UseDisplayOrderProperty =
            BindableProperty.Create(
                nameof(UseDisplayOrder),
                typeof(bool),
                typeof(EnumPicker),
                defaultValue: false,
                propertyChanged: OnUseDisplayOrderPropertyChanged);

        private static readonly IValueConverter EnumDisplayNameConverter = new EnumDisplayDisplayAttributeValueConverter();

        #endregion

        #region Properties

        public Type EnumType
        {
            get => (Type)this.GetValue(EnumTypeProperty);
            set => this.SetValue(EnumTypeProperty, value);
        }

        public DisplayMember EnumDisplayMember
        {
            get => (DisplayMember)this.GetValue(EnumDisplayMemberProperty);
            set => this.SetValue(EnumDisplayMemberProperty, value);
        }

        public bool UseDisplayOrder
        {
            get => (bool)this.GetValue(UseDisplayOrderProperty);
            set => this.SetValue(UseDisplayOrderProperty, value);
        }

        #endregion
        private bool _isLoaded;

        protected async override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this._isLoaded = true;

                try
                {
                    await this.RebuildItemsSource();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"EnumPicker: error rebuilding items in OnParentChanged. {ex}");
                }
            }
            else
            {
                this._isLoaded = false;
            }
        }

        #region Methods

        private async static void OnEnumTypePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            await picker.RebuildItemsSource();
        }

        private async static void OnEnumDisplayMemberPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            await picker.RebuildItemsSource();
        }

        private async static void OnUseDisplayOrderPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            await picker.RebuildItemsSource();
        }

        private Task<bool> RebuildItemsSource()
        {
            if (this.EnumType == null)
            {
                this.ItemsSource = null;
                this.SelectedItem = null;
                this.SelectedIndex = -1;
                return Task.FromResult(true);
            }

            Type enumType = this.EnumType;

            if (!enumType.GetTypeInfo().IsEnum)
            {
                throw new ArgumentException("EnumPicker: EnumType property must be enumeration type");
            }

            this.ItemDisplayBinding = new Binding(
                path: ".",
                converter: EnumDisplayNameConverter,
                converterParameter: this.EnumDisplayMember);

            Array values = Enum.GetValues(enumType);

            if (!this.UseDisplayOrder)
            {
                this.ItemsSource = values;
                return Task.FromResult(true);
            }

            object[] orderedValues = values
                .Cast<object>()
                .Select((value, index) => new
                {
                    Value = value,
                    Index = index,
                    Order = GetDisplayOrder(enumType, value)
                })
                .OrderBy(x => x.Order ?? int.MaxValue)
                .ThenBy(x => x.Index)
                .Select(x => x.Value)
                .ToArray();
            this.ItemsSource = orderedValues;
            //int newIndex = -1;
            //if (this.SelectedItem != null)
            //{
            //    newIndex = Array.IndexOf(orderedValues, this.SelectedItem);

            //}

            //if (newIndex != -1)
            //{
            //    this.SelectedIndex = newIndex;
            //}
            return Task.FromResult(true);
        }

        private static int? GetDisplayOrder(Type enumType, object value)
        {
            string? name = value?.ToString();
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            FieldInfo? field = enumType.GetField(name);
            DisplayAttribute? display = field?.GetCustomAttribute<DisplayAttribute>();

            return display?.GetOrder();
        }

        #endregion

        private sealed class EnumDisplayDisplayAttributeValueConverter : IValueConverter
        {
            #region Methods

            public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                if (value == null)
                {
                    return string.Empty;
                }

                Type enumType = value.GetType();
                string? enumMemberName = value.ToString();

                if (string.IsNullOrWhiteSpace(enumMemberName))
                {
                    return string.Empty;
                }

                FieldInfo? field = enumType.GetField(enumMemberName);
                DisplayAttribute? display = field?.GetCustomAttribute<DisplayAttribute>();

                if (display == null)
                {
                    return enumMemberName;
                }

                DisplayMember member = parameter is DisplayMember m ? m : DisplayMember.Name;

                try
                {
                    return member switch
                    {
                        DisplayMember.Description => display.GetDescription() ?? enumMemberName,
                        DisplayMember.ShortName => display.GetShortName() ?? enumMemberName,
                        DisplayMember.Prompt => display.GetPrompt() ?? enumMemberName,
                        _ => display.GetName() ?? enumMemberName,
                    };
                }
                catch (InvalidOperationException ex)
                {
                    // DisplayAttribute throws InvalidOperationException when a resource key can't be resolved.
                    string resourceTypeName = display.ResourceType?.FullName ?? "<null>";
                    string message =
                        $"EnumPicker: failed to resolve DisplayAttribute.{member} for '{enumType.FullName}.{enumMemberName}'. " +
                        $"ResourceType={resourceTypeName}. " +
                        $"Error: {ex.Message}";

                    System.Diagnostics.Debug.WriteLine(message);

                    // Fallback to a readable message in the UI (prevents app crash).
                    return message;
                }
                catch (Exception ex)
                {
                    string message =
                        $"EnumPicker: unexpected error reading DisplayAttribute.{member} for '{enumType.FullName}.{enumMemberName}'. " +
                        $"Error: {ex.GetType().Name}: {ex.Message}";

                    System.Diagnostics.Debug.WriteLine(message);
                    return message;
                }
            }

            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }

            #endregion
        }
    }
}