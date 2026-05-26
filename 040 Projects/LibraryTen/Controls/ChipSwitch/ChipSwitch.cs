// <copyright file="ChipSwitch.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Shapes;

    /// <summary>
    /// The chip switch.
    /// </summary>
    public partial class ChipSwitch : ContentView
    {
        #region Constants

        /// <summary>
        /// Switch off visual state.
        /// </summary>
        public const string SwitchOffVisualState = "Off";

        /// <summary>
        /// Switch on visual state.
        /// </summary>
        public const string SwitchOnVisualState = "On";

        #endregion

        #region Fields

        /// <summary>
        /// The content border.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Border ContentBorder = new Border();

        /// <summary>
        /// The content container.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Grid ContentContainer = new Grid();

        /// <summary>
        /// The off label.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Label OffLabel = new Label { Text = "Off", HorizontalOptions = LayoutOptions.Center };

        /// <summary>
        /// On label.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Label OnLabel = new Label { Text = "On", HorizontalOptions = LayoutOptions.Center };

        //private readonly Border OffBorder = new Border();
        //private readonly Border OnBorder = new Border();

        /// <summary>
        /// The toggle border.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Border ToggleBorder = new Border();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ChipSwitch"/> class.
        /// </summary>
        public ChipSwitch()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Events

        /// <summary>
        /// Defines the Toggled.
        /// </summary>
        public event EventHandler<ToggledEventArgs>? Toggled;

        #endregion

        #region Methods

        /// <summary>
        /// The ChangeVisualState.
        /// </summary>
        protected override void ChangeVisualState()
        {
            base.ChangeVisualState();
            if (this.IsEnabled && this.IsToggled)
            {
                VisualStateManager.GoToState(this, SwitchOnVisualState);
            }
            else if (this.IsEnabled && !this.IsToggled)
            {
                VisualStateManager.GoToState(this, SwitchOffVisualState);
            }
        }

        /// <summary>
        /// Initializes the component.
        /// </summary>
        private void InitializeComponent()
        {
            // this.PropertyChanged += this.ChipSwitch_PropertyChanged;

            // this.ContentContainer.BackgroundColor = Colors.Blue;
            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            // this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            // this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = 16 });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = this.CornerRadius / 2 });
            // this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            // this.SetColumnValues();
            this.ContentBorder.Stroke = Colors.Transparent;
            this.ContentBorder.BackgroundColor = Colors.Black;

            this.ContentBorder.StrokeThickness = 0;

            this.ContentBorder.StrokeShape = new RoundRectangle
            {
                // CornerRadius = new CornerRadius(32),
                CornerRadius = new CornerRadius(this.CornerRadius),
            };

            this.ContentBorder.BackgroundColor = Colors.Transparent;
            // this.ContentBorder.BackgroundColor = Colors.Red;
            this.ContentContainer.AddWithSpan(this.ContentBorder, 0, 0, 1, 3);

            this.ToggleBorder.BackgroundColor = this.ToggleColor;
            this.ToggleBorder.Stroke = Colors.Transparent;
            this.ToggleBorder.StrokeThickness = 0;
            this.ToggleBorder.StrokeShape = new RoundRectangle
            {
                // CornerRadius = new CornerRadius(32),
                CornerRadius = new CornerRadius(this.CornerRadius),
            };

            this.ContentContainer.AddWithSpan(this.ToggleBorder, 0, 0, 1, 2);
            this.SetTextColor();

            this.ContentContainer.AddWithSpan(this.OffLabel, 0, 0, 1, 2);
            this.ContentContainer.Add(this.OnLabel, 2, 0);

            this.Content = this.ContentContainer;

            TapGestureRecognizer tgr = new TapGestureRecognizer();
            tgr.Command = new Command(() =>
            {
                this.IsToggled = !this.IsToggled;
            });

            this.GestureRecognizers.Add(tgr);
            this.PropertyChanged += this.ChipSwitch_PropertyChanged;
        }

        private void SetColumnValues()
        {
            var column0 = this.ContentContainer.ColumnDefinitions[0];
            var column2 = this.ContentContainer.ColumnDefinitions[2];

            if (this.HorizontalOptions == LayoutOptions.Fill)
            {
                column0.Width = GridLength.Star;
                column2.Width = GridLength.Star;
            }
            else
            {
                column0.Width = GridLength.Auto;
                column2.Width = GridLength.Auto;
            }
        }

        private void ChipSwitch_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(View.HorizontalOptions) ||
               e.PropertyName == nameof(View.VerticalOptions))
            {
                this.SetColumnValues();
            }
        }

        /// <summary>
        /// The SetTextColor.
        /// </summary>
        private void SetTextColor()
        {
            if (this.IsToggled)
            {
                this.OffLabel.TextColor = this.TextColor;
                this.OnLabel.TextColor = this.ToggledTextColor == default ? this.TextColor : this.ToggledTextColor;
            }
            else
            {
                this.OffLabel.TextColor = this.ToggledTextColor == default ? this.TextColor : this.ToggledTextColor;
                this.OnLabel.TextColor = this.TextColor;
            }
        }

        #endregion
    }
}