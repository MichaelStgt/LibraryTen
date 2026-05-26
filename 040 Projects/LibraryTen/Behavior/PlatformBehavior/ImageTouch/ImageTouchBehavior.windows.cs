namespace LibraryTen.Behaviors;

using Microsoft.UI.Xaml;
using IImage = Microsoft.Maui.IImage;

public partial class ImageTouchBehavior
{
    /// <inheritdoc/>
    protected override void OnAttachedTo(VisualElement bindable, FrameworkElement platformView)
    {
        if (bindable is not IImage)
        {
            throw new InvalidOperationException($"{nameof(ImageTouchBehavior)} can only be attached to an {nameof(IImage)}");
        }

        base.OnAttachedTo(bindable, platformView);
    }
}