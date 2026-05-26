// <copyright file="ListToStringConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// <summary>
//     Contains the ListToStringConverter class, which provides a converter that can be bound to an IEnumerable
//     and returns a concatenated string of all string representations or specified property values of the underlying objects.
// </summary>
namespace LibraryTen.Converter
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    /// <summary>
    /// Defines the <see cref="ListToStringConverter" />. Todo: Optimize this with Copilot. - Add option to select
    /// property from items in the list to concat. - Create a Bindable Property of Type IEnumerable<!--<string> to allow
    /// binding to a list in XAML.--> Allow this to Bind to an Array or IEnumerable in XAML and convert that to a
    /// concatenated string.
    /// </summary>
    [ConverterInfo("List To (concatenated) String Converter", "A converter that can be bound to an Enumerable and returns a concated string of all strings of Properties of the underlying object.")]
    public partial class ListToStringConverter
        : BaseConverterOneWay<IEnumerable, string?, object?>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override string? DefaultConvertReturnValue { get; set; } = default;

        /// <summary>
        /// Gets or sets the PropertyName.
        /// </summary>
        public string PropertyName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Separator.
        /// </summary>
        public string Separator { get; set; } = ",";

        #endregion

        #region Methods

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public override string? ConvertFrom(IEnumerable value, object? parameter, CultureInfo? culture)
        {
            // var pt = base.ParamType;
            // var tt = base.ToType;
            // var ft = base.FromType;
            if (parameter is string s)
            {
                this.Separator = s;
            }

            if (value != null)
            {
                string returnValue = string.Empty;

                if (value is IEnumerable collection && collection.Count() > 0)
                {
                    IEnumerable<string?> values;

                    if (string.IsNullOrEmpty(this.PropertyName))
                    {
                        values = from val in collection.OfType<object>()
                                 select val.ToString();
                    }
                    else
                    {
                        values = collection.Cast<object>().Select(s =>
                        {
                            var x = s.GetPropertyValue<object>(this.PropertyName) as string;
                            // var popOver = s.GetPropertyValue(this.PropertyName) as string;
                            return x ?? s.ToString();
                        });
                    }
                    returnValue = string.Join(this.Separator, values);
                    return returnValue;
                }
            }
            return this.DefaultConvertReturnValue;
        }

        #endregion
    }
}
