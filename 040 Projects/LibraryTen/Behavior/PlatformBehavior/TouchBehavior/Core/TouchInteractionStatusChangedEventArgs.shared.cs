// <copyright file="TouchInteractionStatusChangedEventArgs.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// <see cref="TouchInteractionStatusChangedEventArgs"/>
/// </summary>
public class TouchInteractionStatusChangedEventArgs(TouchInteractionStatus touchInteractionStatus) : EventArgs
{
    /// <summary>
    /// Gets the current touch interaction status.
    /// </summary>
    public TouchInteractionStatus TouchInteractionStatus { get; } = touchInteractionStatus;
}