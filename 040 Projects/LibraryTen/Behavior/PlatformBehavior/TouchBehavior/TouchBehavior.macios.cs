namespace LibraryTen.Behaviors;

using CoreGraphics;
using Foundation;
using LibraryTen.Core;
using UIKit;

public partial class TouchBehavior
{
    UIGestureRecognizer? touchGesture;
    UIGestureRecognizer? hoverGesture;

    /// <summary>
    /// Attaches the behavior to the platform view.
    /// </summary>
    /// <param name="bindable">Maui Visual Element</param>
    /// <param name="platformView">Native View</param>
    protected override void OnAttachedTo(VisualElement bindable, UIView platformView)
    {
        base.OnAttachedTo(bindable, platformView);

        this.Element = bindable;

        this.touchGesture = new TouchUITapGestureRecognizer(this);

        platformView.AddGestureRecognizer(this.touchGesture);

        if (OperatingSystem.IsIOSVersionAtLeast(13))
        {
            this.hoverGesture = new UIHoverGestureRecognizer(this.OnHover);
            platformView.AddGestureRecognizer(this.hoverGesture);
        }

        platformView.UserInteractionEnabled = true;
    }

    /// <summary>
    /// Detaches the behavior from the platform view.
    /// </summary>
    /// <param name="bindable">Maui Visual Element</param>
    /// <param name="platformView">Native View</param>
    protected override void OnDetachedFrom(VisualElement bindable, UIView platformView)
    {
        base.OnDetachedFrom(bindable, platformView);

        if (this.touchGesture is not null)
        {
            platformView.RemoveGestureRecognizer(this.touchGesture);
            this.touchGesture?.Dispose();
            this.touchGesture = null;
        }

        if (this.hoverGesture is not null)
        {
            platformView.RemoveGestureRecognizer(this.hoverGesture);
            this.hoverGesture?.Dispose();
            this.hoverGesture = null;
        }

        this.Element = null;
    }

    void OnHover()
    {
        if (!this.IsEnabled)
        {
            return;
        }

        switch (this.hoverGesture?.State)
        {
            case UIGestureRecognizerState.Began:
            case UIGestureRecognizerState.Changed:
                this.HandleHover(HoverStatus.Entered);
                break;
            case UIGestureRecognizerState.Ended:
                this.HandleHover(HoverStatus.Exited);
                break;
        }
    }

    partial void PlatformDispose()
    {
        this.touchGesture?.Dispose();
        this.touchGesture = null;

        this.hoverGesture?.Dispose();
        this.hoverGesture = null;
    }

    sealed class TouchUITapGestureRecognizer : UIGestureRecognizer
    {
        readonly TouchBehavior behavior;

        CGPoint? startPoint;

        bool isCanceled;

        public TouchUITapGestureRecognizer(TouchBehavior behavior)
        {
            this.behavior = behavior;
            this.CancelsTouchesInView = false;
            this.Delegate = new TouchUITapGestureRecognizerDelegate();
        }

        public override void TouchesBegan(NSSet touches, UIEvent evt)
        {
            base.TouchesBegan(touches, evt);

            if (!this.behavior.IsEnabled)
            {
                return;
            }

            this.isCanceled = false;
            this.startPoint = this.GetTouchPoint(touches);

            this.HandleTouch(TouchStatus.Started, TouchInteractionStatus.Started);
        }

        public override void TouchesEnded(NSSet touches, UIEvent evt)
        {
            base.TouchesEnded(touches, evt);

            if (!this.behavior.IsEnabled)
            {
                return;
            }

            this.HandleTouch(this.behavior.CurrentTouchStatus is TouchStatus.Started ? TouchStatus.Completed : TouchStatus.Canceled,
                TouchInteractionStatus.Completed);

            this.isCanceled = true;
        }

        public override void TouchesCancelled(NSSet touches, UIEvent evt)
        {
            base.TouchesCancelled(touches, evt);

            if (!this.behavior.IsEnabled)
            {
                return;
            }

            this.HandleTouch(TouchStatus.Canceled, TouchInteractionStatus.Completed);

            this.isCanceled = true;
        }

        public override void TouchesMoved(NSSet touches, UIEvent evt)
        {
            base.TouchesMoved(touches, evt);

            if (!this.behavior.IsEnabled)
            {
                return;
            }

            var disallowTouchThreshold = this.behavior.DisallowTouchThreshold;
            var point = this.GetTouchPoint(touches);
            if (point is not null && this.startPoint is not null && disallowTouchThreshold > 0)
            {
                var diffX = Math.Abs(point.Value.X - this.startPoint.Value.X);
                var diffY = Math.Abs(point.Value.Y - this.startPoint.Value.Y);
                var maxDiff = Math.Max(diffX, diffY);
                if (maxDiff > disallowTouchThreshold)
                {
                    this.HandleTouch(TouchStatus.Canceled, TouchInteractionStatus.Completed);
                    this.isCanceled = true;
                    return;
                }
            }

            var status = point is not null && this.View.Bounds.Contains(point.Value)
                ? TouchStatus.Started
                : TouchStatus.Canceled;

            if (this.behavior.CurrentTouchStatus != status)
            {
                this.HandleTouch(status);
            }

            if (status is TouchStatus.Canceled)
            {
                this.isCanceled = true;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Delegate.Dispose();
            }

            base.Dispose(disposing);
        }

        void HandleTouch(TouchStatus status, TouchInteractionStatus? interactionStatus = null)
        {
            if (this.isCanceled || !this.behavior.IsEnabled)
            {
                return;
            }

            if (interactionStatus is TouchInteractionStatus.Started)
            {
                this.behavior.HandleUserInteraction(TouchInteractionStatus.Started);
                interactionStatus = null;
            }

            this.behavior.HandleTouch(status);

            if (interactionStatus.HasValue)
            {
                this.behavior.HandleUserInteraction(interactionStatus.Value);
            }
        }

        CGPoint? GetTouchPoint(NSSet touches)
        {
            return (touches?.AnyObject as UITouch)?.LocationInView(this.View);
        }

        sealed class TouchUITapGestureRecognizerDelegate : UIGestureRecognizerDelegate
        {
            public override bool ShouldRecognizeSimultaneously(UIGestureRecognizer gestureRecognizer, UIGestureRecognizer otherGestureRecognizer)
            {
                if (gestureRecognizer is TouchUITapGestureRecognizer touchGesture && otherGestureRecognizer is UIPanGestureRecognizer &&
                    otherGestureRecognizer.State is UIGestureRecognizerState.Began)
                {
                    touchGesture.HandleTouch(TouchStatus.Canceled, TouchInteractionStatus.Completed);
                    touchGesture.isCanceled = true;
                }

                return true;
            }

            public override bool ShouldReceiveTouch(UIGestureRecognizer recognizer, UITouch touch)
            {
                if (recognizer.View.IsDescendantOfView(touch.View))
                {
                    return true;
                }

                return touch.View.IsDescendantOfView(recognizer.View) && (touch.View.GestureRecognizers is null || touch.View.GestureRecognizers.Length == 0);
            }
        }
    }
}