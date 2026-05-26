// <copyright file="WrapperPanel.cs" company="Behr, Michael">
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
    using WRect = Windows.Foundation.Rect;

    /// <summary>
    /// Defines the <see cref="WrapperPanel" />.
    /// </summary>
    internal partial class WrapperPanel : Panel
    {
        #region Fields

        /// <summary>
        /// Defines the frameworkElement.
        /// </summary>
        private readonly FrameworkElement frameworkElement;

        /// <summary>
        /// Defines the view.
        /// </summary>
        private readonly View view;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="WrapperPanel"/> class.
        /// </summary>
        /// <param name="view">The view<see cref="View"/>.</param>
        /// <param name="mauiContext">The mauiContext<see cref="IMauiContext"/>.</param>
        public WrapperPanel(View view, IMauiContext mauiContext)
        {
            ArgumentNullException.ThrowIfNull(view);
            ArgumentNullException.ThrowIfNull(mauiContext);

            this.view = view;
            this.view.MeasureInvalidated += this.OnMeasureInvalidated;

            this.frameworkElement = view.ToPlatform(mauiContext);
            this.Children.Add(this.frameworkElement);

            // make sure we re-measure once the template is applied

            this.frameworkElement.Loaded += (sender, args) =>
            {
                // If the view is a layout (stacklayout, grid, etc) we need to trigger a layout pass
                // with all the controls in a consistent native state (i.e., loaded) so they'll actually
                // have Bounds set
                // this.view.Handler.PlatformView?.InvalidateMeasure(view);

                this.Handler?.PlatformView?.InvalidateMeasure(view);
                this.InvalidateMeasure();

                view.HorizontalOptions = LayoutOptions.End;
                view.VerticalOptions = LayoutOptions.Center;
            };
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Handler.
        /// </summary>
        private IPlatformViewHandler? Handler => this.view.Handler as IPlatformViewHandler;

        #endregion

        #region Methods

        /// <summary>
        /// The CleanUp.
        /// </summary>
        public void CleanUp()
        {
            this.view.MeasureInvalidated -= this.OnMeasureInvalidated;
        }

        /// <summary>
        /// The ArrangeOverride.
        /// </summary>
        /// <param name="finalSize">The finalSize<see cref="global::Windows.Foundation.Size"/>.</param>
        /// <returns>The <see cref="global::Windows.Foundation.Size"/>.</returns>
        protected override global::Windows.Foundation.Size ArrangeOverride(global::Windows.Foundation.Size finalSize)
        {
            this.view.Frame = new Rect(0, 0, finalSize.Width, finalSize.Height);
            this.frameworkElement?.Arrange(new WRect(0, 0, finalSize.Width, finalSize.Height));

            if (this.view.Width <= 0 || this.view.Height <= 0)
            {
                // Hide Panel when size _view is EmptyList.
                // It is necessary that this element does not overlap other elements when it should be hidden.
                this.Opacity = 0;
            }
            else
            {
                this.Opacity = 1;
            }

            return finalSize;
        }

        /// <summary>
        /// The MeasureOverride.
        /// </summary>
        /// <param name="availableSize">The availableSize<see cref="global::Windows.Foundation.Size"/>.</param>
        /// <returns>The <see cref="global::Windows.Foundation.Size"/>.</returns>
        protected override global::Windows.Foundation.Size MeasureOverride(global::Windows.Foundation.Size availableSize)
        {
            this.frameworkElement.Measure(availableSize);

            var request = this.frameworkElement.DesiredSize;

            if (request.Height < 0)
            {
                request.Height = availableSize.Height;
            }

            global::Windows.Foundation.Size result;
            if (this.view.HorizontalOptions.Alignment == Microsoft.Maui.Controls.LayoutAlignment.Fill && !double.IsInfinity(availableSize.Width) && availableSize.Width != 0)
            {
                result = new global::Windows.Foundation.Size(availableSize.Width, request.Height);
            }
            else
            {
                result = request;
            }

            return result;
        }

        /// <summary>
        /// The OnMeasureInvalidated.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void OnMeasureInvalidated(object? sender, EventArgs e)
        {
            this.InvalidateMeasure();
        }

        #endregion
    }
}

#endif