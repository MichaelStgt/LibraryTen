// <copyright file="TouchStateChangedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="TouchStateChangedEventArgs"/>
/// </summary>
public class TouchStateChangedEventArgs(TouchState state) : EventArgs
{
    /// <summary>
    /// Gets the current state of the touch event.
    /// </summary>
    public TouchState State { get; } = state;
}