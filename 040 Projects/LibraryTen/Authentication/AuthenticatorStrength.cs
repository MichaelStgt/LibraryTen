// <copyright file="AuthenticatorStrength.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication;

// An android only enum to specify if you want to perform weak or strong biometric auth
public enum AuthenticatorStrength
{
    // Authentication using a Class 3 biometric, as defined on the Android compatibility definition page.
    Strong,

    // Authentication using a Class 2 biometric, as defined on the Android compatibility definition page.
    Weak,
}