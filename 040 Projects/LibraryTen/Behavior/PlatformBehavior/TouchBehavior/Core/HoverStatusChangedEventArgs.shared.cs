// <copyright file="HoverStatusChangedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="HoverStatusChangedEventArgs"/>
/// </summary>
public class HoverStatusChangedEventArgs(HoverStatus status) : EventArgs
{
    /// <summary>
    /// Gets the new <see cref="HoverStatus"/> of the element.
    /// </summary>
    public HoverStatus Status { get; } = status;
}