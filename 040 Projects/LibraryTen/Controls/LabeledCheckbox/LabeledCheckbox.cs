// <copyright file="LabeledCheckbox.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="LabeledCheckBox" />.
    /// </summary>
    public partial class LabeledCheckBox : ContentView
    {
        #region Constants

        /// <summary>
        /// Defines the IsCheckedVisualState.
        /// </summary>
        public const string IsCheckedVisualState = "IsChecked";

        /// <summary>
        /// Defines the IsUncheckedVisualState.
        /// </summary>
        public const string IsUncheckedVisualState = "IsUnchecked";

        #endregion

        #region Fields

        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Grid ContentContainer = new Grid();

        /// <summary>
        /// Defines the checkBox.
        /// </summary>
        private CheckBox checkBox = new CheckBox();

        /// <summary>
        /// Defines the OffLabel.
        /// </summary>
        private Label? OffLabel; // = default;

        /// <summary>
        /// Defines the OnLabel.
        /// </summary>
        private Label? OnLabel; // = default;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LabeledCheckBox"/> class.
        /// </summary>
        public LabeledCheckBox()
        {
            this.ParentChanged += this.OnOffBox_ParentChanged;
            this.PropertyChanged += this.LabeledCheckBox_PropertyChanged;
        }

        private void LabeledCheckBox_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(this.MinimumHeightRequest))
            {
            }
        }

        #endregion

        #region Methods

        private void AddToContentContainer(View? v, int columm)
        {
            if (v != null)
            {
                v.SetValue(Grid.ColumnProperty, columm);
                this.ContentContainer.Children.Add(v);
            }
        }

        /// <summary>
        /// The InitializeControlTemplate.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        internal Task InitializeControlTemplate()
        {
            if (this.MinimumHeightRequest == default)
            {
                this.MinimumHeightRequest = 0.0d;
            }

            if (this.ContentContainer.Children.Count > 0)
            {
                this.ContentContainer.Children.Clear();
            }

            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            this.ContentContainer.ColumnSpacing = 4;
            this.ContentContainer.Margin = new Thickness(0);
            this.ContentContainer.Padding = new Thickness(0);
            // this.ContentContainer.Background = Colors.Blue;
            this.ContentContainer.VerticalOptions = LayoutOptions.Center;
            this.checkBox.CheckedChanged += this.OnCheckBox_CheckedChanged;
            this.checkBox.Margin = new Thickness(0);
            this.checkBox.HorizontalOptions = LayoutOptions.Center;
            // this.checkBox.VerticalOptions = LayoutOptions.Center;
            this.checkBox.VerticalOptions = this.VerticalOptions;
            this.checkBox.MinimumWidthRequest = 0;
            this.checkBox.MinimumHeightRequest = 0;

            this.AddToContentContainer(this.checkBox, this.checkboxColumn);
            // bool addGestureRecognizer = false;
            TapGestureRecognizer tgr = new TapGestureRecognizer();

            tgr.Command = new Command(() =>
            {
                this.IsChecked = !this.IsChecked;
            });

            if (this.OnContent is View onView)
            {
                this.AddToContentContainer(onView, this.contentColumn);
            }
            else if (this.OnContent is string s)
            {
                this.OnLabel?.GestureRecognizers.Add(tgr);
                this.AddToContentContainer(this.OnLabel, this.contentColumn);
            }

            if (this.OffContent is View offView)
            {
                this.AddToContentContainer(offView, this.contentColumn);
            }
            else if (this.OffContent is string s)
            {
                this.OffLabel?.GestureRecognizers.Add(tgr);
                this.AddToContentContainer(this.OffLabel, this.contentColumn);
            }

            this.SetState().ConfigureAwait(false);
            this.Content = this.ContentContainer;
            return Task.CompletedTask;
        }

        /// <summary>
        /// The SetState.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        internal Task SetState()
        {
            if (this.checkBox.IsChecked != this.IsChecked)
            {
                this.checkBox.IsChecked = this.IsChecked;
            }

            this.ChangeVisualState();

            if (this.IsChecked)
            {
                if (this.OnContent is View v)
                {
                    v.IsVisible = true;
                }
                else if (this.OnContent is string)
                {
                    if (this.OnLabel != null)
                    {
                        this.OnLabel.IsVisible = true;
                    }
                }

                if (this.OffContent is View offView)
                {
                    offView.IsVisible = false;
                }
                else if (this.OffContent is string)
                {
                    if (this.OffLabel != null)
                    {
                        this.OffLabel.IsVisible = false;
                    }
                }

                VisualStateManager.GoToState(this, IsCheckedVisualState);
            }
            else
            {
                if (this.OnContent is View v)
                {
                    v.IsVisible = false;
                }
                else if (this.OnContent is string)
                {
                    if (this.OnLabel != null)
                    {
                        this.OnLabel.IsVisible = false;
                    }
                }

                if (this.OffContent is View offView)
                {
                    offView.IsVisible = true;
                }
                else if (this.OffContent is string)
                {
                    if (this.OffLabel != null)
                    {
                        this.OffLabel.IsVisible = true;
                    }
                }

                VisualStateManager.GoToState(this, IsUncheckedVisualState);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// The OnCheckBox_CheckedChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="CheckedChangedEventArgs"/>.</param>
        private void OnCheckBox_CheckedChanged(object? sender, CheckedChangedEventArgs e)
        {
            CheckBox? s = sender as CheckBox;

            if (s?.IsChecked != this.IsChecked)
            {
                this.IsChecked = s?.IsChecked ?? false;
            }
        }

        /// <summary>
        /// The OnOffBox_ParentChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void OnOffBox_ParentChanged(object? sender, EventArgs e)
        {
            this.InitializeControlTemplate().ConfigureAwait(false);
        }

        #endregion
    }
}
