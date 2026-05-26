// <copyright file="BiometricService.Windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if WINDOWS
namespace LibraryTen.Authentication
{
    using Windows.Security.Credentials.UI;

    /// <summary>
    /// Defines the <see cref="BiometricService" />.
    /// </summary>
    internal partial class BiometricService
    {
        #region Methods

        /// <summary>
        /// The AuthenticateAsync.
        /// </summary>
        /// <param name="request">The request<see cref="AuthenticationRequest"/>.</param>
        /// <param name="token">The token<see cref="CancellationToken"/>.</param>
        /// <returns>The <see cref="Task{AuthenticationResponse}"/>.</returns>
        public partial async Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request, CancellationToken token)
        {
            var response = new AuthenticationResponse();

            try
            {
                // var verificationResult = await UserConsentVerifier.RequestVerificationAsync(authRequestConfig.Reason);
                var verificationResult = await UserConsentVerifier.RequestVerificationAsync(request.Title);

                switch (verificationResult)
                {
                    case UserConsentVerificationResult.Verified:
                        response.ErrorMsg = "No Error";
                        response.Status = BiometricResponseStatus.Success;
                        return response;
                    case UserConsentVerificationResult.DeviceBusy:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "Request canceled";
                        break;
                    case UserConsentVerificationResult.DeviceNotPresent:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "Device Not Present";
                        break;
                    case UserConsentVerificationResult.DisabledByPolicy:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "DisabledByPolicy";
                        break;
                    case UserConsentVerificationResult.NotConfiguredForUser:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "NotConfiguredForUser";
                        break;
                    case UserConsentVerificationResult.RetriesExhausted:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "RetriesExhausted";
                        break;
                    case UserConsentVerificationResult.Canceled:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "Request canceled";
                        break;
                    default:
                        response.Status = BiometricResponseStatus.Failure;
                        response.ErrorMsg = "To be specified";
                        // return response;
                        // result.Status = FingerprintAuthenticationResultStatus.Failed;
                        break;
                }
            }
            catch (Exception ex)
            {
                response.Status = BiometricResponseStatus.Failure;
                response.ErrorMsg = ex.Message;
            }

            return response;
        }

        /// <summary>
        /// The GetAuthenticationStatusAsync.
        /// </summary>
        /// <param name="authStrength">The authStrength<see cref="AuthenticatorStrength"/>.</param>
        /// <returns>The <see cref="Task{BiometricHwStatus}"/>.</returns>
        public partial async Task<BiometricHwStatus> GetAuthenticationStatusAsync(AuthenticatorStrength authStrength)
        {
            var uwpAvailability = await UserConsentVerifier.CheckAvailabilityAsync();

            switch (uwpAvailability)
            {
                case UserConsentVerifierAvailability.Available:
                    return BiometricHwStatus.Success;
                case UserConsentVerifierAvailability.DeviceNotPresent:
                    return BiometricHwStatus.NoHardware;
                case UserConsentVerifierAvailability.NotConfiguredForUser:
                    return BiometricHwStatus.NotEnrolled;
                case UserConsentVerifierAvailability.DisabledByPolicy:
                    return BiometricHwStatus.NotEnrolled;
                case UserConsentVerifierAvailability.DeviceBusy:
                default:
                    return BiometricHwStatus.Unsupported;
            }
        }

        /// <summary>
        /// The GetEnrolledBiometricTypesAsync.
        /// </summary>
        /// <returns>The <see cref="Task{BiometricType[]}"/>.</returns>
        public partial Task<BiometricType[]> GetEnrolledBiometricTypesAsync()
        {
            var availableOptions = new BiometricType[2];

            return Task.FromResult(availableOptions);
        }

        /// <summary>
        /// The GetIsPlatformSupported.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        private static partial bool GetIsPlatformSupported() => true;

        #endregion
    }
}
#endif