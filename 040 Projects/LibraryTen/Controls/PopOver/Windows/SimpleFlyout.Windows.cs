// <copyright file="SimpleFlyout.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if WINDOWS

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;
    using Microsoft.Maui.Platform;
    using Microsoft.UI.Xaml;
    using Microsoft.UI.Xaml.Controls;
    using Microsoft.UI.Xaml.Controls.Primitives;
    using WindowsThickness = Microsoft.UI.Xaml.Thickness;
    using XamlStyle = Microsoft.UI.Xaml.Style;

    /// <summary>
    /// Defines the <see cref="SimpleFlyout" />.
    /// </summary>
    public partial class SimpleFlyout : Flyout
    {
        #region Fields

        /// <summary>
        /// Defines the mauiContext.
        /// </summary>
        private readonly IMauiContext mauiContext;

        /// <summary>
        /// Defines the createControl.
        /// </summary>
        private Func<PopoverHandler, Panel>? createControl;

        /// <summary>
        /// Defines the panelCleanUp.
        /// </summary>
        private Action<Panel>? panelCleanUp;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SimpleFlyout"/> class.
        /// </summary>
        /// <param name="mauiContext">The mauiContext<see cref="IMauiContext"/>.</param>
        public SimpleFlyout(IMauiContext mauiContext)
        {
            this.mauiContext = mauiContext ?? throw new ArgumentNullException(nameof(mauiContext));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the VirtualView.
        /// </summary>
        public IPopover? VirtualView
        {
            get; private set;
        }

        /// <summary>
        /// Gets or sets the Control.
        /// </summary>
        internal Panel? Control
        {
            get; set;
        }

        /// <summary>
        /// Gets the FlyoutStyle.
        /// </summary>
        internal XamlStyle FlyoutStyle { get; private set; } = new(typeof(FlyoutPresenter));

        #endregion

        #region Methods

        /// <summary>
        /// The CleanUp.
        /// </summary>
        public void CleanUp()
        {
            this.Hide();

            if (this.Control is not null)
            {
                this.panelCleanUp?.Invoke(this.Control);
            }

            this.VirtualView = null;
            this.Control = null;
        }

        /// <summary>
        /// The ConfigureControl.
        /// </summary>
        public void ConfigureControl()
        {
            if (this.VirtualView is null)
            {
                return;
            }

            this.FlyoutStyle = new XamlStyle(typeof(FlyoutPresenter));
            this.SetFlyoutStyle();
            this.SetLayout();
            this.ApplyStyles();
            this.SetMargin();
        }

        /// <summary>
        /// The SetElement.
        /// </summary>
        /// <param name="element">The element<see cref="IPopover"/>.</param>
        public void SetElement(IPopover element)
        {
            this.VirtualView = element;
        }

        /// <summary>
        /// The SetUpPlatformView.
        /// </summary>
        /// <param name="panelCleanUp">The panelCleanUp<see cref="Action{Panel}"/>.</param>
        /// <param name="createControl">The createControl<see cref="Func{PopoverHandler, Panel}"/>.</param>
        public void SetUpPlatformView(Action<Panel>? panelCleanUp, Func<PopoverHandler, Panel>? createControl)
        {
            ArgumentNullException.ThrowIfNull(panelCleanUp);
            ArgumentNullException.ThrowIfNull(createControl);

            this.panelCleanUp = panelCleanUp;
            this.createControl = createControl;

            this.CreateControl();
            this.ConfigureControl();
        }

        /// <summary>
        /// Set the margin.
        /// </summary>
        private void SetMargin()
        {
            // if (this.VirtualView.Content?.Margin != default(Microsoft.Maui.Thickness))
            // if (margin != default(Microsoft.Maui.Thickness))
            if (this.VirtualView != null)
            {
                if (this.VirtualView.Margin != default)
                {
                    double leftMargin = this.VirtualView.Margin.Left;
                    double topMargin = this.VirtualView.Margin.Top;
                    double rightMargin = this.VirtualView.Margin.Right;
                    double bottomMargin = this.VirtualView.Margin.Bottom;

                    this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(leftMargin, topMargin, rightMargin, bottomMargin)));
                }
            }
        }

        /// <summary>
        /// The SetFlyoutStyle.
        /// </summary>
        private void SetFlyoutStyle()
        {
            _ = this.VirtualView?.Content ?? throw new NullReferenceException(nameof(IPopover.Content));

            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.BackgroundProperty, Colors.Transparent.ToWindowsColor()));
            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.IsDefaultShadowEnabledProperty, false));
            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.PaddingProperty, 0));
            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.BorderThicknessProperty, new WindowsThickness(0)));
            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.BorderBrushProperty, Colors.Transparent.ToWindowsColor()));

            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MinHeightProperty, 0));
            this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MinWidthProperty, 0));

            if (this.VirtualView.Margin != default)
            {
                // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(0, 56, 0, 56)));
            }

            // if (this.VirtualView.ToolbarItem != null)
            // {
            //    // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(0, 56, 0, 56)));
            // }

            if (this.VirtualView.Content?.Margin != default(Microsoft.Maui.Thickness))
            {
                double leftMargin = this.VirtualView.Margin.Left;
                double topMargin = this.VirtualView.Margin.Top;
                double rightMargin = this.VirtualView.Margin.Right;
                double bottomMargin = this.VirtualView.Margin.Bottom;

                // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(leftMargin, topMargin, rightMargin, bottomMargin)));

                // var checkBox = this.FlyoutStyle.Setters.GetType();
                // var styleSettersList = new List<SetterBase>(this.FlyoutStyle.Setters.ToList());

                // var setter = styleSettersList.Where(setter => setter.GetPropertiesNames());
                // foreach (var checkBox in styleSettersList)
                // {
                //    Debug.WriteLine(checkBox.ToString());
                // }

                // var checkBox = this.FlyoutStyle.Setters.Where(s => s.);
                // if (!this.FlyoutStyle.Setters.Contains(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(leftMargin, topMargin, rightMargin, bottomMargin))))
                // {

                // }

                // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(0, 56, 0, 0)));
                // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(this.VirtualView.Content.Margin.HorizontalThickness, this.VirtualView.Content.Margin.VerticalThickness, 0, 0)));
                // this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, this.VirtualView.Content.Margin));
            }
        }

        /// <summary>
        /// The Show.
        /// </summary>
        /// <param name="anchor">The anchor<see cref="IElement"/>.</param>
        public void Show(IElement anchor)
        {
            if (this.VirtualView is null)
            {
                return;
            }

            // We assume, if the anchor is a Page, this must be called from a ToolbarItem
            // if (anchor is Microsoft.Maui.Controls.ContentPage page)
            if (anchor is Microsoft.Maui.Controls.Page page)
            {
                var frameworkElement = anchor.ToPlatform(this.mauiContext);

                // ContentPanel cp = frameworkElement as ContentPanel;

                // if (this.VirtualView.Content?.Margin != default(Microsoft.Maui.Thickness))
                // {
                //    double leftMargin = this.VirtualView.Content.Margin.Left;
                //    double topMargin = this.VirtualView.Content.Margin.Top;
                //    double rightMargin = this.VirtualView.Content.Margin.Right;
                //    double bottomMargin = this.VirtualView.Content.Margin.Bottom;
                //    this.FlyoutStyle.Setters.Add(new Microsoft.UI.Xaml.Setter(FlyoutPresenter.MarginProperty, new Thickness(leftMargin, topMargin, rightMargin, bottomMargin)));
                // }

                if (this.VirtualView.PlacementOptions == PlacementOptions.Right)
                {
                    this.Placement = FlyoutPlacementMode.LeftEdgeAlignedBottom;
                    // this.Placement = FlyoutPlacementMode.RightEdgeAlignedTop;
                }

                if (this.VirtualView.PlacementOptions == PlacementOptions.Left)
                {
                    this.Placement = FlyoutPlacementMode.LeftEdgeAlignedTop;
                }

                // this.SetPlacement();

                // if (false)
                // {
                //    if (this.VirtualView.HorizontalOptions == LayoutOptions.End)
                //    {
                //        this.Placement = FlyoutPlacementMode.LeftEdgeAlignedBottom;
                //    }
                //    if (this.VirtualView.HorizontalOptions == LayoutOptions.Start)
                //    {
                //        this.Placement = FlyoutPlacementMode.LeftEdgeAlignedTop;
                //    }
                // }
                // if (this.VirtualView.VerticalOptions == default)
                // {
                //    this.Placement = FlyoutPlacementMode.Full;
                // }

                // if (this.VirtualView.VerticalOptions == LayoutOptions.Right)
                // {
                //    this.Placement = FlyoutPlacementMode.RightEdgeAlignedBottom;
                // }

                // if (this.VirtualView.VerticalOptions == LayoutOptions.Start)
                // {
                //    this.Placement = FlyoutPlacementMode.RightEdgeAlignedTop;
                // }

                // SetAttachedFlyout(cp, this);
                // ShowAttachedFlyout(cp);

                SetAttachedFlyout(frameworkElement, this);
                ShowAttachedFlyout(frameworkElement);

                // cp.SizeChanged += Cp_SizeChanged;
                // cp.HorizontalAlignment = HorizontalAlignment.Right;
                // SetAttachedFlyout(frameworkElement, this);
                // ShowAttachedFlyout(frameworkElement);
            }
            else if (anchor is not null)
            {
                var frameworkElement = anchor.ToPlatform(this.mauiContext);

                this.SetPlacement();

                SetAttachedFlyout(frameworkElement, this);
                ShowAttachedFlyout(frameworkElement);
            }
            else
            {
                ArgumentNullException.ThrowIfNull(this.VirtualView.Parent);
                var frameworkElement = this.VirtualView.Parent.ToPlatform(this.mauiContext);
                frameworkElement.ContextFlyout = this;
                SetAttachedFlyout(frameworkElement, this);
                ShowAttachedFlyout(frameworkElement);
            }
        }

        /// <summary>
        /// The ApplyStyles.
        /// </summary>
        internal void SetPlacement()
        {
            if (this.VirtualView is null)
            {
                return;
            }

            // if (this.VirtualView.HorizontalOptions == default && this.VirtualView.VerticalOptions == default)
            // {
            //    this.Placement = FlyoutPlacementMode.Auto;
            // }

            if (this.VirtualView.HorizontalOptions == LayoutOptions.End)
            {
                this.Placement = FlyoutPlacementMode.LeftEdgeAlignedBottom;
                // this.Placement = FlyoutPlacementMode.RightEdgeAlignedTop;
            }

            if (this.VirtualView.HorizontalOptions == LayoutOptions.Start)
            {
                this.Placement = FlyoutPlacementMode.LeftEdgeAlignedTop;
            }

            // if (this.VirtualView.HorizontalOptions == LayoutOptions.Start && this.VirtualView.VerticalOptions == LayoutOptions.Start)
            // {
            //    this.Placement = FlyoutPlacementMode.LeftEdgeAlignedTop;
            //    // this.Placement = FlyoutPlacementMode.Auto;
            // }

            // if (this.VirtualView.HorizontalOptions == LayoutOptions.Start && this.VirtualView.VerticalOptions == LayoutOptions.Right)
            // {
            //    this.Placement = FlyoutPlacementMode.LeftEdgeAlignedBottom;
            // }

            // if (this.VirtualView.HorizontalOptions == LayoutOptions.Right && this.VirtualView.VerticalOptions == LayoutOptions.Start)
            // {
            //    this.Placement = FlyoutPlacementMode.RightEdgeAlignedTop;
            // }

            // if (this.VirtualView.HorizontalOptions == LayoutOptions.Right && this.VirtualView.VerticalOptions == LayoutOptions.Right)
            // {
            //    this.Placement = FlyoutPlacementMode.RightEdgeAlignedBottom;
            // }
        }

        /// <summary>
        /// The ApplyStyles.
        /// </summary>
        private void ApplyStyles()
        {
            if (this.Control is null)
            {
                return;
            }

            this.FlyoutPresenterStyle = this.FlyoutStyle;
        }

        /// <summary>
        /// The CreateControl.
        /// </summary>
        private void CreateControl()
        {
            if (this.Control is null && this.VirtualView?.Content is not null && this.createControl is not null && this.VirtualView.Handler is PopoverHandler handler)
            {
                this.Control = this.createControl(handler);
                this.Content = this.Control;
            }
        }

        /// <summary>
        /// The SetLayout.
        /// </summary>
        private void SetLayout()
        {
            this.LightDismissOverlayMode = LightDismissOverlayMode.Off;

            if (this.VirtualView is not null)
            {
                this.Placement = FlyoutPlacementMode.Bottom;
            }
        }

        #endregion
    }
}

#endif