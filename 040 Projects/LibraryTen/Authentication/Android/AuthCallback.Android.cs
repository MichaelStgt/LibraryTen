// <copyright file="AuthCallback.android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication;
#if ANDROID
using Java.Lang;
using BiometricPrompt = AndroidX.Biometric.BiometricPrompt;

internal class AuthCallback : BiometricPrompt.AuthenticationCallback
{
    public required TaskCompletionSource<AuthenticationResponse> Response { get; set; }

    public override void OnAuthenticationSucceeded(BiometricPrompt.AuthenticationResult result)
    {
        base.OnAuthenticationSucceeded(result);
        var authType = result.AuthenticationType switch
        {
            BiometricPrompt.AuthenticationResultTypeBiometric => AuthenticationType.Biometric,
            BiometricPrompt.AuthenticationResultTypeDeviceCredential => AuthenticationType.DeviceCreds,
            _ => AuthenticationType.Unknown,
        };
        this.Response.TrySetResult(new AuthenticationResponse
        {
            Status = BiometricResponseStatus.Success,
            AuthenticationType = authType,
            ErrorMsg = string.Empty,
        });
    }

    public override void OnAuthenticationError(int errorCode, ICharSequence errString)
    {
        base.OnAuthenticationError(errorCode, errString);
        this.Response.TrySetResult(new AuthenticationResponse
        {
            Status = BiometricResponseStatus.Failure,
            ErrorMsg = $"Authentication failed, please try again later, error code:{errorCode} {errString}",
        });
    }
}
#endif