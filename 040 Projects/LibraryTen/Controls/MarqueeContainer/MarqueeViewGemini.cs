namespace LibraryTen.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.Maui.Controls;
    using Microsoft.Maui.Layouts;
    public class MarqueeViewGemini : ContentView
    {
        private CancellationTokenSource? _animationCancellation;
        private readonly Grid _animationContainer;

        public static readonly BindableProperty IsRunningProperty =
            BindableProperty.Create(nameof(IsRunning), typeof(bool), typeof(MarqueeViewGemini), false, propertyChanged: OnIsRunningChanged);

        public bool IsRunning
        {
            get => (bool)GetValue(IsRunningProperty);
            set => SetValue(IsRunningProperty, value);
        }

        public MarqueeViewGemini()
        {
            // Clipping is essential to hide the content when it moves outside the bounds
            this.IsClippedToBounds = true;

            // Internal container to hold the dynamic Content
            _animationContainer = new Grid
            {
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Fill
            };

            // We use a Grid as the base internal content
            base.Content = _animationContainer;
        }

        // Since we are a ContentView, we intercept the Content set by the user
        // and place it inside our internal animation container.
        protected override void OnChildAdded(Element child)
        {
            if (child == _animationContainer)
            {
                base.OnChildAdded(child);
                return;
            }

            // Move the added child into the animation container
            if (child is View view)
            {
                this.Content = null; // Clear the direct content
                _animationContainer.Children.Clear();
                _animationContainer.Children.Add(view);
            }
        }

        private static void OnIsRunningChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (MarqueeViewGemini)bindable;
            bool isRunning = (bool)newValue;

            if (isRunning)
                control.StartAnimation();
            else
                control.StopAnimation();
        }

        private async void StartAnimation()
        {
            StopAnimation();
            _animationCancellation = new CancellationTokenSource();
            var token = _animationCancellation.Token;

            try
            {
                // Initial wait to ensure the layout has calculated its size
                if (this.Width <= 0 || _animationContainer.Width <= 0)
                    await Task.Delay(100, token);

                while (!token.IsCancellationRequested && IsRunning)
                {
                    double viewWidth = this.Width;
                    double contentWidth = _animationContainer.Width;

                    // 1. Reset: Move to the starting position (completely hidden on the right)
                    _animationContainer.TranslationX = viewWidth;

                    // 2. Destination: Move to the left until completely hidden
                    double destination = -contentWidth;

                    // 3. Speed: 10ms per pixel is a decent default. 
                    // Total distance = Current Width + Content Width
                    uint duration = (uint)((viewWidth + contentWidth) * 10);

                    await _animationContainer.TranslateTo(destination, 0, duration, Easing.Linear);

                    // Small pause before repeating
                    await Task.Delay(50, token);
                }
            }
            catch (TaskCanceledException) { /* Clean exit */ }
        }

        private void StopAnimation()
        {
            _animationCancellation?.Cancel();
            _animationContainer.CancelAnimations();
            _animationContainer.TranslationX = 0;
        }
    }
}