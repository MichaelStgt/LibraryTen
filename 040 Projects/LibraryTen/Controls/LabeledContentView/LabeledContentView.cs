// <copyright file="LabeledContentView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.ComponentModel;

    /// <summary>
    /// Defines the <see cref="LabeledContentView" />.
    /// </summary>
    // [ContentProperty("Content")]
    [ContentProperty(nameof(Content))]
    public partial class LabeledContentView : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the ContentContainer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Grid ContentContainer = new Grid();

        /// <summary>
        /// Defines the ContentBorder.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Border ContentBorder = new Border();

        /// <summary>
        /// Defines the TitleLabel.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Label TitleLabel = new Label();

        /// <summary>
        /// Defines the TitleLabel.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly Label MaxLengthHintLabel = new Label();

        /// <summary>
        /// Defines the ValidationErrorLabel.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private readonly ValidationErrorLabel ValidationErrorLabel = new ValidationErrorLabel();

        /// <summary>
        /// Defines the OriginalContent.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        private View? OriginalContent;

        /// <summary>
        /// Defines the originalMargin.
        /// </summary>
        private Thickness originalMargin;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LabeledContentView"/> class.
        /// </summary>
        public LabeledContentView()
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// The InitializeComponent.
        /// </summary>
        /// <param name="view">The view<see cref="View"/>.</param>
        private void InitializeComponent(View? view)
        {
            this.OriginalContent = view;

            if (this.ContentContainer.Children.Count > 0)
            {
                this.ContentContainer.Children.Clear();
            }

            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
            this.ContentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            this.ContentBorder.Stroke = this.Stroke;
            this.ContentBorder.StrokeShape = this.StrokeShape;
            this.ContentBorder.StrokeThickness = this.StrokeThickness;
            this.ContentBorder.SetValue(Grid.RowProperty, 1);
            this.ContentBorder.SetValue(Grid.ColumnProperty, 0);
            this.ContentBorder.SetValue(Grid.ColumnSpanProperty, 2);

            if (view != null)
            {
                if (this.ResetContentMargin != default)
                {
                    this.originalMargin = view.Margin;
                    view.Margin = new Thickness(0);
                }

                this.ContentBorder.Content = view;
                // if (view is Editor e)
                // {
                //    if (e.maxLength != default)
                //    {
                //    }
                // }

                if (view is Microsoft.Maui.Controls.InputView ie)
                {
                    if (this.FocusedStroke != default)
                    {
                        ie.Focused += (s, e) =>
                        {
                            this.ContentBorder.Stroke = this.FocusedStroke;
                            // this.ContentBorder.Stroke = Colors.FocusedStroke;
                        };
                        ie.Unfocused += (s, e) =>
                        {
                            this.ContentBorder.Stroke = this.Stroke;
                        };
                    }

                    if (ie.MaxLength != int.MaxValue)
                    {
                        this.SetMaxLengthHint(ie);

                        ie.TextChanged += this.InputView_TextChanged;
                        this.MaxLengthHintLabel.SetValue(Grid.RowProperty, 0);
                        this.MaxLengthHintLabel.SetValue(Grid.ColumnProperty, 1);
                        this.MaxLengthHintLabel.HorizontalOptions = LayoutOptions.End;
                        this.MaxLengthHintLabel.HorizontalTextAlignment = TextAlignment.End;
                        this.ContentContainer.Children.Add(this.MaxLengthHintLabel);
                    }
                }
            }
            //else
            //{
            //    if (Debugger.IsAttached)
            //    {
            //        Debug.WriteLine(string.Empty);
            //    }
            //}

            this.ContentContainer.Children.Add(this.ContentBorder);

            this.TitleLabel.Text = this.Title;
            this.TitleLabel.IsVisible = this.Title != default;
            this.TitleLabel.SetValue(Grid.RowProperty, 0);
            this.TitleLabel.SetValue(Grid.ColumnProperty, 0);
            this.TitleLabel.SetValue(Grid.ColumnSpanProperty, 2);

            this.ContentContainer.Children.Add(this.TitleLabel);

            this.ValidationErrorLabel.SetValue(Grid.RowProperty, 2);
            this.ValidationErrorLabel.SetValue(Grid.ColumnProperty, 0);
            this.ValidationErrorLabel.SetValue(Grid.ColumnSpanProperty, 2);

            // Bind ValidationErrorLabel properties to LabeledContentView properties
            this.ValidationErrorLabel.SetBinding(ValidationErrorLabel.PropertyNameProperty, new Binding(nameof(this.PropertyName), source: this));
            this.ValidationErrorLabel.SetBinding(ValidationErrorLabel.ErrorColorProperty, new Binding(nameof(this.ErrorColor), source: this));
            this.ValidationErrorLabel.SetBinding(Label.TextColorProperty, new Binding(nameof(this.ValidationErrorTextColor), source: this));
            this.ValidationErrorLabel.SetBinding(Label.FontSizeProperty, new Binding(nameof(this.ValidationErrorFontSize), source: this));
            this.ValidationErrorLabel.SetBinding(BindableObject.BindingContextProperty, new Binding(nameof(this.BindingContext), source: this));
            this.ValidationErrorLabel.RelatedView = this.ContentBorder;

            this.ContentContainer.Children.Add(this.ValidationErrorLabel);

            base.Content = this.ContentContainer;
        }

        /// <summary>
        /// The max length hint color.
        /// </summary>
        private Color? maxLengthHintColor;

        /// <summary>
        /// Inputs view text changed.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void InputView_TextChanged(object? sender, TextChangedEventArgs e)
        {
            InputView? iv = sender as InputView;
            if (iv != null)
            {
                this.SetMaxLengthHint(iv);
            }

            //return;
            //if (iv != null)
            //{
            //    if (iv.MaxLength == iv.Text?.Length)
            //    {
            //        this.maxLengthHintColor = this.MaxLengthHintLabel.TextColor;
            //        this.MaxLengthHintLabel.TextColor = Colors.Red;
            //    }
            //    else
            //    {
            //        this.MaxLengthHintLabel.TextColor = this.maxLengthHintColor;
            //    }

            //    this.MaxLengthHintLabel.Text = $"{iv.Text?.Length}/{iv.MaxLength}";
            //}
        }
        /// <summary>
        /// Set max length hint.
        /// </summary>
        /// <param name="iv">The iv.</param>
        internal void SetMaxLengthHint(InputView? iv)
        {
            if (iv != null)
            {
                if (iv.Text?.Length >= iv.MaxLength)
                {
                    this.maxLengthHintColor = this.MaxLengthHintLabel.TextColor;
                    this.MaxLengthHintLabel.TextColor = Colors.Red;
                }
                else
                {
                    this.MaxLengthHintLabel.TextColor = this.maxLengthHintColor;
                }

                this.MaxLengthHintLabel.Text = $"{iv.Text?.Length}/{iv.MaxLength}";
            }
        }
        #endregion
    }
}
