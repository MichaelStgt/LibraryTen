// <copyright file="EnumDisplayAttributeValueConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using LibraryTen.Controls;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="EnumDisplayAttributeValueConverter" />.
    /// </summary>
    public class EnumDisplayAttributeValueConverter
        : BaseConverterOneWay<object?, object?, DisplayMember>
    {
        #region Fields

        /// <summary>
        /// Defines the DefaultConvertReturnValueProperty.
        /// </summary>
        public static readonly BindableProperty DefaultConvertReturnValueProperty =
            BindableProperty.Create(
            nameof(DefaultConvertReturnValue),
            typeof(object),
            typeof(EnumDisplayAttributeValueConverter),
            defaultValue: default);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override object? DefaultConvertReturnValue
        {
            get
            {
                return (object?)this.GetValue(DefaultConvertReturnValueProperty);
            }

            set
            {
                this.SetValue(DefaultConvertReturnValueProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="object?"/>.</param>
        /// <param name="parameter">The parameter<see cref="DisplayMember"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo?"/>.</param>
        /// <returns>The <see cref="object?"/>.</returns>
        public override object? ConvertFrom(object? value, DisplayMember parameter, CultureInfo? culture)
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
                object? o = null;
                switch (member)
                {
                    case DisplayMember.Name:
                        break;
                    case DisplayMember.Description:
                        o = display.GetDescription();
                        break;
                    case DisplayMember.ShortName:
                        o = display.GetShortName();
                        // return s;
                        break;
                    case DisplayMember.Prompt:
                        o = display.GetPrompt();
                        // return p;
                        break;
                    default:
                        o = display.GetName();
                        break;
                }

                return o ?? enumMemberName;
                //return member switch
                //{
                //    DisplayMember.Description => display.GetDescription() ?? enumMemberName,
                //    DisplayMember.ShortName => display.GetShortName() ?? enumMemberName,
                //    DisplayMember.Prompt => display.GetPrompt() ?? enumMemberName,
                //    _ => display.GetName() ?? enumMemberName,
                //};
            }
            catch (InvalidOperationException ex)
            {
                if (this.DefaultConvertReturnValue != default/* is object fallbackValue*/)
                {
                    return this.DefaultConvertReturnValue;
                }

                // DisplayAttribute throws InvalidOperationException when a resource key can't be resolved.
                string resourceTypeName = display.ResourceType?.FullName ?? "<null>";
                string message =
                    $"EnumPicker: failed to resolve DisplayAttribute.{member} for '{enumType.FullName}.{enumMemberName}'. " + Environment.NewLine +
                    $"ResourceType={resourceTypeName}. " + Environment.NewLine +
                    $"Error: {ex.Message}";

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

        #endregion
    }
}
