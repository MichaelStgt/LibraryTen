namespace LibraryTen.Behaviors;

using System.Diagnostics;
using LibraryTen.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;

public partial class TouchBehavior
{
    const string pointerDownAnimationKey = "PointerDownAnimation";

    const string pointerUpAnimationKey = "PointerUpAnimation";

    bool isPressed;

    bool isIntentionalCaptureLoss;

    Storyboard? pointerDownStoryboard;

    Storyboard? pointerUpStoryboard;

    /// <inheritdoc/>
    protected override void OnAttachedTo(VisualElement bindable, FrameworkElement platformView)
    {
        base.OnAttachedTo(bindable, platformView);

        this.Element = bindable;

        if (string.IsNullOrEmpty(platformView.Name))
        {
            platformView.Name = Guid.NewGuid().ToString();
        }

        if (platformView.Resources.ContainsKey(pointerDownAnimationKey))
        {
            this.pointerDownStoryboard = (Storyboard)platformView.Resources[pointerDownAnimationKey];
        }
        else
        {
            this.pointerDownStoryboard = new();
            var downThemeAnimation = new PointerDownThemeAnimation();

            Storyboard.SetTargetName(downThemeAnimation, platformView.Name);
            this.pointerDownStoryboard.Children.Add(downThemeAnimation);
            platformView.Resources.Add(new KeyValuePair<object, object>(pointerDownAnimationKey, this.pointerDownStoryboard));
        }

        if (platformView.Resources.ContainsKey(pointerUpAnimationKey))
        {
            this.pointerUpStoryboard = (Storyboard)platformView.Resources[pointerUpAnimationKey];
        }
        else
        {
            this.pointerUpStoryboard = new();
            var upThemeAnimation = new PointerUpThemeAnimation();

            Storyboard.SetTargetName(upThemeAnimation, platformView.Name);

            this.pointerUpStoryboard.Children.Add(upThemeAnimation);

            platformView.Resources.Add(new KeyValuePair<object, object>(pointerUpAnimationKey, this.pointerUpStoryboard));
        }

        platformView.PointerPressed += this.OnPointerPressed;
        platformView.PointerReleased += this.OnPointerReleased;
        platformView.PointerCanceled += this.OnPointerCanceled;
        platformView.PointerExited += this.OnPointerExited;
        platformView.PointerEntered += this.OnPointerEntered;
        platformView.PointerCaptureLost += this.OnPointerCaptureLost;
    }

    /// <inheritdoc/>
    protected override void OnDetachedFrom(VisualElement bindable, FrameworkElement platformView)
    {
        base.OnDetachedFrom(bindable, platformView);

        if (!this.IsEnabled)
        {
            return;
        }

        this.Element = null;

        platformView.PointerPressed -= this.OnPointerPressed;
        platformView.PointerReleased -= this.OnPointerReleased;
        platformView.PointerCanceled -= this.OnPointerCanceled;
        platformView.PointerExited -= this.OnPointerExited;
        platformView.PointerEntered -= this.OnPointerEntered;
        platformView.PointerCaptureLost -= this.OnPointerCaptureLost;

        this.isPressed = false;
    }

    void OnPointerEntered(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled)
        {
            return;
        }

        this.HandleHover(HoverStatus.Entered);

        if (this.isPressed)
        {
            this.HandleTouch(TouchStatus.Started);
        }
    }

    void OnPointerExited(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled)
        {
            return;
        }

        if (this.isPressed)
        {
            this.HandleTouch(TouchStatus.Canceled);
        }

        this.HandleHover(HoverStatus.Exited);
    }

    void OnPointerCanceled(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled)
        {
            return;
        }

        this.isPressed = false;

        this.HandleTouch(TouchStatus.Canceled);
        this.HandleUserInteraction(TouchInteractionStatus.Completed);
        this.HandleHover(HoverStatus.Exited);
    }

    void OnPointerCaptureLost(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled)
        {
            return;
        }

        if (this.isIntentionalCaptureLoss)
        {
            return;
        }

        this.isPressed = false;

        if (this.CurrentTouchStatus is not TouchStatus.Canceled)
        {
            this.HandleTouch(TouchStatus.Canceled);
        }

        this.HandleUserInteraction(TouchInteractionStatus.Completed);

        if (this.CurrentHoverStatus is not HoverStatus.Exited)
        {
            this.HandleHover(HoverStatus.Exited);
        }
    }

    void OnPointerReleased(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled)
        {
            return;
        }

        if (this.isPressed && (this.CurrentHoverStatus is HoverStatus.Entered))
        {
            this.HandleTouch(TouchStatus.Completed);
        }
        else if (this.CurrentHoverStatus is not HoverStatus.Exited)
        {
            this.HandleTouch(TouchStatus.Canceled);
        }

        this.HandleUserInteraction(TouchInteractionStatus.Completed);
        e.Handled = true;

        this.isPressed = false;
        this.isIntentionalCaptureLoss = true;
    }

    void OnPointerPressed(object? sender, PointerRoutedEventArgs e)
    {
        if (this.Element is null || !this.IsEnabled || sender is not FrameworkElement container)
        {
            return;
        }

        this.isPressed = true;
        container.CapturePointer(e.Pointer);

        this.HandleUserInteraction(TouchInteractionStatus.Started);
        this.HandleTouch(TouchStatus.Started);

        this.isIntentionalCaptureLoss = false;
        e.Handled = true;
    }
}