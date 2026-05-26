// <copyright file="BaseBehavior.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using System.ComponentModel;

/// <summary>
/// Abstract class for our behaviors to inherit.
/// </summary>
/// <typeparam name="TView">The <see cref="VisualElement"/> that the behavior can be applied to</typeparam>
public abstract class BaseBehavior<TView>
    : Behavior<TView>, IBehavior<TView>
        where TView : VisualElement
{
    /// <summary>
    /// View used by the Behavior
    /// </summary>
    protected TView? View
    {
        get; private set;
    }

    TView? IBehavior<TView>.View
    {
        get => this.View;
        set => this.View = value;
    }

    /// <summary>
    /// Virtual method that executes when a property on the View has changed
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected virtual void OnViewPropertyChanged(TView sender, PropertyChangedEventArgs e)
    {
    }

    /// <inheritdoc/>
    protected override void OnAttachedTo(TView bindable)
    {
        base.OnAttachedTo(bindable);

        ((IBehavior<TView>)this).InitializeBehavior(bindable);
    }

    /// <inheritdoc/>
    protected override void OnDetachingFrom(TView bindable)
    {
        base.OnDetachingFrom(bindable);

        ((IBehavior<TView>)this).UninitializeBehavior(bindable);
    }

    void IBehavior<TView>.OnViewPropertyChanged(TView sender, PropertyChangedEventArgs e) => this.OnViewPropertyChanged(sender, e);
}