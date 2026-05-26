// <copyright file="BoolToObjectConverter.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using LibraryTen.Attributes;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;

    /// <summary>
    /// Converts boolean to object and vice versa.
    /// </summary>
    [AcceptEmptyServiceProvider]
    public partial class BoolToObjectConverter
        : BoolToObjectConverter<object>
    {
    }

    /// <summary>
    /// Converts <see cref="bool"/> to object and vice versa.
    /// </summary>
    [AcceptEmptyServiceProvider]
    //[Description("A converter that allows users to convert a bool value binding to a specific object.")]
    [ConverterInfo("Bool to Object", "A converter that allows users to convert a bool value binding to a specific object.")]
    public partial class BoolToObjectConverter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TObject> : BaseConverter<bool, TObject?>
    {
        /// <inheritdoc/>
        public override TObject? DefaultConvertReturnValue { get; set; } = default;

        /// <inheritdoc/>
        public override bool DefaultConvertBackReturnValue { get; set; } = false;

        /// <summary>
        /// The object that corresponds to True value.
        /// </summary>
        public TObject? TrueObject
        {
            get; set;
        }

        /// <summary>
        /// The object that corresponds to False value.
        /// </summary>
        public TObject? FalseObject
        {
            get; set;
        }

        /// <summary>
        /// Converts <see cref="bool"/> to object.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="culture">The culture to use in the converter.  This is not implemented.</param>
        /// <returns>The object assigned to <see cref="TrueObject"/> if value equals True, otherwise the value assigned to <see cref="FalseObject"/>.</returns>
        public override TObject? ConvertFrom(bool value, CultureInfo? culture = null)
        {
            return value ? this.TrueObject : this.FalseObject;
        }

        /// <summary>
        /// Converts back the object to <see cref="bool"/>.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="culture">The culture to use in the converter.  This is not implemented.</param>
        /// <returns>True if value equals <see cref="TrueObject"/>, otherwise False.</returns>
        public override bool ConvertBackTo(TObject? value, CultureInfo? culture = null)
        {
            if (default(TObject) is null && value is null && this.TrueObject is null)
            {
                return true;
            }

            if (value is not null)
            {
                return value.Equals(this.TrueObject);
            }

            ArgumentNullException.ThrowIfNull(value);

            throw new ArgumentException($"Value is not a valid {typeof(TObject).Name}", nameof(value));
        }
    }
}