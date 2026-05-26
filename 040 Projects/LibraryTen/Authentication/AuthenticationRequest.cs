// <copyright file="AuthenticationRequest.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication
{
    /// <summary>
    /// Defines the <see cref="AuthenticationRequest" />.
    /// </summary>
    public class AuthenticationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether AllowPasswordAuth.
        /// </summary>
        public bool AllowPasswordAuth { get; set; }

        /// <summary>
        /// Gets or sets the AuthStrength.
        /// </summary>
        public AuthenticatorStrength AuthStrength { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the NegativeText.
        /// </summary>
        public string? NegativeText { get; set; }

        /// <summary>
        /// Gets or sets the Subtitle.
        /// </summary>
        public string? Subtitle { get; set; }

        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string? Title { get; set; }

        #endregion
    }
}