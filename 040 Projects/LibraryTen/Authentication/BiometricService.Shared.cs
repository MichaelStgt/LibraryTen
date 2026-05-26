// <copyright file="BiometricService.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Authentication;
#if NET && !ANDROID && !IOS && !WINDOWS && !MACCATALYST

internal partial class BiometricService : IBiometric
{
    public partial Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public partial Task<BiometricHwStatus> GetAuthenticationStatusAsync(AuthenticatorStrength authStrength)
    {
        throw new NotImplementedException();
    }

    public partial Task<BiometricType[]> GetEnrolledBiometricTypesAsync()
    {
        throw new NotImplementedException();
    }

    private static partial bool GetIsPlatformSupported() => false;
}

#endif