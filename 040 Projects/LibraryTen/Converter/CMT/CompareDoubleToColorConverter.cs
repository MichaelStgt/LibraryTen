// <copyright file="CompareDoubleToColorConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    /// <summary>
    /// Compares a double value against the ComparingValue property
    /// This is just an Example of a CompareConverter that takes a double to an Color
    /// Conversion. The base Type of this can convert any other comparable types as well.
    /// and return any other type like Text, Boolean, etc.
    /// and returns a <see cref="Color"/> based on the comparison.
    /// </summary>
    [AcceptEmptyServiceProvider]
    public sealed class CompareDoubleToColorConverter : CompareConverter<double, Color>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CompareDoubleToColorConverter"/> class.
        /// </summary>
        public CompareDoubleToColorConverter()
            : base()
        {

        }
    }

    [AcceptEmptyServiceProvider]
    public sealed class CompareDoubleToStringConverter : CompareConverter<double, object>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CompareDoubleToColorConverter"/> class.
        /// </summary>
        public CompareDoubleToStringConverter()
            : base()
        {

        }
    }

    [AcceptEmptyServiceProvider]
    public sealed class CompareDoubleToObjectConverter : CompareConverter<double, object>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CompareDoubleToColorConverter"/> class.
        /// </summary>
        public CompareDoubleToObjectConverter()
            : base()
        {

        }
    }
}