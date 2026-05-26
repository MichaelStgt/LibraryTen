// <copyright file="TouchState.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="TouchState"/>
/// </summary>
public enum TouchState
{
    /// <summary>
    /// The pointer is not over the element.
    /// </summary>
    Default,

    /// <summary>
    /// The pointer is over the element.
    /// </summary>
    Pressed
}