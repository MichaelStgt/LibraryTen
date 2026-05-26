// <copyright file="Popover.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#nullable enable
namespace LibraryTen.Controls
{
    using Microsoft.Maui.Platform;

    /// <summary>
    /// The Popover is a Copy of
    /// https://github.com/RadekVyM/SimpleToolkit/tree/main
    /// </summary>
    [ContentProperty(nameof(Content))]
    public class Popover : Element, IPopover
    {

        #region IsVisibleProperty

        /// <summary>
        /// Defines the IsVisibleProperty.
        /// </summary>
        public static readonly BindableProperty IsVisibleProperty =
            BindableProperty.Create(
            nameof(IsVisible),
            typeof(bool),
            typeof(Popover),
            defaultValue: default,
            propertyChanged: OnIsVisiblePropertyChanged);

        /// <summary>
        /// Gets or sets the IsVisible.
        /// </summary>
        public bool IsVisible
        {
            get
            {
                return (bool)this.GetValue(IsVisibleProperty);
            }

            set
            {
                this.SetValue(IsVisibleProperty, value);
            }
        }

        /// <summary>
        /// The OnIsVisiblePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIsVisiblePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Popover declaringType = (Popover)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsVisiblePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsVisiblePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" /></param>
        /// <param name="newValue">The newValue<see cref="bool" /></param>
        private void OnIsVisiblePropertyChanged(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                //if(this.bindableView is not null)
                //{
                //    this.Show(this.bindableView);
                //}
                Debug.WriteLine("IsVisible == true the Popover");
            }
            else
            {
                Debug.WriteLine("Hiding the Popover");
                this.Dispatcher.Dispatch(() =>
                {
                    this.Hide();
                });

            }
        }

        // internal View bindableView = null;

        /// <summary>
        /// On content changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnAttachedPopoverChanged(BindableObject bindable, object oldValue, object newValue)
        {
            // var view = bindable as View;
            if (bindable is View view)
            {
                Popover popover = (Popover)newValue;

                view.BindingContextChanged += (s, e) =>
                {
                    popover.BindingContext = view.BindingContext;
                    if (/*popover.BindingContext != null &&*/ popover.Content != null)
                    {
                        Debug.WriteLine($"BindingContext changed: {popover.BindingContext}");
                        SetInheritedBindingContext(popover.Content, popover.BindingContext);
                    }
                };

                // popover.bindableView = view;
                TapGestureRecognizer tapGestureRecognizer = new();
                tapGestureRecognizer.Tapped += (s, e) =>
                {
                    if (popover.IsVisible == false)
                    {
                        popover.IsVisible = true;
                        Debug.WriteLine($"Setting the Visibility of this to {popover.IsVisible}");
                    }
                    popover.Show(view);
                };

                view.GestureRecognizers.Add(tapGestureRecognizer);
            }
        }

        ///// <summary>
        ///// On binding context changed.
        ///// </summary>
        //protected override void OnBindingContextChanged()
        //{
        //    base.OnBindingContextChanged();

        //    if (this.BindingContext != null && this.Content != null)
        //    {
        //        Debug.WriteLine($"BindingContext changed: {this.BindingContext}");
        //        SetInheritedBindingContext(this.Content, this.BindingContext);
        //    }

        //    //if (this.Content is not null)
        //    //{
        //    //    SetInheritedBindingContext(this.Content, this.BindingContext);
        //    //}
        //}

        #endregion IsVisible

        #region Fields

        /// <summary>
        /// Attached popover property.
        /// </summary>
        public static readonly BindableProperty AttachedPopoverProperty =
            BindableProperty.CreateAttached(nameof(AttachedPopover), typeof(Popover), typeof(View), null, propertyChanged: OnAttachedPopoverChanged);

        /// <summary>
        /// The content property.
        /// </summary>
        public static readonly BindableProperty ContentProperty = BindableProperty.Create(nameof(Content), typeof(View), typeof(Popover), propertyChanged: OnContentChanged);

        /// <summary>
        /// Defines the HorizontalOptionsProperty.
        /// </summary>
        public static readonly BindableProperty HorizontalOptionsProperty =
            BindableProperty.Create(
            nameof(HorizontalOptions),
            typeof(LayoutOptions),
            typeof(Popover),
            defaultValue: default,
            propertyChanged: OnHorizontalOptionsPropertyChanged);

        /// <summary>
        /// Defines the MarginProperty.
        /// </summary>
        public static readonly BindableProperty MarginProperty =
            BindableProperty.Create(
            nameof(Margin),
            typeof(Thickness),
            typeof(Popover),
            defaultValue: default);

        /// <summary>
        /// Defines the PlacementOptionsProperty.
        /// </summary>
        public static readonly BindableProperty PlacementOptionsProperty =
            BindableProperty.Create(
            nameof(PlacementOptions),
            typeof(PlacementOptions),
            typeof(Popover),
            defaultValue: default,
            propertyChanged: OnPlacementOptionsPropertyChanged);

        #endregion Fields

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="Popover"/> class.
        /// </summary>
        public Popover()
        {
        }

        #endregion Constructor

        #region Properties

        /// <summary>
        /// Gets or sets the HorizontalOptions.
        /// </summary>
        public Microsoft.Maui.Controls.LayoutOptions HorizontalOptions
        {
            get
            {
                return (LayoutOptions)this.GetValue(HorizontalOptionsProperty);
            }

            set
            {
                this.SetValue(HorizontalOptionsProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Margin.
        /// </summary>
        public Thickness Margin
        {
            get
            {
                return (Thickness)this.GetValue(MarginProperty);
            }

            set
            {
                this.SetValue(MarginProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the PlacementOptions.
        /// </summary>
        public PlacementOptions PlacementOptions
        {
            get
            {
                return (PlacementOptions)this.GetValue(PlacementOptionsProperty);
            }

            set
            {
                this.SetValue(PlacementOptionsProperty, value);
            }
        }

        /// <summary>
        /// Gets or Sets the content.
        /// </summary>
        public virtual View Content
        {
            get => (View)this.GetValue(ContentProperty);
            set => this.SetValue(ContentProperty, value);
        }

        /// <summary>
        /// Gets or sets the AttachedPopover.
        /// </summary>
        public Popover? AttachedPopover
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the X.
        /// </summary>
        private Command? X
        {
            get;
            set;
        }

        #endregion

        #region Methods



        /// <summary>
        /// The OnHorizontalOptionsPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnHorizontalOptionsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Popover declaringType = (Popover)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnHorizontalOptionsPropertyChanged((LayoutOptions)oldValue, (LayoutOptions)newValue);
                }
            }
        }

        /// <summary>
        /// The OnPlacementOptionsPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnPlacementOptionsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Popover declaringType = (Popover)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnPlacementOptionsPropertyChanged((PlacementOptions)oldValue, (PlacementOptions)newValue);
                }
            }
        }

        /// <summary>
        /// The OnHorizontalOptionsPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="LayoutOptions" />.</param>
        /// <param name="newValue">The newValue<see cref="LayoutOptions" />.</param>
        private void OnHorizontalOptionsPropertyChanged(LayoutOptions oldValue, LayoutOptions newValue)
        {
        }

        /// <summary>
        /// The OnPlacementOptionsPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="PlacementOptions" />.</param>
        /// <param name="newValue">The newValue<see cref="PlacementOptions" />.</param>
        private void OnPlacementOptionsPropertyChanged(PlacementOptions oldValue, PlacementOptions newValue)
        {
        }

        /// <summary>
        /// Get the attached popover.
        /// </summary>
        /// <param name="view">The view.</param>
        /// <exception cref="ArgumentNullException">.</exception>
        /// <returns>A Popover.</returns>
        public static Popover GetAttachedPopover(BindableObject view)
        {
            _ = view ?? throw new ArgumentNullException(nameof(view));
            return (Popover)view.GetValue(AttachedPopoverProperty);
        }

        /// <summary>
        /// Set the attached popover.
        /// </summary>
        /// <param name="view">The view.</param>
        /// <param name="popover">The popover.</param>
        public static void SetAttachedPopover(BindableObject view, Popover popover)
        {
            _ = view ?? throw new ArgumentNullException(nameof(view));
            view.SetValue(AttachedPopoverProperty, popover);
        }

        /// <summary>
        /// Hide the Popup.
        /// </summary>
        public virtual void Hide()
        {
            try
            {
                this.Handler.Invoke(nameof(IPopover.Hide));
            }
            catch (Exception)
            {
                Debug.WriteLine("Error hiding the popover");
            }


            Debug.WriteLine("Popover hidden");
        }

        /// <summary>
        /// Show the Popup below ToolbarItems.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public virtual void Show(ToolbarItem parentView)
        {
            IMauiContext? mauiContext = parentView.Parent?.Handler?.MauiContext;
            if (mauiContext is null)
            {
                throw new ArgumentNullException(nameof(parentView), "Handler or its MauiContext cannot be null.");
            }
            var platformPopup = this.ToHandler(mauiContext);

            this.Parent = parentView.Parent;

            platformPopup.Invoke(nameof(IPopover.Show), parentView.Parent);
        }

        /// <summary>
        /// Show the Popup at the parentView Index.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public virtual void Show(View parentView)
        {
            var mauiContext = parentView.Handler?.MauiContext;
            if (mauiContext is null)
            {
                throw new ArgumentNullException(nameof(parentView), "Handler or its MauiContext cannot be null.");
            }
            var platformPopup = this.ToHandler(mauiContext);

            this.Parent = parentView;

            platformPopup.Invoke(nameof(IPopover.Show), parentView);
        }



        /// <summary>
        /// On content changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Popover? popover = bindable as Popover;
            popover?.OnBindingContextChanged();
        }

        /// <summary>
        /// On Handler changed.
        /// </summary>
        protected override void OnHandlerChanged()
        {
            base.OnHandlerChanged();

#if WINDOWS
            if (this.Handler?.PlatformView is null)
            {
                return;
            }

            ((LibraryTen.Handler.SimpleFlyout)this.Handler.PlatformView).SetUpPlatformView(CleanUp, CreateWrapperContent);

            static void CleanUp(Microsoft.UI.Xaml.Controls.Panel wrapper)
            {
                // ((SimpleToolkit.Core.Handlers.WrapperPanel)wrapper).CleanUp();
                ((LibraryTen.Handler.WrapperPanel)wrapper).CleanUp();
            }

            // static Microsoft.UI.Xaml.Controls.Panel CreateWrapperContent(Handlers.PopoverHandler Handler)
            static Microsoft.UI.Xaml.Controls.Panel CreateWrapperContent(LibraryTen.Handler.PopoverHandler handler)
            {
                if (handler.VirtualView.Content is null || handler.MauiContext is null)
                {
                    throw new Exception();
                    // return null;
                }

                return new LibraryTen.Handler.WrapperPanel(handler.VirtualView.Content, handler.MauiContext);
            }
#endif
        }

        #endregion Methods
    }
}
