// <copyright file="DependencyInjectionExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Extensions.DependencyInjection
{
    using System.ComponentModel;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Defines the <see cref="DependencyInjectionExtensions" />.
    /// Extension methods for adding services to an Microsoft.Extensions.DependencyInjection.IServiceCollection.
    /// The difference between this and the Community Toolkit Extensions are the namespace and
    /// we add the name of the <see cref="NavigableElement"/> as route, if no string for the route is
    /// defined.
    /// </summary>
    public static class DependencyInjectionExtensions
    {
        #region New Methods

        /// <summary>
        /// Adds a <see cref="BindableObject"/> of the type specified in <typeparamref name="TView"/> and a ViewModel
        /// of the type specified in <typeparamref name="TViewModel"/> to the specified
        /// <see cref="IServiceCollection"/> with <see cref="ServiceLifetime.Singleton"/> lifetime.
        /// </summary>
        /// <typeparam name="TView">The type of the View to add. Constrained to <see cref="BindableObject"/></typeparam>
        /// <typeparam name="TViewModel">The type of the ViewModel to add. Constrained to 
        /// <see cref="INotifyPropertyChanged"/></typeparam>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
        /// <returns>A reference to this instance after the operation has completed.</returns>
        /// <remarks>Developers are still responsible for assigning the injected instance of <typeparamref name="TViewModel" /> 
        /// to the BindingContext property of <typeparamref name="TView" />.</remarks>
        /*public*/
        static IServiceCollection AddSingleton<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TViewModel>(this IServiceCollection services)
             where TView : BindableObject
             where TViewModel : class, INotifyPropertyChanged
        {
            return services
                .AddSingleton<TViewModel>()
                .AddSingleton<TView>();
        }

        /// <summary>
        /// Adds a <see cref="BindableObject"/> of the type specified in <typeparamref name="TView"/> and a ViewModel
        /// of the type specified in <typeparamref name="TViewModel"/> to the specified
        /// <see cref="IServiceCollection"/> with <see cref="ServiceLifetime.Transient"/> lifetime.
        /// </summary>
        /// <typeparam name="TView">The type of the View to add. Constrained to <see cref="BindableObject"/></typeparam>
        /// <typeparam name="TViewModel">The type of the ViewModel to add. Constrained to 
        /// <see cref="INotifyPropertyChanged"/></typeparam>
        /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
        /// <returns>A reference to this instance after the operation has completed.</returns>
        /// <remarks>Developers are still responsible for assigning the injected instance of 
        /// <typeparamref name="TViewModel" />
        /// to the BindingContext property of <typeparamref name="TView" />.</remarks>
        public static IServiceCollection AddTransient<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TViewModel>(this IServiceCollection services)
            where TView : BindableObject
            where TViewModel : class, INotifyPropertyChanged
        {
            return services
                .AddTransient<TViewModel>()
                .AddTransient<TView>();
        }

        #endregion
        #region Methods

        /// <summary>
        /// Adds a <see cref="NavigableElement"/> of the type specified in <typeparamref name="TView"/> and a ViewModel
        /// of the type specified in <typeparamref name="TViewModel"/> to the specified
        /// <see cref="IServiceCollection"/> with <see cref="ServiceLifetime.Transient"/> lifetime
        /// and registers a MAUI Shell route in <see cref="Routing"/> using the value of 
        /// <paramref name="route"/> as the route.
        /// </summary>
        /// <typeparam name="TView">.</typeparam>
        /// <typeparam name="TViewModel">.</typeparam>
        /// <param name="services">The services<see cref="IServiceCollection"/>.</param>
        /// <param name="route">The services<see cref="string"/>.</param>
        /// <param name="factory">The factory<see cref="RouteFactory"/>.</param>
        /// <returns>The <see cref="IServiceCollection"/>.</returns>
        public static IServiceCollection AddTransientWithShellRoute<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TViewModel>(this IServiceCollection services, string? route = null, RouteFactory? factory = null)
            where TView : NavigableElement
            where TViewModel : class, INotifyPropertyChanged
        {
            RegisterShellRoute<TView>(route ?? typeof(TView).Name, factory);
            return services.AddTransient<TView, TViewModel>();
        }

        /// <summary>
        /// Adds a <see cref="NavigableElement"/> of the type specified in <typeparamref name="TView"/> and a ViewModel
        /// of the type specified in <typeparamref name="TViewModel"/> to the specified
        /// <see cref="IServiceCollection"/> with <see cref="ServiceLifetime.Singleton"/> lifetime
        /// and registers a MAUI Shell route in <see cref="Routing"/> using the value of 
        /// <paramref name="route"/> as the route.
        /// </summary>
        /// <typeparam name="TView"/>
        /// <typeparam name="TViewModel"/>
        /// <param name="services">The services.</param>
        /// <param name="route">The route.</param>
        /// <param name="factory">The factory.</param>
        /// <returns>An IServiceCollection</returns>
        public static IServiceCollection AddSingletonWithShellRoute<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TViewModel>(this IServiceCollection services, string? route = null, RouteFactory? factory = null)
            where TView : NavigableElement
            where TViewModel : class, INotifyPropertyChanged
        {
            RegisterShellRoute<TView>(route ?? typeof(TView).Name, factory);
            return services.AddSingleton<TView, TViewModel>();
        }

        /// <summary>
        /// Registers routes in <see cref="Routing"/> for Views registered using WithShellRouting methods.
        /// If there is no parameter for the route passed in, we assume the route is the name of the TView
        /// from the Type parameter <see cref="NavigableElement"/>.
        /// </summary>
        /// <typeparam name="TView"/>
        /// <param name="route">The route.</param>
        /// <param name="factory">The factory.</param>
        public static void RegisterShellRoute<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView>(string? route = default, RouteFactory? factory = null)
            where TView : NavigableElement
        {
            route ??= typeof(TView).Name;

            if (factory is null)
            {
                Routing.RegisterRoute(route, typeof(TView));
            }
            else
            {
                Routing.RegisterRoute(route, factory);
            }
        }

        #endregion
    }
}
