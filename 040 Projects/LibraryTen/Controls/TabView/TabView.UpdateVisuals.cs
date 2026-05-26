// <copyright file="TabView.UpdateVisuals.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Shapes;

    /// <summary>
    /// The tab view v2.
    /// </summary>
    public partial class TabView : ContentView
    {
        private void UpdateLabelVisual(TabItem tabItem)
        {
            if (this.TitleMargin != default)
            {
                tabItem.TabItemLabel.Margin = this.TitleMargin;
            }

            if (this.CharacterSpacing != default)
            {
                tabItem.TabItemLabel.CharacterSpacing = this.CharacterSpacing;
            }

            if (this.FontAttributes != default)
            {
                tabItem.TabItemLabel.FontAttributes = this.FontAttributes;
            }

            if (this.FontAutoScalingEnabled != default)
            {
                tabItem.TabItemLabel.FontAutoScalingEnabled = this.FontAutoScalingEnabled;
            }

            if (this.FontFamily != default)
            {
                tabItem.TabItemLabel.FontFamily = this.FontFamily;
            }

            if (this.FontSize != default)
            {
                tabItem.TabItemLabel.FontSize = this.FontSize;
            }

            if (this.TextColor != default)
            {
                tabItem.TabItemLabel.TextColor = this.TextColor;
            }

            if (this.TextTransform != default)
            {
                tabItem.TabItemLabel.TextTransform = this.TextTransform;
            }

            if (this.TextTransform != default)
            {
                tabItem.TabItemLabel.Text = this.UpdateFormsText(tabItem.Title, this.TextTransform);
                this.InvalidateMeasureInternal(Microsoft.Maui.Controls.Internals.InvalidationTrigger.MeasureChanged);
            }

            tabItem.TabItemLabel.Handler?.UpdateValue(nameof(ITextStyle.Font));
        }

        /// <summary>
        /// The UpdateIndicatorVisual.
        /// We'll set all Properties for the Tab Indicator in this to have
        /// a clean and consistent behavior.
        /// </summary>
        /// <param name="tabItem">The tabItem<see cref="TabItem"/>.</param>
        private void UpdateIndicatorVisual(TabItem tabItem)
        {
            if (tabItem.IsSelected)
            {
                tabItem.TabItemIndicator.Opacity = this.IsSelectedIndicatorOpacity;
            }
            else
            {
                tabItem.TabItemIndicator.Opacity = this.IsUnselectedIndicatorOpacity;
            }

            tabItem.TabItemIndicator.HeightRequest = this.IndicatorHeightRequest;
            if (tabItem.TabItemIndicator.StrokeShape is RoundRectangle rr)
            {
                rr.CornerRadius = this.IndicatorCornerRadius;
            }

            if (tabItem.IndicatorColor == default && tabItem.TabItemIndicator.IndicatorColor == default && this.IndicatorColor != default)
            {
                tabItem.TabItemIndicator.IndicatorColor = this.IndicatorColor;
            }

        }

        /// <summary>
        /// The UpdateVisualState.
        /// </summary>
        /// <param name="item">The item<see cref="TabItem"/>.</param>
        private void UpdateVisualState(TabItem? item)
        {
            if (item != null)
            {

                if (item?.IsSelected == true)
                {
                    // Set the all Properties first, then apply the Visual State
                    item?.HeaderContent?.BackgroundColor = this.SelectionBackgroundColor;
                    item?.TabItemIndicator.Opacity = this.IsSelectedIndicatorOpacity;
                    item?.TabItemLabel.Opacity = this.IsSelectedIndicatorOpacity;
                    VisualStateManager.GoToState(item?.Content, VisualStateManager.CommonStates.Selected);
                    VisualStateManager.GoToState(item, VisualStateManager.CommonStates.Selected);
                }
                else
                {
                    item?.HeaderContent?.BackgroundColor = Colors.Transparent;
                    item?.TabItemIndicator.Opacity = this.IsUnselectedIndicatorOpacity;
                    item?.TabItemLabel.Opacity = this.IsUnselectedIndicatorOpacity;
                    //item.TabItemIndicator.Opacity = this.Indicator;
                    VisualStateManager.GoToState(item?.Content, VisualStateManager.CommonStates.Normal);
                    VisualStateManager.GoToState(item, VisualStateManager.CommonStates.Normal);

                }
            }
        }
    }
}
