// <copyright file="Options.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;

/// <summary>
/// .NET MAUI Community Toolkit Core Options.
/// </summary>
public class Options
{
    internal static bool ShouldUseStatusBarBehaviorOnAndroidModalPage
    {
        get; private set;
    }
    internal static bool ShouldSuppressExceptionsInBehaviors
    {
        get; private set;
    } = false;

    /// <summary>
    /// Enables the use of the DialogFragment Lifecycle service for Android.
    /// </summary>
    /// <param name="value">true if yes or false if you want to implement your own.</param>
    /// <remarks>
    /// Default value is fasle.
    /// </remarks>
    public void SetShouldUseStatusBarBehaviorOnAndroidModalPage(bool value) => ShouldUseStatusBarBehaviorOnAndroidModalPage = value;
}