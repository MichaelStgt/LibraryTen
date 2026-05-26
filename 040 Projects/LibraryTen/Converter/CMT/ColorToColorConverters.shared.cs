// <copyright file="ColorToColorConverters.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;
using LibraryTen.Extensions;

/// <summary>
/// Converts the incoming value from <see cref="Color"/> and returns the object of a type <see cref="Color"/>.
/// </summary>
[AcceptEmptyServiceProvider]
public partial class ColorToBlackOrWhiteConverter : BaseConverterOneWay<Color, Color>
{
    /// <inheritdoc/>
    public override Color DefaultConvertReturnValue { get; set; } = Colors.Transparent;

    /// <inheritdoc/>
    public override Color ConvertFrom(Color value, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.ToBlackOrWhite();
    }
}

/// <summary>
/// Converts the incoming value from <see cref="Color"/> and returns the object of a type <see cref="Color"/>.
/// </summary>
[AcceptEmptyServiceProvider]
public partial class ColorToColorForTextConverter : BaseConverterOneWay<Color, Color>
{
    /// <inheritdoc/>
    public override Color DefaultConvertReturnValue { get; set; } = Colors.Transparent;

    /// <inheritdoc/>
    public override Color ConvertFrom(Color value, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.ToBlackOrWhiteForText();
    }
}

/// <summary>
/// Converts the incoming value from <see cref="Color"/> and returns the object of a type <see cref="Color"/>.
/// </summary>
[AcceptEmptyServiceProvider]
public partial class ColorToGrayScaleColorConverter : BaseConverterOneWay<Color, Color>
{
    /// <inheritdoc/>
    public override Color DefaultConvertReturnValue { get; set; } = Colors.Transparent;

    /// <inheritdoc/>
    public override Color ConvertFrom(Color value, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.ToGrayScale();
    }
}

/// <summary>
/// Converts the incoming value from <see cref="Color"/> and returns the object of a type <see cref="Color"/>.
/// </summary>
[AcceptEmptyServiceProvider]
public partial class ColorToInverseColorConverter : BaseConverterOneWay<Color, Color>
{
    /// <inheritdoc/>
    public override Color DefaultConvertReturnValue { get; set; } = Colors.Transparent;

    /// <inheritdoc/>
    public override Color ConvertFrom(Color value, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.ToInverseColor();
    }
}

[AcceptEmptyServiceProvider]
public partial class StringToInverseColorConverter : BaseConverterOneWay<string, Color>
{
    /// <inheritdoc/>
    public override Color DefaultConvertReturnValue { get; set; } = Colors.Transparent;

    /// <inheritdoc/>
    public override Color ConvertFrom(string value, CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value != string.Empty)
        {
            Color c = Color.Parse(value);
            return c.ToInverseColor();
        }
        return this.DefaultConvertReturnValue;
    }
}