// <copyright file="BaseConverterOneWay.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

/// <summary>
/// Abstract class used to implement converters that implement the Convert logic.
/// </summary>
/// <typeparam name="TFrom">Type of the input value</typeparam>
/// <typeparam name="TTo">Type of the output value</typeparam>
public abstract class BaseConverterOneWay
    <[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TFrom,
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TTo>
    : BaseConverter<TFrom, TTo>
{
    /// <inheritdoc/>
    public sealed override TFrom DefaultConvertBackReturnValue
    {
        get
        {
            Debug.WriteLine($"{nameof(this.DefaultConvertBackReturnValue)} is not used for {nameof(BaseConverterOneWay<TFrom, TTo>)}");
#pragma warning disable CS8603 // Possible null reference return.
            return default;
#pragma warning restore CS8603 // Possible null reference return.
            // throw new NotSupportedException($"{nameof(this.DefaultConvertBackReturnValue)} is not used for ${nameof(BaseConverterOneWay<TFrom, TTo>)}");
        }

        set
        {
            Debug.WriteLine($"{nameof(this.DefaultConvertBackReturnValue)} is not used for {nameof(BaseConverterOneWay<TFrom, TTo>)}");
            // throw new NotSupportedException($"{nameof(this.DefaultConvertBackReturnValue)} is not used for ${nameof(BaseConverterOneWay<TFrom, TTo>)}");
        }
    }

    /// <inheritdoc/>
    public sealed override TFrom ConvertBackTo(TTo value, CultureInfo? culture)
    {
        throw new NotSupportedException("Impossible to revert to original value. Consider setting BindingMode to OneWay.");
    }
}

/// <summary>
/// Abstract class used to implement converters that implement the Convert logic.
/// </summary>
/// <typeparam name="TFrom">Type of the input value</typeparam>
/// <typeparam name="TTo">Type of the output value</typeparam>
/// <typeparam name="TParam">Type of parameter</typeparam>
public abstract class BaseConverterOneWay
    <[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TFrom,
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TTo,
    TParam> :
    BaseConverter<TFrom, TTo, TParam>
{
    /// <inheritdoc/>
    public sealed override TFrom DefaultConvertBackReturnValue
    {
        get
        {
            Debug.WriteLine($"{nameof(this.DefaultConvertBackReturnValue)} 'get' is not used for {nameof(BaseConverterOneWay<TFrom, TTo, TParam>)}");
            // throw new NotSupportedException($"{nameof(this.DefaultConvertBackReturnValue)} is not used for ${nameof(BaseConverterOneWay<TFrom, TTo, TParam>)}");
#pragma warning disable CS8603 // Possible null reference return.
            return default;
#pragma warning restore CS8603 // Possible null reference return.
        }

        set
        {
            Debug.WriteLine($"{nameof(this.DefaultConvertBackReturnValue)} 'set' is not used for {nameof(BaseConverterOneWay<TFrom, TTo, TParam>)}");
            // throw new NotSupportedException($"{nameof(this.DefaultConvertBackReturnValue)} is not used for ${nameof(BaseConverterOneWay<TFrom, TTo, TParam>)}");
        }
    }

    /// <inheritdoc/>
    public sealed override TFrom ConvertBackTo(TTo? value, TParam? parameter, CultureInfo? culture)
    {
        throw new NotSupportedException("Impossible to revert to original value. Consider setting BindingMode to OneWay.");
    }
}