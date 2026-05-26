// <copyright file="BiometricHwStatus.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication;

/// <summary>
/// This enum gives you an idea of
/// what the current status is for your hardware/device.
/// </summary>
public enum BiometricHwStatus
{
    NoHardware,
    Unavailable,
    Unsupported,
    NotEnrolled,
    LockedOut,
    Success,
    Failure,
}