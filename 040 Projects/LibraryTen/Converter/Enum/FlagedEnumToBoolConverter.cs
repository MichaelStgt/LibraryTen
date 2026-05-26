// <copyright file="EnumToBooleanConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Globalization;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="FlaggedEnumToBoolConverter" />.
    /// This converter is based on the recommmendations on
    /// https://stackoverflow.com/questions/397556/how-to-bind-radiobuttons-to-an-enum.
    /// </summary>
    [ConverterInfo("Flagged Enum To Bool Converter", "A converter that allows you to convert an flagged Enum to a boolean value and vis versa.")]
    public class FlaggedEnumToBoolConverter : IValueConverter, IMarkupExtension
    {
        #region Fields

        /// <summary>
        /// Defines the val.
        /// </summary>
        private int val;

        /// <summary>
        /// Defines the converted.
        /// </summary>
        bool converted = false;

        /// <summary>
        /// Defines the convertedValue.
        /// </summary>
        Enum? convertedValue = null;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the TrueValues.
        /// </summary>
        public IList<Enum> TrueValues { get; } = [];

        #endregion

        #region Methods

        /// <summary>
        /// The Convert.
        /// </summary>
        /// <param name="value">The valueToConvert<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameterValue<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Enum valueToConvert)
            {
                this.convertedValue = (Enum)valueToConvert;
                this.val = (int)value;
            }
            else
            {

                throw new ArgumentException("Value must be of type Enum.", nameof(value));
            }

            Enum? parameterValue = (Enum?)parameter;

            this.converted = this.TrueValues.Count == 0
            ? CompareTwoEnums(valueToConvert, parameterValue)
            : this.TrueValues.Any(item => CompareTwoEnums(valueToConvert, item));

            this.converted = CompareTwoEnums(valueToConvert, parameterValue);
            return this.converted;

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
                    var hasFlag = valueToCheck.HasFlag(referenceEnumValue);
                    return hasFlag;
                }

                return Equals(valueToCheck, referenceEnumValue);
            }
        }

        /// <summary>
        /// The ConvertBack.
        /// </summary>
        /// <param name="value">The valueToConvert<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameterValue<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (parameter is null)
            {
                throw new ArgumentNullException(nameof(parameter));
            }
            // Make sure this is only running once the Value has been converted.
            if (value is bool b && b != this.converted)
            {
                if (value is bool convertedValue && convertedValue)
                {
                    this.val = this.val | (int)parameter;
                    return Enum.Parse(targetType, this.val.ToString());
                }
                else
                {
                    this.val = this.val &= ~(int)parameter;
                    return Enum.Parse(targetType, this.val.ToString());
                }

                // this.converted = false;
            }

            return this.convertedValue!;
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        #endregion
    }
}
