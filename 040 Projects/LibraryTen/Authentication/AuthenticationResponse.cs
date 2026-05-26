// <copyright file="AuthenticationResponse.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication
{
    /// <summary>
    /// Defines the <see cref="AuthenticationResponse" />.
    /// </summary>
    public class AuthenticationResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the AuthenticationType.
        /// </summary>
        public AuthenticationType AuthenticationType { get; set; }

        /// <summary>
        /// Gets or sets the ErrorMsg.
        /// </summary>
        public string? ErrorMsg { get; set; }

        /// <summary>
        /// Gets or sets the Status.
        /// </summary>
        public BiometricResponseStatus Status { get; set; }

        #endregion
    }
}