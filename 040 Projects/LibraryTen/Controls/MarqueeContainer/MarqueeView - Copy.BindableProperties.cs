// <copyright file="MarqueeView.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="MarqueeView" />.
    /// </summary>
    public partial class MarqueeView : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the IsRunningProperty.
        /// </summary>
        public static readonly BindableProperty IsRunningProperty =
            BindableProperty.Create(nameof(IsRunning), typeof(bool), typeof(MarqueeView), false,
                propertyChanged: OnIsRunningChanged);

        /// <summary>
        /// Defines the SpeedProperty.
        /// </summary>
        public static readonly BindableProperty SpeedProperty =
            BindableProperty.Create(nameof(Speed), typeof(double), typeof(MarqueeView), 100.0);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether IsRunning.
        /// </summary>
        public bool IsRunning
        {
            get => (bool)this.GetValue(IsRunningProperty);
            set => this.SetValue(IsRunningProperty, value);
        }

        /// <summary>
        /// Gets or sets the Speed.
        /// </summary>
        public double Speed
        {
            get => (double)this.GetValue(SpeedProperty);
            set => this.SetValue(SpeedProperty, value);
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnIsRunningChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnIsRunningChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var control = (MarqueeView)bindable;
            if ((bool)newValue)
            {
                control.StartAnimation();
            }
            else
            {
                control.StopAnimation();
            }
        }

        #endregion
    }
}
