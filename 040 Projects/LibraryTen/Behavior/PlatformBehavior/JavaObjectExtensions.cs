// <copyright file="JavaObjectExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

using System.Diagnostics.CodeAnalysis;

#if ANDROID
namespace LibraryTen.Extensions
{
    public static class JavaObjectExtensions
    {
        const DynamicallyAccessedMemberTypes Constructors = DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors;

        public static bool IsDisposed(this Java.Lang.Object obj)
        {
            return obj.Handle == IntPtr.Zero;
        }

        public static bool IsDisposed(this global::Android.Runtime.IJavaObject obj)
        {
            return obj.Handle == IntPtr.Zero;
        }

        public static bool IsAlive([NotNullWhen(true)] this Java.Lang.Object? obj)
        {
            if (obj == null)
                return false;

            return !obj.IsDisposed();
        }

        public static bool IsAlive([NotNullWhen(true)] this global::Android.Runtime.IJavaObject? obj)
        {
            if (obj == null)
                return false;

            return !obj.IsDisposed();
        }
    }
}
#endif