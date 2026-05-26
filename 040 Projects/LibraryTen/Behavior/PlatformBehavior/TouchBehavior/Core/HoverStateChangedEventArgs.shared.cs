// <copyright file="HoverStateChangedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="HoverStateChangedEventArgs"/>
/// </summary>
public class HoverStateChangedEventArgs(HoverState state) : EventArgs
{
    /// <summary>
    /// Gets the new <see cref="HoverState"/> of the element.
    /// </summary>
    public HoverState State { get; } = state;
}