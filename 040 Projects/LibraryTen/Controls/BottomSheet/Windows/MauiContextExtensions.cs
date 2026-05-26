// <copyright file="MauiContextExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2025.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Maui.Platform
{
    using System;
    using System.Runtime.CompilerServices;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Maui;
    using Microsoft.UI.Xaml;
    using Window = Microsoft.UI.Xaml.Window;

    // [Nullable(0)]
    // [NullableContext(1)]
    public static class MauiContextExtensions
    {
        //public static IServiceProvider GetApplicationServices(this IMauiContext mauiContext)
        //{
        //    IServiceProvider services = MauiWinUIApplication.Current.Services;
        //    if (services == null)
        //    {
        //        throw new InvalidOperationException("Unable to find Application Services");
        //    }

        //    return services;
        //}

        //public static NavigationRootManager GetNavigationRootManager(this IMauiContext mauiContext)
        //{
        //    return mauiContext.Services.GetRequiredService<NavigationRootManager>();
        //}

        //// [return: Nullable(2)]
        //public static Window GetOptionalPlatformWindow(this IMauiContext mauiContext)
        //{
        //    return ServiceProviderServiceExtensions.GetService<Window>(mauiContext.Services);
        //}

        public static Window GetPlatformWindow(this IMauiContext mauiContext)
        {
            return mauiContext.Services.GetRequiredService<Window>();
        }

        // public static IMauiContext MakeScoped(this IMauiContext mauiContext, bool registerNewNavigationRoot)
        // {
        //    MauiContext mauiContext1 = new MauiContext(mauiContext.Services);
        //    if (registerNewNavigationRoot)
        //    {
        //        mauiContext1.AddWeakSpecific<NavigationRootManager>(new NavigationRootManager(mauiContext1.GetPlatformWindow()));
        //    }
        //    return mauiContext1;
        // }
    }
}