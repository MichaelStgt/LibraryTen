// <copyright file="Expander.Color.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// The expander.
    /// </summary>
    public partial class Expander
    {
        #region Fields

        /// <summary>
        /// Defines the ColorProperty.
        /// </summary>
        public static readonly BindableProperty ColorProperty =
            BindableProperty.Create(
            nameof(Color),
            typeof(Color),
            typeof(Expander),
            defaultValue: default,
            propertyChanged: OnColorPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        public Color Color
        {
            get
            {
                return (Color)this.GetValue(ColorProperty);
            }

            set
            {
                this.SetValue(ColorProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Expander declaringType = (Expander)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Microsoft.Maui.Graphics.Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Microsoft.Maui.Graphics.Color" />.</param>
        private void OnColorPropertyChanged(Color oldValue, Color newValue)
        {
            if (newValue != Colors.Transparent && this.Color != default)
            {
                this.HeaderContainer.Background = newValue;
            }
        }

        /// <summary>
        /// The OnHeaderPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="View" />.</param>
        /// <param name="newValue">The newValue<see cref="View" />.</param>
        private void OnHeaderPropertyChanged(View oldValue, View newValue)
        {
            if (newValue is View view)
            {
                //if (this.Color != Colors.Transparent && this.Color != default)
                //{
                //    this.HeaderContainer.Background = new SolidColorBrush(this.Color);
                //}

                this.HeaderContainer.Remove(oldValue);
                this.HeaderContainer.Add(newValue);
            }

            if (false)
            {
#pragma warning disable CS0162 // Unreachable code detected
                if (newValue is View view2)
                {
                    this.HeaderTapGestureRecognizer.Command = new Command(() =>
                    {
                        this.IsExpanded = !this.IsExpanded;
                        this.ExpandedChanged?.Invoke(this, new ExpandedChangedEventArgs(this.IsExpanded));
                    });

                    // view.GestureRecognizers.Remove(this.HeaderTapGestureRecognizer);
                    view.GestureRecognizers.Add(this.HeaderTapGestureRecognizer);

                    this.ContentContainer.Remove(oldValue);

                    if (this.Color != Colors.Transparent && this.Color != default)
                    {
                        if (view.Background is Brush b && b == Brush.Default)
                        {
                            view.Background = new SolidColorBrush(this.Color);
                        }
                    }

                    this.ContentContainer.SetRow(newValue, this.Direction == ExpandDirection.Down ? 0 : 1);
                    this.ContentContainer.Add(newValue);

                    // this.ContentContainer.SetRow(view, 0);
                    //expander.ContentGrid.SetRow(view, expander.Direction switch
                    //{
                    //    ExpandDirection.Down => 0,
                    //    ExpandDirection.Up => 1,
                    //    _ => throw new NotSupportedException($"{nameof(ExpandDirection)} {expander.Direction} is not yet supported")
                    //});
                }
#pragma warning restore CS0162 // Unreachable code detected
            }
        }

        #endregion
    }
}
