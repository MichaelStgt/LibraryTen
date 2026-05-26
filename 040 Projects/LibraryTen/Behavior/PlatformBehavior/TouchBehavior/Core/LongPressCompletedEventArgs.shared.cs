// <copyright file="LongPressCompletedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="LongPressCompletedEventArgs"/>
/// </summary>
public class LongPressCompletedEventArgs(object? longPressCommandParameter) : EventArgs
{
    /// <summary>
    /// Parameter
    /// </summary>
    public object? LongPressCommandParameter { get; } = longPressCommandParameter;
}