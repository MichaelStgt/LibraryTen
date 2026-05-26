// <copyright file="IsEqualConverter.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Globalization;

    /// <summary>
    /// Checks whether the incoming value equals the provided parameter.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("Is Equal Converter", "The IsEqualConverter is a converter that allows users to convert any value binding to a boolean depending on whether or not it is equal to a different value. The initial binding contains the object that will be compared and the ConverterParameter contains the object to compare it to.")]
    public partial class IsEqualConverter : BaseConverterOneWay<object?, bool, object?>
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether DefaultConvertReturnValue.
        /// </summary>
        public override bool DefaultConvertReturnValue { get; set; } = false;

        #endregion

        #region Methods

        /// <summary>
        /// Checks whether the incoming value doesn't equal the provided parameter.
        /// </summary>
        /// <param name="value">The first object to compare.</param>
        /// <param name="parameter">The second object to compare.</param>
        /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
        /// <returns>True if <paramref name="value"/> and <paramref name="parameter"/> are equal, False if they are not equal.</returns>
        public override bool ConvertFrom(object? value, object? parameter, CultureInfo? culture = null)
        {
            Type? valueType = value?.GetType();
            Type? parameterType = parameter?.GetType();
            if (valueType != parameterType)
            {
                Debug.WriteLine("The type of the Value does not match the type of the Parameter.");
                return false;
            }

            var isEqual = EqualityComparer<object?>.Default.Equals(value, parameter);
            return isEqual;
            // return EqualityComparer<object?>.Default.Equals(value, parameter);
        }

        #endregion
    }
}
