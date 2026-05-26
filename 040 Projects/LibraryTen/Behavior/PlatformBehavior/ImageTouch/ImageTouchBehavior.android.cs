// <copyright file="ImageTouchBehavior.android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

using AView = Android.Views.View;
using IImage = Microsoft.Maui.IImage;

namespace LibraryTen.Behaviors;

public partial class ImageTouchBehavior
{
    /// <inheritdoc/>
    protected override void OnAttachedTo(VisualElement bindable, AView platformView)
    {
        if (bindable is not IImage)
        {
            throw new InvalidOperationException($"{nameof(ImageTouchBehavior)} can only be attached to an {nameof(IImage)}");
        }

        base.OnAttachedTo(bindable, platformView);
    }
}