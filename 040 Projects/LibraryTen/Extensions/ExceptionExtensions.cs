// <copyright file="ExceptionExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System;

using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Defines the <see cref="ExceptionExtensions" />.
/// </summary>
public static class ExceptionExtensions
{
    #region Methods

    /// <summary>
    /// The ThrowMinMaxException.
    /// </summary>
    /// <typeparam name="T">.</typeparam>
    /// <param name="min">The min.</param>
    /// <param name="max">The max.</param>
    [DoesNotReturn]
    public static void ThrowMinMaxException<T>(T min, T max)
    {
        throw new ArgumentException($"Min value ({min}) greater max value ({max})");
    }

    /// <summary>
    /// Write the origin of the error and the error errorMessage to the Debug.Window.
    /// </summary>
    /// <param name="ex">The ex<see cref="Exception"/>.</param>
    /// <param name="origin">The origin<see cref="string"/>.</param>
    /// <param name="errorMessage">The errorMessage<see cref="string"/>.</param>
    public static void WriteLine(this Exception ex, string origin, string errorMessage = "")
    {
        string message = errorMessage == string.Empty ? ex.Message : errorMessage;
        string debugOutput = $"[{origin}] Original error: {message}";

        Debug.WriteLine(debugOutput);
    }

    #endregion
}