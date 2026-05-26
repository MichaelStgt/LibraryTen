// <copyright file="TouchBehavior.android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

using Android.Content;
using Android.OS;
using Android.Views;
using Android.Views.Accessibility;
using LibraryTen.Core;
using LibraryTen.Extensions;
using static System.OperatingSystem;
using AView = Android.Views.View;
using MColor = Microsoft.Maui.Graphics.Color;
using Trace = System.Diagnostics.Trace;

namespace LibraryTen.Behaviors;

public partial class TouchBehavior
{
    static readonly MColor defaultNativeAnimationColor = MColor.FromRgba(128, 128, 128, 64);

    bool isHoverSupported;
    float startX;
    float startY;
    AView? view;
    ViewGroup? viewGroup;

    AccessibilityManager? accessibilityManager;
    AccessibilityListener? accessibilityListener;

    bool IsAccessibilityMode => this.accessibilityManager is not null
        && this.accessibilityManager.IsEnabled
        && this.accessibilityManager.IsTouchExplorationEnabled;

    internal bool IsCanceled
    {
        get; set;
    }

    /// <summary>
    /// Attaches the behavior to the platform view.
    /// </summary>
    /// <param name="bindable">Maui Visual Element</param>
    /// <param name="platformView">Native View</param>
    protected override void OnAttachedTo(VisualElement bindable, AView platformView)
    {
        base.OnAttachedTo(bindable, platformView);

        this.Element = bindable;
        this.view = platformView;
        // Behr, Michael
        //  this.viewGroup = platformView.GetParentOfType<ViewGroup>();
        this.viewGroup = GetParentOfType<ViewGroup>(platformView);

        platformView.Touch += this.OnTouch;
        platformView.KeyPress += this.OnKeyPressed;
        this.UpdateClickHandler();
        this.accessibilityManager = platformView.Context?.GetSystemService(Context.AccessibilityService) as AccessibilityManager;

        if (this.accessibilityManager is not null)
        {
            this.accessibilityListener = new AccessibilityListener(this);
            this.accessibilityManager.AddAccessibilityStateChangeListener(this.accessibilityListener);
            this.accessibilityManager.AddTouchExplorationStateChangeListener(this.accessibilityListener);
        }

        if (!IsAndroidVersionAtLeast((int)BuildVersionCodes.Lollipop))
        {
            return;
        }

        platformView.Clickable = true;
        platformView.LongClickable = true;
    }

    /// <summary>
    /// Detaches the behavior from the platform view.
    /// </summary>
    /// <param name="bindable">Maui Visual Element</param>
    /// <param name="platformView">Native View</param>
    protected override void OnDetachedFrom(VisualElement bindable, AView platformView)
    {
        base.OnDetachedFrom(bindable, platformView);

        this.view = platformView;

        try
        {
            if (this.accessibilityManager is not null && this.accessibilityListener is not null)
            {
                this.accessibilityManager.RemoveAccessibilityStateChangeListener(this.accessibilityListener);
                this.accessibilityManager.RemoveTouchExplorationStateChangeListener(this.accessibilityListener);
                this.accessibilityListener.Dispose();
                this.accessibilityManager = null;
                this.accessibilityListener = null;
            }

            if (this.view is not null)
            {
                this.view.Touch -= this.OnTouch;
                this.view.Click -= this.OnClick;
                this.view.KeyPress -= this.OnKeyPressed;
            }

            this.Element = null;
        }
        catch (ObjectDisposedException)
        {
            // Suppress exception
            Trace.WriteLine("TouchBehavior is already disposed.");
        }

        this.isHoverSupported = false;
    }

    void UpdateClickHandler()
    {
        if (this.view is null || !this.view.IsAlive())
        // if (this.view is null || !IsAlive(this.view))
        {
            return;
        }

        this.view.Click -= this.OnClick;
        if (this.IsAccessibilityMode || (this.IsEnabled && (this.Element?.IsEnabled ?? false)))
        {
            this.view.Click += this.OnClick;
            return;
        }
    }

    void OnKeyPressed(object? sender, AView.KeyEventArgs e)
    {
        if (e.KeyCode == Keycode.Space && e.Event?.Action == KeyEventActions.Up)
        {
            this.IsCanceled = false;
            this.HandleTouchEnded(TouchStatus.Completed);
        }

        // This ensures that native focus navigation and keyboard input flow are preserved
        e.Handled = false;
    }

    void OnClick(object? sender, EventArgs args)
    {
        if (!this.IsEnabled)
        {
            return;
        }

        if (!this.IsAccessibilityMode)
        {
            return;
        }

        this.IsCanceled = false;
        this.HandleTouchEnded(TouchStatus.Completed);
    }

    void HandleTouchEnded(TouchStatus status)
    {
        if (this.IsCanceled)
        {
            return;
        }

        this.IsCanceled = true;
        if (this.DisallowTouchThreshold > 0)
        {
            this.viewGroup?.Parent?.RequestDisallowInterceptTouchEvent(false);
        }

        this.HandleTouch(status);

        this.HandleUserInteraction(TouchInteractionStatus.Completed);
    }


    void OnTouch(object? sender, AView.TouchEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(sender);

        e.Handled = false;

        if (!this.IsEnabled || this.IsAccessibilityMode)
        {
            return;
        }

        switch (e.Event?.ActionMasked)
        {
            case MotionEventActions.Down:
                this.OnTouchDown(e);
                break;
            case MotionEventActions.Up:
                this.OnTouchUp();
                break;
            case MotionEventActions.Cancel:
                this.OnTouchCancel();
                break;
            case MotionEventActions.Move:
                this.OnTouchMove((AView)sender, e);
                break;
            case MotionEventActions.HoverEnter:
                this.OnHoverEnter();
                break;
            case MotionEventActions.HoverExit:
                this.OnHoverExit();
                break;
        }
    }

    void OnTouchDown(AView.TouchEventArgs touchEventArgs)
    {
        ArgumentNullException.ThrowIfNull(touchEventArgs.Event);

        this.IsCanceled = false;

        this.startX = touchEventArgs.Event.GetX();
        this.startY = touchEventArgs.Event.GetY();

        this.HandleUserInteraction(TouchInteractionStatus.Started);
        this.HandleTouch(TouchStatus.Started);

        if (this.DisallowTouchThreshold > 0)
        {
            this.viewGroup?.Parent?.RequestDisallowInterceptTouchEvent(true);
        }
    }

    void OnTouchUp()
        => this.HandleTouchEnded(this.CurrentTouchStatus is TouchStatus.Started ? TouchStatus.Completed : TouchStatus.Canceled);

    void OnTouchCancel()
        => this.HandleTouchEnded(TouchStatus.Canceled);

    void OnTouchMove(AView view, AView.TouchEventArgs touchEventArgs)
    {
        if (this.IsCanceled || touchEventArgs.Event is null)
        {
            return;
        }

        var diffX = Math.Abs(touchEventArgs.Event.GetX() - this.startX) / this.view?.Context?.Resources?.DisplayMetrics?.Density ?? throw new InvalidOperationException("Context cannot be null");
        var diffY = Math.Abs(touchEventArgs.Event.GetY() - this.startY) / this.view?.Context?.Resources?.DisplayMetrics?.Density ?? throw new InvalidOperationException("Context cannot be null");
        var maxDiff = Math.Max(diffX, diffY);

        var disallowTouchThreshold = this.DisallowTouchThreshold;
        if (disallowTouchThreshold > 0 && maxDiff > disallowTouchThreshold)
        {
            this.HandleTouchEnded(TouchStatus.Canceled);
            return;
        }

        var screenPointerCoords = new Point(view.Left + touchEventArgs.Event.GetX(), view.Top + touchEventArgs.Event.GetY());
        var viewRect = new Rect(view.Left, view.Top, view.Right - view.Left, view.Bottom - view.Top);
        var status = viewRect.Contains(screenPointerCoords) ? TouchStatus.Started : TouchStatus.Canceled;

        if (this.isHoverSupported && ((status is TouchStatus.Canceled && this.CurrentHoverStatus is HoverStatus.Entered)
            || (status is TouchStatus.Started && this.CurrentHoverStatus is HoverStatus.Exited)))
        {
            this.HandleHover(status is TouchStatus.Started ? HoverStatus.Entered : HoverStatus.Exited);
        }

        if (this.CurrentTouchStatus != status)
        {
            this.HandleTouch(status);
        }
    }

    void OnHoverEnter()
    {
        this.isHoverSupported = true;
        this.HandleHover(HoverStatus.Entered);
    }

    void OnHoverExit()
    {
        this.isHoverSupported = true;
        this.HandleHover(HoverStatus.Exited);
    }

    partial void PlatformDispose()
    {
        this.view?.Dispose();
        this.view = null;

        this.viewGroup?.Dispose();
        this.viewGroup = null;

        this.accessibilityListener?.Dispose();
        this.accessibilityListener = null;

        this.accessibilityManager?.Dispose();
        this.accessibilityManager = null;
    }

    sealed class AccessibilityListener : Java.Lang.Object,
        AccessibilityManager.IAccessibilityStateChangeListener,
        AccessibilityManager.ITouchExplorationStateChangeListener
    {
        readonly WeakReference<TouchBehavior?> platformTouchBehaviorReference;

        internal AccessibilityListener(TouchBehavior platformTouchBehavior)
        {
            this.platformTouchBehaviorReference = new(platformTouchBehavior);
        }

        public void OnAccessibilityStateChanged(bool enabled)
        {
            if (this.platformTouchBehaviorReference.TryGetTarget(out var platformTouchBehavior))
            {
                platformTouchBehavior.UpdateClickHandler();
            }
        }

        public void OnTouchExplorationStateChanged(bool enabled)
        {
            if (this.platformTouchBehaviorReference.TryGetTarget(out var platformTouchBehavior))
            {
                platformTouchBehavior.UpdateClickHandler();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.platformTouchBehaviorReference.SetTarget(null);
            }

            base.Dispose(disposing);
        }
    }

    // Behr, Michael: Check, why this class and Method is not available in MAUI
    // Helper method to find the first parent of a given type in the view hierarchy
    static T? GetParentOfType<T>(AView view) where T : class
    {
        // throw new NotImplementedException("This is not yet tested on Android. Check if it works");
        IViewParent? parent = view.Parent;
        while (parent != null)
        {
            if (parent is T tParent)
            {
                return tParent;
            }

            if (parent is AView v)
            {
                parent = v.Parent;
            }
            else
            {
                break;
            }
        }
        return null;
    }

    // Behr, Michael: Check, why this class and Method is not available in MAUI
    // Add this extension method to the file (or to a suitable static class in your project)
    static bool IsAlive(Java.Lang.Object? obj)
    {
        if (obj == null)
        {
            return false;
        }

        return obj.Handle != IntPtr.Zero;
    }

}

