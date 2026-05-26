// <copyright file="TouchStatusChangedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="TouchStatusChangedEventArgs"/>
/// </summary>
public class TouchStatusChangedEventArgs(TouchStatus status) : EventArgs
{
    /// <summary>
    /// Gets the current touch status.
    /// </summary>
    public TouchStatus Status { get; } = status;
}