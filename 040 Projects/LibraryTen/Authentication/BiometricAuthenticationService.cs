// <copyright file="BiometricAuthenticationService.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication
{
    /// <summary>
    /// The biometric authentication service.
    /// </summary>
    public static class BiometricAuthenticationService
    {
        /// <summary>
        /// The default Implementation.
        /// </summary>
        private static readonly Lazy<IBiometric> DefaultImplementation =
            new(() => new BiometricService(), LazyThreadSafetyMode.PublicationOnly);

        /// <summary>
        /// Gets the default.
        /// </summary>
        /// <value>An IBiometric</value>
        public static IBiometric Default
        {
            get => DefaultImplementation.Value;
        }
    }
}