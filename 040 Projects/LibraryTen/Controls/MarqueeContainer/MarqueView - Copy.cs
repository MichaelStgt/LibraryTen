// <copyright file="MarqueView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    // using Microsoft.Maui.Controls;

    public partial class MarqueeView : ContentView
    {
        #region Fields

        private readonly ScrollView ContentContainer = new()
        {
            IsClippedToBounds = true,
            Orientation = ScrollOrientation.Horizontal,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
            VerticalScrollBarVisibility = ScrollBarVisibility.Never,
            // Ensure the ScrollView doesn't intercept touches if you want to click the content
            InputTransparent = true
        };

        #endregion

        #region Constructors

        public MarqueeView()
        {
            base.Content = this.ContentContainer;

            // Cleanup when the control is removed from the visual tree
            this.Unloaded += (s, e) =>
            {
                this.StopAnimation();
            };
        }

        #endregion

        #region Methods

        protected override void OnChildAdded(Element child)
        {
            if (child == this.ContentContainer)
            {
                base.OnChildAdded(child);
                return;
            }

            if (child is View view)
            {
                view.SizeChanged += (s, e) =>
                {
                    view.TranslationX = this.Width;
                };

                // Use Dispatcher to ensure the layout is ready before we move it
                this.Dispatcher.Dispatch(() =>
                {
                    this.ContentContainer.Content = view;
                    if (this.IsRunning)
                    {
                        this.StartAnimation();
                    }
                });
            }
        }

        protected override void OnHandlerChanging(HandlerChangingEventArgs args)
        {
            base.OnHandlerChanging(args);
            // If the handler is null, the control is being dismantled (App closing/Navigation)
            if (args.NewHandler == null)
            {
                this.StopAnimation();
            }
        }

        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            if (this.IsRunning && width > 0)
            {
                this.StartAnimation();
            }
        }

        private uint GetDuration(double contentWidth)
        {
            double totalDistance = this.Width + contentWidth;
            // Avoid division by zero if speed is accidentally set to 0
            var speed = this.Speed > 0 ? this.Speed : 100.0;
            return (uint)((totalDistance / speed) * 1000);
        }

        private void StartAnimation()
        {
            var view = this.ContentContainer.Content as View;
            if (view == null || this.Width <= 0)
            {
                return;
            }

            this.AbortAnimation("MarqueeAnimation");

            // The animation goes from the right edge (Width) to the left edge (-contentWidth)
            var animation = new Animation(v => view.TranslationX = v, this.Width, -view.Width);

            // We use the 'repeat' parameter (the last argument) to loop safely
            animation.Commit(
                owner: this,
                name: "MarqueeAnimation",
                rate: 16,
                length: this.GetDuration(view.Width),
                easing: Easing.Linear,
                finished: (v, c) => { /* Cleanup if needed */ },
                repeat: () => this.IsRunning // This is the key: it loops without recursion
            );
        }

        private void StopAnimation()
        {
            this.IsRunning = false;
            this.AbortAnimation("MarqueeAnimation");

            if (this.ContentContainer.Content is View view)
            {
                view.TranslationX = this.Width;
            }
        }

        #endregion
    }
}
