// <copyright file="IBehavior.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>


namespace LibraryTen.Behaviors;

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using LibraryTen.Core;

/// <summary>
/// A common interface to be used across <see cref="BaseBehavior{TView}"/> and <see cref="BasePlatformBehavior{TView,TPlatformView}"/>
/// </summary>
public interface IBehavior<TView> where TView : Element
{
    /// <summary>
    /// View used by the Behavior
    /// </summary>
    protected TView? View
    {
        get; set;
    }

    [MemberNotNull(nameof(View))]
    internal void InitializeBehavior(TView bindable)
    {
        this.View = bindable;
        bindable.PropertyChanged += this.OnViewPropertyChanged;
    }

    internal void UninitializeBehavior(TView bindable)
    {
        bindable.PropertyChanged -= this.OnViewPropertyChanged;
        this.View = null;
    }

    /// <summary>
    /// Executes when <see cref="BindableObject.OnPropertyChanged"/> fires
    /// </summary>
    /// <param name="sender"><see cref="Behavior"/></param>
    /// <param name="e"><see cref="PropertyChangedEventArgs"/> </param>
    /// <exception cref="ArgumentException">Throws when <paramref name="sender"/> is not of type <typeparamref name="TView"/></exception>
    protected void OnViewPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not TView view)
        {
            throw new ArgumentException($"Behavior can only be attached to {typeof(TView)}");
        }

        try
        {
            this.OnViewPropertyChanged(view, e);
        }
        // catch (Exception ex) when (Options.ShouldSuppressExceptionsInBehaviors)
        catch (Exception ex) when (Options.ShouldSuppressExceptionsInBehaviors)
        {
            Trace.TraceInformation("{0}", ex);
        }
    }

    /// <summary>
    /// Virtual method that executes when a property on the View has changed
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void OnViewPropertyChanged(TView sender, PropertyChangedEventArgs e);
}