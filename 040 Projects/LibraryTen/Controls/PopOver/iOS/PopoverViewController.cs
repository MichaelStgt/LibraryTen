// <copyright file="PopoverViewController.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if IOS || MACCATALYST

namespace LibraryTen.Handler
{
    using System.Diagnostics.CodeAnalysis;
    using System.Runtime.InteropServices;
    using CoreAnimation;
    using CoreGraphics;
    using Foundation;
    using LibraryTen.Controls;
    using Microsoft.Maui.Platform;
    using UIKit;

    /// <summary>
    /// Defines the <see cref="PopoverViewController" />.
    /// </summary>
    public class PopoverViewController : UIViewController
    {
        #region Fields

        /// <summary>
        /// Defines the mauiContext.
        /// </summary>
        private readonly IMauiContext mauiContext;

        /// <summary>
        /// Defines the virtualContentWrapper.
        /// </summary>
        private Grid? virtualContentWrapper = null;

        /// <summary>
        /// Defines the virtualViewReference.
        /// </summary>
        private WeakReference<IPopover>? virtualViewReference;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PopoverViewController"/> class.
        /// </summary>
        /// <param name="mauiContext">The mauiContext<see cref="IMauiContext"/>.</param>
        [SuppressMessage("Style", "IDE0290:Use primary constructor", Justification = "<Pending>")]
        public PopoverViewController(IMauiContext mauiContext)
        {
            this.mauiContext = mauiContext ?? throw new ArgumentNullException(nameof(mauiContext));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the VirtualView.
        /// See https://github.com/dotnet/maui/pull/14108.
        /// </summary>
        public IPopover? VirtualView
        {
            get
            {
                return this.virtualViewReference is not null && this.virtualViewReference.TryGetTarget(out var v) ? v : null;
            }

            set
            {
                this.virtualViewReference = value is null ? null : new(value);
            }
        }

        /// <summary>
        /// Gets the ViewController.
        /// </summary>
        [MemberNotNull(nameof(ViewController))]
        internal UIViewController? ViewController
        {
            get
            {
                if (this.ViewController is null)
                {
                    var rootViewController = WindowStateManager.Default.GetCurrentUIViewController();
                    this.ViewController = rootViewController ?? throw new InvalidOperationException($"{nameof(this.ViewController)} cannot be null.");
                }

                return this.ViewController;
            }
            private set
#pragma warning disable CS8774 // Member must have a non-null value when exiting.
            {
                this.ViewController = value;
            }
#pragma warning restore CS8774 // Member must have a non-null value when exiting.
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CleanUp.
        /// </summary>
        public void CleanUp()
        {
            if (this.VirtualView is null)
            {
                return;
            }

            this.VirtualView = null;
            this.View?.ClearSubviews();
            if (this.PresentationController is UIPopoverPresentationController presentationController)
            {
                presentationController.Delegate = null;
            }
        }

        /// <summary>
        /// The InitializeView.
        /// </summary>
        /// <param name="virtualView">The virtualView<see cref="IPopover"/>.</param>
        /// <param name="anchor">The anchor<see cref="IElement"/>.</param>
        [MemberNotNull(nameof(ViewController))]
        public void InitializeView(in IPopover virtualView, in IElement anchor)
        {
            this.UpdateVirtualContentWrapper(virtualView);

            // Ensure ViewController is set before using it
            if (this.ViewController is null)
            {
                var rootViewController = WindowStateManager.Default.GetCurrentUIViewController();
                this.ViewController = rootViewController ?? throw new InvalidOperationException($"{nameof(this.ViewController)} cannot be null.");
            }

            this.SetPresentationController();

            _ = this.View ?? throw new InvalidOperationException($"{nameof(this.View)} cannot be null");
            this.SetView(this.View);

            _ = this.ViewController ?? throw new InvalidOperationException($"{nameof(this.ViewController)} cannot be null");
            this.AddToCurrentPageViewController(this.ViewController);

            this.SetLayout(virtualView, anchor);
        }

        /// <summary>
        /// The SetElement.
        /// </summary>
        /// <param name="element">The element<see cref="IPopover"/>.</param>
        [MemberNotNull(nameof(VirtualView), nameof(ViewController))]
        public void SetElement(IPopover element)
#pragma warning disable CS8774 // Member must have a non-null value when exiting.
        {
            this.VirtualView = element;
            this.ModalPresentationStyle = UIModalPresentationStyle.Popover;

            _ = this.View ?? throw new InvalidOperationException($"{nameof(this.View)} cannot be null");
            _ = this.VirtualView ?? throw new InvalidOperationException($"{nameof(this.VirtualView)} cannot be null.");

            var rootViewController = WindowStateManager.Default.GetCurrentUIViewController();
            this.ViewController ??= rootViewController;
        }
#pragma warning restore CS8774 // Member must have a non-null value when exiting.

        /// <summary>
        /// The SetLayout.
        /// </summary>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="anchor">The anchor<see cref="IElement"/>.</param>
        public void SetLayout(IPopover popover, IElement anchor)
        {
            if (this.View is null)
            {
                return;
            }

            var view = anchor.ToPlatform(popover.Handler?.MauiContext ?? throw new NullReferenceException());
            var popoverPresentationController = this.PopoverPresentationController ?? throw new InvalidOperationException($"{nameof(this.PopoverPresentationController)} cannot be null.");
            popoverPresentationController.SourceView = view;
            popoverPresentationController.SourceRect = view.Bounds;
        }

        /// <summary>
        /// The UpdateContent.
        /// </summary>
        public void UpdateContent()
        {
            if (this.VirtualView is null || this.View is null)
            {
                return;
            }

            this.UpdateVirtualContentWrapper(this.VirtualView);
            this.SetView(this.View);
        }

        /// <summary>
        /// The ViewDidLayoutSubviews.
        /// </summary>
        public override void ViewDidLayoutSubviews()
        {
            base.ViewDidLayoutSubviews();

            if (this.VirtualView?.Content is null || this.virtualContentWrapper is null || this.View is null)
            {
                return;
            }

            var measure = (this.virtualContentWrapper as IView).Measure(double.PositiveInfinity, double.PositiveInfinity);
            this.PreferredContentSize = new CGSize(measure.Width, measure.Height);

            foreach (var subview in this.View.Subviews)
            {
                subview.SizeToFit();
            }
        }

        /// <summary>
        /// The ViewWillAppear.
        /// </summary>
        /// <param name="animated">The animated<see cref="bool"/>.</param>
        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);

            var superview = this.View?.Superview;
            if (superview is null)
            {
                return;
            }

            superview.ClipsToBounds = false;
            superview.Layer.CornerRadius = 0f;
            superview.Layer.BackgroundColor = Colors.Transparent.ToCGColor();
            superview.Layer.ShadowColor = null;
            superview.Layer.ShadowOpacity = 0f;
            if (this.View?.Layer is not null)
            {
                this.View.Layer.ShadowColor = null;
                this.View.Layer.ShadowOpacity = 0f;
            }
        }

        /// <summary>
        /// The AddToCurrentPageViewController.
        /// </summary>
        /// <param name="viewController">The viewController<see cref="UIViewController"/>.</param>
        private void AddToCurrentPageViewController(UIViewController viewController)
        {
            viewController.PresentViewController(this, true, null);
        }

        /// <summary>
        /// The SetPresentationController.
        /// </summary>
        private void SetPresentationController()
        {
            var popOverDelegate = new PopoverDelegate();
            var presentationController = this.PresentationController as UIPopoverPresentationController
                ?? throw new InvalidOperationException($"{nameof(this.PresentationController)} must be a UIPopoverPresentationController.");

            presentationController.SourceView = this.ViewController?.View ?? throw new InvalidOperationException($"{nameof(this.ViewController.View)} cannot be null");
            presentationController.Delegate = popOverDelegate;
            presentationController.PermittedArrowDirections = 0; // Because of this the popover is above the anchor
            presentationController.BackgroundColor = Colors.Transparent.ToPlatform();
            presentationController.PopoverBackgroundViewType = typeof(PopoverBackgroundView);
        }

        /// <summary>
        /// The SetView.
        /// </summary>
        /// <param name="view">The view<see cref="UIView"/>.</param>
        private void SetView(UIView view)
        {
            view.ClearSubviews();
            var subview = this.virtualContentWrapper?.ToPlatform(this.mauiContext);

            if (subview is not null)
            {
                view.AddSubview(subview);
            }
        }

        /// <summary>
        /// The UpdateVirtualContentWrapper.
        /// </summary>
        /// <param name="virtualView">The virtualView<see cref="IPopover"/>.</param>
        private void UpdateVirtualContentWrapper(IPopover virtualView)
        {
            if (this.virtualContentWrapper?.Children.Any() == true)
            {
                this.virtualContentWrapper.Children.Clear();
            }

            // I do not understand how sizing on iOS works. This is the only hopefully working solution I came up with
            this.virtualContentWrapper = new Grid
            {
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start,
                RowDefinitions = new RowDefinitionCollection(new RowDefinition(GridLength.Auto)),
                ColumnDefinitions = new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto)),
            };

            this.virtualContentWrapper.Children.Add(virtualView.Content);
        }

        #endregion

        /// <summary>
        /// Defines the <see cref="PopoverBackgroundView" />.
        /// Helps to remove default styling of the popover container.
        /// </summary>
        private class PopoverBackgroundView : UIPopoverBackgroundView
        {
            #region Constructors

            /// <summary>
            /// Initializes a new instance of the <see cref="PopoverBackgroundView"/> class.
            /// </summary>
            /// <param name="handle">The handle<see cref="IntPtr"/>.</param>
            public PopoverBackgroundView(IntPtr handle)
                : base(handle)
            {
                this.ArrowOffset = 0f;
                this.ArrowDirection = 0;
                this.BackgroundColor = UIColor.Clear;

                this.Layer.ShadowColor = Colors.Transparent.ToCGColor();
                this.Layer.ShadowOpacity = 0f;
                this.Layer.CornerRadius = 0f;
                this.Layer.BackgroundColor = Colors.Transparent.ToCGColor();
                this.Layer.MasksToBounds = false;
            }

            #endregion

            #region Properties

            /// <summary>
            /// Gets or sets the ArrowDirection.
            /// </summary>
            public override UIPopoverArrowDirection ArrowDirection
            {
                get; set;
            }

            /// <summary>
            /// Gets or sets the ArrowOffset.
            /// </summary>
            public override NFloat ArrowOffset
            {
                get; set;
            }

            /// <summary>
            /// Gets a value indicating whether WantsDefaultContentAppearance.
            /// </summary>
            [Export("wantsDefaultContentAppearance")]
            private static new bool WantsDefaultContentAppearance
            {
                get => false;
            }

            #endregion

            #region Methods

            /// <summary>
            /// The Draw.
            /// </summary>
            /// <param name="rect">The rect<see cref="CGRect"/>.</param>
            public override void Draw(CGRect rect)
            {
                base.Draw(rect);
            }

            /// <summary>
            /// The DrawLayer.
            /// </summary>
            /// <param name="layer">The layer<see cref="CALayer"/>.</param>
            /// <param name="context">The context<see cref="CGContext"/>.</param>
            public override void DrawLayer(CALayer layer, CGContext context)
            {
                layer.ShadowColor = Colors.Transparent.ToCGColor();
                layer.ShadowOpacity = 0f;
                layer.BackgroundColor = Colors.Transparent.ToCGColor();
                layer.CornerRadius = 0f;
                layer.MasksToBounds = false;

                base.DrawLayer(layer, context);
            }

            /// <summary>
            /// The LayoutSubviews.
            /// </summary>
            public override void LayoutSubviews()
            {
                base.LayoutSubviews();
            }

            /// <summary>
            /// The GetArrowBase.
            /// </summary>
            /// <returns>The <see cref="NFloat"/>.</returns>
            [Export("arrowBase")]
            private static new NFloat GetArrowBase()
            {
                return 0f;
            }

            /// <summary>
            /// The GetArrowHeight.
            /// </summary>
            /// <returns>The <see cref="NFloat"/>.</returns>
            [Export("arrowHeight")]
            private static new NFloat GetArrowHeight()
            {
                return 0f;
            }

            /// <summary>
            /// The GetContentViewInsets.
            /// </summary>
            /// <returns>The <see cref="UIEdgeInsets"/>.</returns>
            [Export("contentViewInsets")]
            private static new UIEdgeInsets GetContentViewInsets()
            {
                return UIEdgeInsets.Zero;
            }

            #endregion
        }

        /// <summary>
        /// Defines the <see cref="PopoverDelegate" />.
        /// </summary>
        private class PopoverDelegate : UIPopoverPresentationControllerDelegate
        {
            #region Methods

            /// <summary>
            /// The GetAdaptivePresentationStyle.
            /// </summary>
            /// <param name="forPresentationController">The forPresentationController<see cref="UIPresentationController"/>.</param>
            /// <returns>The <see cref="UIModalPresentationStyle"/>.</returns>
            public override UIModalPresentationStyle GetAdaptivePresentationStyle(UIPresentationController forPresentationController) =>
                UIModalPresentationStyle.None;

            #endregion
        }
    }
}

#endif