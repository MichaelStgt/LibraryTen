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
    using LibraryTen.Converter;

    /// <summary>
    /// Defines the <see cref="EnumPicker" />.
    /// There's another nice example here:
    /// https://stackoverflow.com/questions/18594308/using-localized-strings-in-a-listpicker-populated-from-enum
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "<Pending>")]
    public class EnumPicker : Picker
    {
        #region Fields

        /// <summary>
        /// Defines the EnumDisplayMemberProperty.
        /// </summary>
        public static readonly BindableProperty EnumDisplayMemberProperty =
            BindableProperty.Create(
                nameof(EnumDisplayMember),
                typeof(DisplayMember),
                typeof(EnumPicker),
                defaultValue: DisplayMember.Name,
                propertyChanged: OnEnumDisplayMemberPropertyChanged);

        ///// <summary>
        ///// Defines the FallBackValueProperty.
        ///// </summary>
        //public static readonly BindableProperty FallBackValueProperty =
        //    BindableProperty.Create(
        //    nameof(FallBackValue),
        //    typeof(string),
        //    typeof(EnumPicker),
        //    defaultValue: default);

        ///// <summary>
        ///// Gets or sets the FallBackValue.
        ///// </summary>
        //public string FallBackValue
        //{
        //    get; set;
        //    //get
        //    //{
        //    //    return (string)this.GetValue(FallBackValueProperty);
        //    //}

        //    //set
        //    //{
        //    //    this.SetValue(FallBackValueProperty, value);
        //    //}
        //}

        /// <summary>
        /// Defines the EnumTypeProperty.
        /// </summary>
        public static readonly BindableProperty EnumTypeProperty =
            BindableProperty.Create(
                nameof(EnumType),
                typeof(Type),
                typeof(EnumPicker),
                defaultValue: default(Type),
                propertyChanged: OnEnumTypePropertyChanged);

        /// <summary>
        /// Defines the UseDisplayOrderProperty.
        /// </summary>
        public static readonly BindableProperty UseDisplayOrderProperty =
            BindableProperty.Create(
                nameof(UseDisplayOrder),
                typeof(bool),
                typeof(EnumPicker),
                defaultValue: false,
                propertyChanged: OnUseDisplayOrderPropertyChanged);

        // private static readonly IValueConverter EnumDisplayNameConverter = new EnumDisplayAttributeValueConverter();
        // private static readonly IValueConverter EnumDisplayNameConverter = new LibraryTen.Converter.EnumDisplayAttributeValueConverter();

        /// <summary>
        /// Defines the EnumDisplayNameConverter.
        /// </summary>
        private static readonly BaseConverterOneWay<object?, object?, DisplayMember> EnumDisplayNameConverter = new LibraryTen.Converter.EnumDisplayAttributeValueConverter();

        /// <summary>
        /// Defines the _isLoaded.
        /// </summary>
        private bool _isLoaded;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the EnumDisplayMember.
        /// </summary>
        public DisplayMember EnumDisplayMember
        {
            get => (DisplayMember)this.GetValue(EnumDisplayMemberProperty); set => this.SetValue(EnumDisplayMemberProperty, value);
        }

        /// <summary>
        /// Gets or sets the EnumType.
        /// </summary>
        public Type EnumType
        {
            get => (Type)this.GetValue(EnumTypeProperty); set => this.SetValue(EnumTypeProperty, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether UseDisplayOrder.
        /// </summary>
        public bool UseDisplayOrder
        {
            get => (bool)this.GetValue(UseDisplayOrderProperty); set => this.SetValue(UseDisplayOrderProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this._isLoaded = true;

                try
                {
                    this.RebuildItemsSource();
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

        /// <summary>
        /// The GetDisplayOrder.
        /// </summary>
        /// <param name="enumType">The enumType<see cref="Type"/>.</param>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <returns>The <see cref="int?"/>.</returns>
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

        /// <summary>
        /// The OnEnumDisplayMemberPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private async static void OnEnumDisplayMemberPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            try
            {
                await picker.RebuildItemsSource();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnumPicker: error rebuilding items on EnumDisplayMember change. {ex}");
            }
        }

        /// <summary>
        /// The OnEnumTypePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private async static void OnEnumTypePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            try
            {
                await picker.RebuildItemsSource();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnumPicker: error rebuilding items on EnumType change. {ex}");
            }
        }

        /// <summary>
        /// The OnUseDisplayOrderPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private async static void OnUseDisplayOrderPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            EnumPicker picker = (EnumPicker)bindable;

            if (!picker._isLoaded)
            {
                return;
            }

            try
            {
                await picker.RebuildItemsSource();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnumPicker: error rebuilding items on UseDisplayOrder change. {ex}");
            }
        }

        /// <summary>
        /// The RebuildItemsSource.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private Task RebuildItemsSource()
        {
            if (this.EnumType == null)
            {
                this.ItemsSource = null;
                this.SelectedItem = null;
                this.SelectedIndex = -1;
                return Task.CompletedTask;
            }

            Type enumType = this.EnumType;

            if (!enumType.GetTypeInfo().IsEnum)
            {
                throw new ArgumentException("EnumPicker: EnumType property must be enumeration type");
            }

            object? currentSelection = this.SelectedItem;

            this.ItemDisplayBinding = new Binding(
                path: ".",
                converter: EnumDisplayNameConverter,
                converterParameter: this.EnumDisplayMember);

            Array values = Enum.GetValues(enumType);

            object[] items;

            if (!this.UseDisplayOrder)
            {
                items = values.Cast<object>().ToArray();
            }
            else
            {
                items = values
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
            }

            this.ItemsSource = items;

            if (currentSelection != null)
            {
                int newIndex = Array.IndexOf(items, currentSelection);
                this.SelectedIndex = newIndex;
            }
            else
            {
                this.SelectedIndex = -1;
            }

            return Task.CompletedTask;
        }

        #endregion

        /// <summary>
        /// Defines the <see cref="EnumDisplayAttributeValueConverter" />.
        /// </summary>
        [Obsolete("This Converter has moved outside to EnumDisplayAttributeValueConverter.shared.cs")]
        private sealed class EnumDisplayAttributeValueConverter : IValueConverter
        {
            #region Methods

            /// <summary>
            /// The Convert.
            /// </summary>
            /// <param name="value">The value<see cref="object?"/>.</param>
            /// <param name="targetType">The targetType<see cref="Type"/>.</param>
            /// <param name="parameter">The parameter<see cref="object?"/>.</param>
            /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
            /// <returns>The <see cref="object"/>.</returns>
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

            /// <summary>
            /// The ConvertBack.
            /// </summary>
            /// <param name="value">The value<see cref="object?"/>.</param>
            /// <param name="targetType">The targetType<see cref="Type"/>.</param>
            /// <param name="parameter">The parameter<see cref="object?"/>.</param>
            /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
            /// <returns>The <see cref="object"/>.</returns>
            public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }

            #endregion
        }
    }
}
