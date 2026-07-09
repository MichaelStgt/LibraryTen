// <copyright file="Expander.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="Expander" />.
    /// </summary>
    [ContentProperty(nameof(Content))]
    public partial class Expander : ContentView
    {
        #region Fields

        /// <summary>
        /// Defines the ContentBorder.
        /// </summary>
        internal readonly Border ContentBorder = new Border();

        /// <summary>
        /// Defines the ContentContainer.
        /// </summary>
        internal readonly Grid ContentContainer = new Grid();

        /// <summary>
        /// Defines the HeaderContainer.
        /// </summary>
        internal readonly Grid HeaderContainer = new Grid();
        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Expander"/> class.
        /// </summary>
        public Expander()
        {
            this.ContentContainer = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto),
                },
            };

            this.HeaderTapGestureRecognizer.Command = new Command(() =>
            {
                this.IsExpanded = !this.IsExpanded;

                if (this.Command?.CanExecute(this.CommandParameter) ?? false)
                {
                    this.Command.Execute(this.CommandParameter);
                }

                this.ExpandedChanged?.Invoke(this, new ExpandedChangedEventArgs(this.IsExpanded));
            });

            this.HeaderContainer.GestureRecognizers.Add(this.HeaderTapGestureRecognizer);
            this.HeaderContainer.IsClippedToBounds = true;
            this.ContentContainer.SetRow(this.HeaderContainer, this.Direction == ExpandDirection.Down ? 0 : 1);
            this.ContentContainer.Add(this.HeaderContainer);

            this.ContentBorder.Stroke = this.Stroke;
            this.ContentBorder.StrokeThickness = this.StrokeThickness;
            this.ContentBorder.StrokeShape = this.StrokeShape ?? new Microsoft.Maui.Controls.Shapes.Rectangle();

            this.ContentBorder.Content = this.ContentContainer;

            base.Content = this.ContentBorder;
        }

        #endregion

        #region Events

        /// <summary>
        /// Defines the ExpandedChanged.
        /// </summary>
        public event EventHandler<ExpandedChangedEventArgs>? ExpandedChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the HeaderTapGestureRecognizer.
        /// </summary>
        internal TapGestureRecognizer HeaderTapGestureRecognizer { get; } = new();

        #endregion

        private void Expander_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(this.IsEnabled))
            {
                if (this.IsEnabled)
                {
                    VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Normal);
                }
                else
                {
                    VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Disabled);
                }
            }

            //if (e.PropertyName == nameof(this.Stroke))
            //{
            //    // Debug.WriteLine($"Stoke Property is Set to {((SolidColorBrush)this.Stroke).Color.ToHex()}");
            //    this.ContentBorder.Stroke = this.Stroke;
            //    // this.Stroke = this.Stroke;
            //}

            //if (e.PropertyName == nameof(this.Background))
            //{
            //    // Debug.WriteLine($"Stoke Property is Set to {((SolidColorBrush)this.Background).Color.ToHex()}");
            //    this.Header.Background = this.Background;
            //    // this.ContentBorder.Background = this.Background;
            //    // this.Stroke = this.Stroke;
            //}
        }
    }
}
