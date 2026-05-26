// <copyright file="IBiometric.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication
{
    #region Interfaces

    /// <summary>
    /// Defines the <see cref="IBiometric" />.
    /// </summary>
    public interface IBiometric
    {
        #region Properties

        /// <summary>
        /// Gets a value indicating whether IsPlatformSupported.
        /// </summary>
        bool IsPlatformSupported { get; }

        #endregion

        #region Methods

        /// <summary>
        /// The AuthenticateAsync.
        /// </summary>
        /// <param name="request">The request<see cref="AuthenticationRequest"/>.</param>
        /// <param name="token">The token<see cref="CancellationToken"/>.</param>
        /// <returns>The <see cref="Task{AuthenticationResponse}"/>.</returns>
        Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request, CancellationToken token);

        /// <summary>
        /// The GetAuthenticationStatusAsync.
        /// </summary>
        /// <param name="authStrength">The authStrength<see cref="AuthenticatorStrength"/>.</param>
        /// <returns>The <see cref="Task{BiometricHwStatus}"/>.</returns>
        Task<BiometricHwStatus> GetAuthenticationStatusAsync(AuthenticatorStrength authStrength = AuthenticatorStrength.Strong);

        /// <summary>
        /// The GetEnrolledBiometricTypesAsync.
        /// </summary>
        /// <returns>The <see cref="Task{BiometricType}"/>.</returns>
        Task<BiometricType[]> GetEnrolledBiometricTypesAsync();

        #endregion
    }

    #endregion
}