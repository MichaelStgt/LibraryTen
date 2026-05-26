// <copyright file="BiometricService.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication
{
    /// <summary>
    /// Defines the <see cref="BiometricService" />.
    /// </summary>
    internal partial class BiometricService : IBiometric
    {
        #region Properties

        /// <summary>
        /// Gets a value indicating whether IsPlatformSupported.
        /// </summary>
        public bool IsPlatformSupported { get; } = GetIsPlatformSupported();

        #endregion

        #region Methods

        /// <summary>
        /// The AuthenticateAsync.
        /// </summary>
        /// <param name="request">The request<see cref="AuthenticationRequest"/>.</param>
        /// <param name="token">The token<see cref="CancellationToken"/>.</param>
        /// <returns>The <see cref="Task{AuthenticationResponse}"/>.</returns>
        public partial Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request, CancellationToken token);

        /// <summary>
        /// The GetAuthenticationStatusAsync.
        /// </summary>
        /// <param name="authStrength">The authStrength<see cref="AuthenticatorStrength"/>.</param>
        /// <returns>The <see cref="Task{BiometricHwStatus}"/>.</returns>
        public partial Task<BiometricHwStatus> GetAuthenticationStatusAsync(AuthenticatorStrength authStrength = AuthenticatorStrength.Strong);

        /// <summary>
        /// The GetEnrolledBiometricTypesAsync.
        /// </summary>
        /// <returns>Returns all available Biometric types as <see cref="Task"/>.</returns>
        public partial Task<BiometricType[]> GetEnrolledBiometricTypesAsync();

        /// <summary>
        /// The GetIsPlatformSupported.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        private static partial bool GetIsPlatformSupported();

        #endregion
    }
}
