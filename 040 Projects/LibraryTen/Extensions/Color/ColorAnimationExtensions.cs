// <copyright file="ColorAnimationExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using Microsoft.Maui.Graphics;

    /// <summary>
    /// Extension methods for <see cref="Microsoft.Maui.Graphics.Color"/> animations.
    /// </summary>
    public static partial class ColorAnimationExtensions
    {
        #region Methods

        /// <summary>
        /// The BackgroundColorTo.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <param name="color">The color<see cref="Color"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation? BackgroundColorTo(this VisualElement element, Color color)
        {
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(color);

            element.BackgroundColor ??= Colors.Transparent;

            var animationCompletionSource = new TaskCompletionSource<bool>();

            try
            {
                var animation = new Animation
                {
                    { 0, 1, element.GetRedTransformAnimation(color.Red) },
                    { 0, 1, element.GetGreenTransformAnimation(color.Green) },
                    { 0, 1, element.GetBlueTransformAnimation(color.Blue) },
                    { 0, 1, element.GetAlphaTransformAnimation(color.Alpha) },
                };

                return animation;
            }
            catch (ArgumentException aex)
            {
                //When creating an Animation too early in the lifecycle of the Page, i.e., in the OnAppearing method,
                //the Page might not have an 'IAnimationManager' yet, resulting in an ArgumentException.
                System.Diagnostics.Trace.WriteLine($"{aex.GetType().Name} thrown in {typeof(ColorAnimationExtensions).FullName}: {aex.Message}");
                animationCompletionSource.SetResult(false);
            }

            return null;
        }

        /// <summary>
        /// Animates the Color of a VisualElement to the given color.
        /// </summary>
        /// <param name="element">.</param>
        /// <param name="color">The target color to animate the VisualElement's Color to.</param>
        /// <param name="rate">The time, in milliseconds, between the frames of the animation.</param>
        /// <param name="length">The duration, in milliseconds, of the animation.</param>
        /// <param name="easing">The easing function to be used in the animation.</param>
        /// <param name="token"><see cref="CancellationToken"/>.</param>
        /// <returns>Value indicating if the animation completed successfully or not.</returns>
        public static Task<bool> BackgroundColorTo(this VisualElement element, Color color, uint rate = 16u, uint length = 250u, Easing? easing = null, CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(element);
            ArgumentNullException.ThrowIfNull(color);

            // Although Color is defined as not-nullable, it CAN be null
            // If null => set it to Transparent as Animation will crash on null Color
            element.BackgroundColor ??= Colors.Transparent;

            var animationCompletionSource = new TaskCompletionSource<bool>();

            try
            {
                new Animation
                {
                    { 0, 1, element.GetRedTransformAnimation(color.Red) },
                    { 0, 1, element.GetGreenTransformAnimation(color.Green) },
                    { 0, 1, element.GetBlueTransformAnimation(color.Blue) },
                    { 0, 1, element.GetAlphaTransformAnimation(color.Alpha) },
                }
                .Commit(element, nameof(BackgroundColorTo), rate, length, easing, (d, b) => animationCompletionSource.SetResult(true));
            }
            catch (ArgumentException aex)
            {
                //When creating an Animation too early in the lifecycle of the Page, i.e., in the OnAppearing method,
                //the Page might not have an 'IAnimationManager' yet, resulting in an ArgumentException.
                System.Diagnostics.Trace.WriteLine($"{aex.GetType().Name} thrown in {typeof(ColorAnimationExtensions).FullName}: {aex.Message}");
                animationCompletionSource.SetResult(false);
            }

            return animationCompletionSource.Task.WaitAsync(token);
        }

        /// <summary>
        /// The GetAlphaTransformAnimation.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <param name="targetAlpha">The targetAlpha<see cref="float"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation GetAlphaTransformAnimation(this VisualElement element, float targetAlpha)
        {
            return new Animation(
                delegate (double v)
                {
                    element.BackgroundColor = element.BackgroundColor.WithAlpha((float)v);
                },
                element.BackgroundColor.Alpha, targetAlpha);
        }

        /// <summary>
        /// The GetBlueTransformAnimation.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <param name="targetBlue">The targetBlue<see cref="float"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation GetBlueTransformAnimation(this VisualElement element, float targetBlue)
        {
            return new Animation(
                delegate (double v)
                {
                    element.BackgroundColor = element.BackgroundColor.ChangeBlue(v);
                },
                element.BackgroundColor.Blue, targetBlue);
        }

        /// <summary>
        /// The GetGreenTransformAnimation.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <param name="targetGreen">The targetGreen<see cref="float"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation GetGreenTransformAnimation(this VisualElement element, float targetGreen)
        {
            return new Animation(
                delegate (double v)
                {
                    element.BackgroundColor = element.BackgroundColor.ChangeGreen(v);
                },
                element.BackgroundColor.Green, targetGreen);
        }

        /// <summary>
        /// The GetRainbowColorsAnimation.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation GetRainbowColorsAnimation(this VisualElement element)
        {
            var rainbow =
                new Animation(
                    v => element.BackgroundColor = Color.FromHsla(v, 1, 0.5),
                    start: 0,
                    end: 1);

            return rainbow;
        }

        /// <summary>
        /// The GetRedTransformAnimation.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <param name="targetRed">The targetRed<see cref="float"/>.</param>
        /// <returns>The <see cref="Animation"/>.</returns>
        public static Animation GetRedTransformAnimation(this VisualElement element, float targetRed)
        {
            return new Animation(
                delegate (double v)
                {
                    element.BackgroundColor = element.BackgroundColor.ChangeRed(v);
                },
                element.BackgroundColor.Red, targetRed);
        }

        #endregion
    }
}
