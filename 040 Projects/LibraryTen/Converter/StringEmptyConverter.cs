// <copyright file="StringEmptyConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Globalization;

    /// <summary>
    /// Defines the <see cref="StringEmptyConverter" />.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("DebuggerAttached Converter", "A converter that checks if the debugger is attached.")]
    public class StringEmptyConverter : BaseConverterOneWay<string, bool>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override bool DefaultConvertReturnValue { get; set; } = true;

        #endregion

        #region Methods

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        public override bool ConvertFrom(string value, CultureInfo? culture)
        {
            //if (Debugger.IsAttached)
            //{
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }
            // }

            return this.DefaultConvertReturnValue;
        }

        #endregion
    }
}
