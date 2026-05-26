// <copyright file="TouchBehavior.methods.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using System.Diagnostics;
using LibraryTen.Core;

public partial class TouchBehavior : IDisposable
{
    bool isDisposed;

    /// <inheritdoc/>
    public void Dispose()
    {
        this.Dispose(true);
        GC.SuppressFinalize(this);
    }

    internal void RaiseTouchGestureCompleted()
    {
        var element = this.Element;
        if (element is null)
        {
            return;
        }

        var parameter = this.CommandParameter;

        if (this.Command?.CanExecute(parameter) is true)
        {
            this.Command.Execute(parameter);
        }

        this.weakEventManager.HandleEvent(element, new TouchGestureCompletedEventArgs(parameter), nameof(TouchGestureCompleted));
    }

    internal void RaiseLongPressCompleted()
    {
        var element = this.Element;

        if (element is null)
        {
            return;
        }

        var parameter = this.LongPressCommandParameter;

        if (this.LongPressCommand?.CanExecute(parameter) is true)
        {
            this.LongPressCommand.Execute(parameter);
        }

        this.weakEventManager.HandleEvent(element, new LongPressCompletedEventArgs(parameter), nameof(LongPressCompleted));
    }

    internal async Task ForceUpdateState(CancellationToken token, bool animated = true)
    {
        if (this.Element is null)
        {
            return;
        }

        try
        {
            await this.gestureManager.ChangeStateAsync(this, animated, token);
        }
        catch (TaskCanceledException ex)
        {
            Trace.TraceInformation("{0}", ex);
        }
    }

    internal void HandleTouch(TouchStatus status)
    {
        ObjectDisposedException.ThrowIf(this.isDisposed, this);

        GestureManager.HandleTouch(this, status);
    }

    internal void HandleUserInteraction(TouchInteractionStatus interactionStatus)
    {
        ObjectDisposedException.ThrowIf(this.isDisposed, this);

        GestureManager.HandleUserInteraction(this, interactionStatus);
    }

    internal void HandleHover(HoverStatus status)
    {
        ObjectDisposedException.ThrowIf(this.isDisposed, this);

        GestureManager.HandleHover(this, status);
    }

    /// <summary>
    /// Dispose the object.
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (this.isDisposed)
        {
            return;
        }

        if (disposing)
        {
            // free managed resources
            this.gestureManager.Dispose();
            this.PlatformDispose();
        }

        this.isDisposed = true;
    }

    //static async void RaiseCurrentTouchStateChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var touchBehavior = (TouchBehavior)bindable;

    //    await Task.WhenAll(touchBehavior.ForceUpdateState(CancellationToken.None), touchBehavior.HandleLongPress(CancellationToken.None));
    //    touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchStateChangedEventArgs(touchBehavior.CurrentTouchState), nameof(CurrentTouchStateChanged));
    //}

    //static void RaiseInteractionStatusChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var touchBehavior = (TouchBehavior)bindable;
    //    touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchInteractionStatusChangedEventArgs(touchBehavior.CurrentInteractionStatus), nameof(InteractionStatusChanged));
    //}

    //static void RaiseCurrentTouchStatusChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var touchBehavior = (TouchBehavior)bindable;
    //    touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchStatusChangedEventArgs(touchBehavior.CurrentTouchStatus), nameof(CurrentTouchStatusChanged));
    //}

    //static async void RaiseHoverStateChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var touchBehavior = (TouchBehavior)bindable;

    //    await touchBehavior.ForceUpdateState(CancellationToken.None);
    //    touchBehavior.weakEventManager.HandleEvent(touchBehavior, new HoverStateChangedEventArgs(touchBehavior.CurrentHoverState), nameof(HoverStateChanged));
    //}

    //static void RaiseHoverStatusChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var touchBehavior = (TouchBehavior)bindable;

    //    touchBehavior.weakEventManager.HandleEvent(touchBehavior, new HoverStatusChangedEventArgs(touchBehavior.CurrentHoverStatus), nameof(HoverStatusChanged));
    //}

    //static void HandleDefaultOpacityChanging(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var defaultOpacity = (double)newValue;
    //    switch (defaultOpacity)
    //    {
    //        case < 0:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(DefaultOpacity)} must be greater than 0");
    //        case > 1:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(DefaultOpacity)} must be less than 1");
    //    }
    //}

    //static void HandleHoveredOpacityChanging(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var hoveredOpacity = (double)newValue;
    //    switch (hoveredOpacity)
    //    {
    //        case < 0:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(HoveredOpacity)} must be greater than 0");
    //        case > 1:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(HoveredOpacity)} must be less than 1");
    //    }
    //}

    //static void HandlePressedOpacityChanging(BindableObject bindable, object oldValue, object newValue)
    //{
    //    var pressedOpacity = (double)newValue;
    //    switch (pressedOpacity)
    //    {
    //        case < 0:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(PressedOpacity)} must be greater than 0");
    //        case > 1:
    //            throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(PressedOpacity)} must be less than 1");
    //    }
    //}

    async Task HandleLongPress(CancellationToken token)
    {
        if (this.Element is null)
        {
            return;
        }

        await this.gestureManager.HandleLongPress(this, token);
    }

    void SetChildrenInputTransparent(bool shouldSetTransparent)
    {
        switch (this.Element)
        {
            case Layout layout:
                this.SetChildrenInputTransparent(shouldSetTransparent, layout);
                return;
            case IContentView { Content: Layout contentLayout }:
                this.SetChildrenInputTransparent(shouldSetTransparent, contentLayout);
                break;
        }
    }

    void SetChildrenInputTransparent(bool shouldSetTransparent, Layout layout)
    {
        layout.ChildAdded -= this.OnLayoutChildAdded;

        if (!shouldSetTransparent)
        {
            return;
        }

        layout.InputTransparent = false;
        foreach (var view in layout.Children)
        {
            this.OnLayoutChildAdded(layout, new ElementEventArgs((View)view));
        }

        layout.ChildAdded += this.OnLayoutChildAdded;
    }

    void OnLayoutChildAdded(object? sender, ElementEventArgs e)
    {
        if (e.Element is not View view)
        {
            return;
        }

        if (!this.ShouldMakeChildrenInputTransparent)
        {
            view.InputTransparent = false;
            return;
        }

        view.InputTransparent = this.IsEnabled;
    }

    partial void PlatformDispose();
}