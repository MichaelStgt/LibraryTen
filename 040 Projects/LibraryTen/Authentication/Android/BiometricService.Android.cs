// <copyright file="BiometricService.Android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if ANDROID
namespace LibraryTen.Authentication
{
    using Android.Content.PM;
    using AndroidX.Biometric;
    using AndroidX.Core.Content;
    using Java.Util.Concurrent;
    using Activity = AndroidX.AppCompat.App.AppCompatActivity;
    using BiometricPrompt = AndroidX.Biometric.BiometricPrompt;
    using Platform = Microsoft.Maui.ApplicationModel.Platform;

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
            try
            {
                if (Platform.CurrentActivity is not Activity activity)
                {
                    // This case should be logically unreachable but adding this just
                    // In case for some reason Platform's CurrentActivity decides to flip with me.
                    return new AuthenticationResponse
                    {
                        Status = BiometricResponseStatus.Failure,
                        ErrorMsg = "Your Platform.CurrentActivity either returned null or is not of type `AndroidX.AppCompat.App.AppCompatActivity`, ensure your Activity is of the right type and that its not null when you call this method",
                    };
                }

                var strength = request.AuthStrength.Equals(AuthenticatorStrength.Strong) ?
                   BiometricManager.Authenticators.BiometricStrong :
                   BiometricManager.Authenticators.BiometricWeak;

                var allInfo = new BiometricPrompt.PromptInfo.Builder()
                        .SetTitle(request.Title ?? string.Empty)
                        .SetSubtitle(request.Subtitle)
                        .SetDescription(request.Description);

                if (request.AllowPasswordAuth)
                {
                    allInfo.SetAllowedAuthenticators(strength | BiometricManager.Authenticators.DeviceCredential);
                }
                else
                {
                    allInfo.SetNegativeButtonText(request.NegativeText ?? string.Empty);
                    allInfo.SetAllowedAuthenticators(strength);
                }

                var promptInfo = allInfo.Build();
                IExecutor executor = ContextCompat.GetMainExecutor(activity) ?? throw new InvalidOperationException("MainExecutor cannot be null.");
                var authCallback = new AuthCallback()
                {
                    Response = new TaskCompletionSource<AuthenticationResponse>(),
                };

                var biometricPrompt = new BiometricPrompt(activity, executor, authCallback);

                await using (token.Register(() => biometricPrompt.CancelAuthentication()))
                {
                    biometricPrompt.Authenticate(promptInfo);
                    var response = await authCallback.Response.Task;
                    return response;
                }
            }
            catch (Exception ex)
            {
                return new AuthenticationResponse
                {
                    Status = BiometricResponseStatus.Failure,
                    ErrorMsg = ex.Message + ex.StackTrace,
                };
            }
        }

        /// <summary>
        /// The GetAuthenticationStatusAsync.
        /// </summary>
        /// <param name="authStrength">The authStrength<see cref="AuthenticatorStrength"/>.</param>
        /// <returns>The <see cref="Task{BiometricHwStatus}"/>.</returns>
        public partial Task<BiometricHwStatus> GetAuthenticationStatusAsync(AuthenticatorStrength authStrength)
        {
            if (Platform.CurrentActivity is not Activity activity)
            {
                return Task.FromResult(BiometricHwStatus.Failure);
            }

            var biometricManager = BiometricManager.From(activity);
            var strength = authStrength.Equals(AuthenticatorStrength.Strong) ?
                BiometricManager.Authenticators.BiometricStrong :
                BiometricManager.Authenticators.BiometricWeak;

            var value = biometricManager.CanAuthenticate(strength);
            var response = value switch
            {
                BiometricManager.BiometricSuccess => BiometricHwStatus.Success,
                BiometricManager.BiometricErrorNoHardware => BiometricHwStatus.NoHardware,
                BiometricManager.BiometricErrorHwUnavailable => BiometricHwStatus.Unavailable,
                BiometricManager.BiometricErrorNoneEnrolled => BiometricHwStatus.NotEnrolled,
                BiometricManager.BiometricErrorUnsupported => BiometricHwStatus.Unsupported,
                _ => BiometricHwStatus.Failure,
            };

            return Task.FromResult(response);
        }

        /// <summary>
        /// The GetEnrolledBiometricTypesAsync.
        /// </summary>
        /// <returns>The <see cref="Task{BiometricType}"/>.</returns>
        public partial Task<BiometricType[]> GetEnrolledBiometricTypesAsync()
        {
            var availableOptions = new BiometricType[2];
            if (Platform.CurrentActivity is Activity activity)
            {
                var biometricManager = BiometricManager.From(activity);
                var canAuthenticate = biometricManager.CanAuthenticate(BiometricManager.Authenticators.BiometricWeak);
                if (canAuthenticate == BiometricManager.BiometricErrorNoneEnrolled)
                {
                    availableOptions[0] = BiometricType.None;
                    availableOptions[1] = BiometricType.None;
                }
                if (canAuthenticate == BiometricManager.BiometricSuccess)
                {
                    // Determine the type of biometric hardware available
                    PackageManager? packageManager = activity.PackageManager;
                    var isFingerprint = packageManager?.HasSystemFeature(PackageManager.FeatureFingerprint) ?? false;
                    var isFace = OperatingSystem.IsAndroidVersionAtLeast(29) && (packageManager?.HasSystemFeature(PackageManager.FeatureFace) ?? false);
                    // Todo: Check, if we could use Face Authentication on Android versions < 10 (API level 29)
                    // if it is available via some manufacturer specific implementation
                    // instead of always using fingerprint authentication.
                    if (isFace)
                    {
                        availableOptions[0] = BiometricType.Face;
                    }

                    if (isFingerprint)
                    {
                        availableOptions[1] = BiometricType.Fingerprint;
                    }

                    if (!isFace && !isFingerprint)
                    {
                        availableOptions[0] = BiometricType.None;
                        availableOptions[1] = BiometricType.None;
                    }
                }
            }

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