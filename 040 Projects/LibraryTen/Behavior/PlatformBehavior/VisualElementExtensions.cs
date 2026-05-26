// <copyright file="VisualElementExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions;

static class VisualElementExtensions
{
    public static void AbortAnimations(this VisualElement element, params ReadOnlySpan<string> otherAnimationNames)
    {
        ArgumentNullException.ThrowIfNull(element);

        element.CancelAnimations();
        element.AbortAnimation(nameof(ColorAnimationExtensions.BackgroundColorTo));

        foreach (var name in otherAnimationNames)
        {
            element.AbortAnimation(name);
        }
    }
}