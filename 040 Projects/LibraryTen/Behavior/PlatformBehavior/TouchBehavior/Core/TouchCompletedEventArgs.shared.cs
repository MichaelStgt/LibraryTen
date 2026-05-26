// <copyright file="TouchCompletedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="TouchGestureCompletedEventArgs"/>
/// </summary>
public class TouchGestureCompletedEventArgs(object? touchCommandParameter) : EventArgs
{
    /// <summary>
    /// Gets the parameter associated with the touch event.
    /// </summary>
    public object? TouchCommandParameter { get; } = touchCommandParameter;
}