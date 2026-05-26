// <copyright file="EnumToBoolConverter.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;
using System.Reflection;

/// <summary>
///     Convert an <see cref="Enum" /> to corresponding <see cref="bool" />
///     see https://code-corner.dev/2023/11/04/Understanding-Flag-Enums-in-C/
///     for a nice and complete example
/// </summary>
[AcceptEmptyServiceProvider]
[ConverterInfo("Enum To Bool Converter", "A converter that allows you to convert an Enum to boolean value.")]
public partial class EnumToBoolConverter
    : BaseConverterOneWay<Enum?, bool, Enum?>
{
    /// <inheritdoc/>
    public override bool DefaultConvertReturnValue { get; set; } = false;

    /// <summary>
    ///     Enum values, that converts to <c>true</c> (optional)
    /// </summary>
    public IList<Enum> TrueValues { get; } = [];

    /// <summary>
    ///     Convert an <see cref="Enum" /> to corresponding <see cref="bool" />
    /// </summary>
    /// <param name="value"><see cref="Enum" /> value to convert</param>
    /// <param name="parameter">
    ///     Additional parameter for converter. Can be used for comparison instead of
    ///     <see cref="TrueValues" />
    /// </param>
    /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
    /// <returns>
    ///     False, if the value is not in <see cref="TrueValues" />. False, if <see cref="TrueValues" /> is empty and
    ///     value not equal to parameter.
    /// </returns>
    /// <exception cref="ArgumentException">If value is not an <see cref="Enum" /></exception>
    public override bool ConvertFrom(Enum? value, Enum? parameter = null, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);

        return this.TrueValues.Count == 0
            ? CompareTwoEnums(value, parameter)
            : this.TrueValues.Any(item => CompareTwoEnums(value, item));

        static bool CompareTwoEnums(in Enum valueToCheck, in Enum? referenceEnumValue)
        {
            if (referenceEnumValue is null)
            {
                return false;
            }

            var valueToCheckType = valueToCheck.GetType();
            var referenceEnumValueType = referenceEnumValue.GetType();

            if (valueToCheckType != referenceEnumValueType)
            {
                return false;
            }

            if (valueToCheckType != referenceEnumValue.GetType())
            {
                return false;
            }

            if (valueToCheckType.GetTypeInfo().GetCustomAttribute<FlagsAttribute>() is not null)
            {
                var yyy = valueToCheck.HasFlag(referenceEnumValue);
                return yyy;
            }

            return Equals(valueToCheck, referenceEnumValue);
        }
    }
}