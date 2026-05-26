// <copyright file="CustomCollectionView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System;
    using System.Linq;
    using Microsoft.Maui.Controls;

    /// <summary>
    /// The custom collection view.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
    public partial class CustomCollectionView : Microsoft.Maui.Controls.CollectionView
    {
        #region Fields

        /// <summary>
        /// Defines the children.
        /// </summary>
        private List<VisualElement> children = new List<VisualElement>();

        /// <summary>
        /// Defines the LongPressedGroups.
        /// </summary>
        private List<object> longPressedGroups = new List<object>();

        /// <summary>
        /// Defines the LongPressedVisuals.
        /// </summary>
        private List<View> longPressedVisuals = new List<View>();

        /// <summary>
        /// Defines the SelectedGroups.
        /// </summary>
        private List<object> selectedGroups = new List<object>();

        /// <summary>
        /// Defines the SelectedGroupVisuals.
        /// </summary>
        private List<View> selectedGroupVisuals = new List<View>();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomCollectionView"/> class.
        /// </summary>
        public CustomCollectionView()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Children.
        /// </summary>
        internal List<VisualElement> Children
        {
            get
            {
                return this.children;
            }
        }

        //internal async void OnGroupSelectionChanged(System.Collections.IEnumerable ie)
        //{
        //    foreach (var popOver in ie)
        //    {
        //        View y = (View)this.Children.FirstOrDefault(w => w.BindingContext == popOver);

        //        await Application.Current.Dispatcher.DispatchAsync(() =>
        //        {
        //            if (y != null)
        //            {
        //                y.IsVisible = !y.IsVisible;
        //                y.Margin = new Thickness(0);

        //                if (!y.IsVisible)
        //                {
        //                    y.HeightRequest = 0;
        //                    y.InvalidateMeasure();
        //                }
        //                else
        //                {
        //                    y.HeightRequest = -1;
        //                    y.InvalidateMeasure();
        //                }
        //            }
        //        });
        //    }
        //}

        ///// <summary>
        ///// The OnGroupSelectionChanged.
        ///// </summary>
        ///// <param name="parameter">The parameter<see cref="object"/>.</param>
        //private void OnGroupSelectionChanged(object? parameter)
        //{
        //    if (this.GroupSelectionChangedCommand?.CanExecute(parameter) == true)
        //    {
        //        this.GroupSelectionChangedCommand?.Execute(parameter);
        //    }
        //}

        // public bool IsLongPressedItemEnabled = false;

        /// <summary>
        /// Gets a value indicating whether ItemsSelected.
        /// </summary>
        private bool ItemsSelected => this.SelectedItems?.Count > 0;

        #endregion

        #region Methods

        /// <summary>
        /// On child added.
        /// </summary>
        /// <param name="child">The child.</param>
        protected override void OnChildAdded(Element child)
        {
            if (child is VisualElement ve)
            {
                this.Children.Add(ve);
            }

            base.OnChildAdded(child);

            if (child is View view)
            {
                LibraryTen.Behaviors.TouchBehavior touchBehavior = new LibraryTen.Behaviors.TouchBehavior
                {
                    LongPressDuration = this.LongPressDuration
                };

                if (child.BindingContext is System.Collections.IEnumerable ie || child.BindingContext is IGrouping<string, object> group)
                {
                    touchBehavior.LongPressCommand = new Command(
                        execute: () =>
                        {
                            if (this.SelectedGroup == child.BindingContext)
                            {
                                this.SelectedGroup = null;
                            }
                            else
                            {
                                this.SelectedGroup = child.BindingContext;
                            }

                            this.OnGroupLongPressed(child.BindingContext, view);
                        },
                        canExecute: () =>
                        {
                            return true;
                        });

                    touchBehavior.LongPressCommandParameter = child.BindingContext;

                    touchBehavior.Command = new Command(
                        execute: () =>
                        {
                            if (this.SelectedGroup == child.BindingContext)
                            {
                                this.SelectedGroup = null;
                            }
                            else
                            {
                                this.SelectedGroup = child.BindingContext;
                            }

                            this.OnGroupSelectionChanged(child.BindingContext, view);
                        },
                        canExecute: () =>
                        {
                            return true;
                        });

                    touchBehavior.CommandParameter = child.BindingContext;

                    if (view.Behaviors.Count == 0)
                    {
                        view.Behaviors.Add(touchBehavior);
                    }

                    // We do nothing here on Group Selection as everything related to the
                    // UI is slow and does not work correct as not all items are loaded
                }
                else
                {
                    // view.Margin = new Thickness(0, 0, 0, 0);

                    touchBehavior.Command = new Command(
                    execute: () =>
                    {
                        this.OnItemSelected(child.BindingContext/*, view*/);
                    },
                    canExecute: () =>
                    {
                        return true;
                    });


                    // touchBehavior.CommandParameter = child.BindingContext;

                    touchBehavior.LongPressCommand = new Command(() =>
                    {
                        this.OnItemLongPressed(child.BindingContext, view);
                    });

                    touchBehavior.LongPressCommandParameter = child.BindingContext;
                    // touchBehavior.LongPressDuration = this.LongPressDuration;
                    view.Behaviors.Add(touchBehavior);
                    // todo: Add Properties for the Different States (Hover, Pressed and so on)
                    // touchBehavior.HoveredBackgroundColor = Colors.Red;

                    // touchBehavior.PressedBackgroundColor = Colors.Green/*.SetOpacity(0.1f)*/;
                    // touchBehavior.DefaultBackgroundColor = Colors.Blue;

                    //if (this.HoveredBackgroundColor != default)
                    //{
                    //    touchBehavior.HoveredBackgroundColor = this.HoveredBackgroundColor.SetOpacity(this.HoveredColorOpacity.ConvertTo<float>()); // Colors.Red.SetOpacity(0.4f);
                    //}

                    //touchBehavior.HoveredAnimationDuration = this.HoveredAnimationDuration;

                    //// touchBehavior.HoveredAnimationDuration = 100;
                    //touchBehavior.HoveredAnimationEasing = this.HoveredAnimationEasing; // Easing.CubicInOut;
                    //touchBehavior.HoveredScale = this.HoveredScale; // 0.97d;
                }
            }
        }

        /// <summary>
        /// The OnChildRemoved.
        /// </summary>
        /// <param name="child">The child<see cref="Element"/>.</param>
        /// <param name="oldLogicalIndex">The oldLogicalIndex<see cref="int"/>.</param>
        protected override void OnChildRemoved(Element child, int oldLogicalIndex)
        {
            base.OnChildRemoved(child, oldLogicalIndex);

            if (child is VisualElement ve)
            {
                this.Children.Remove(ve);
            }
        }

        // private List<View> LongPressedVisuals = new List<View>();
        // const string longPressed = "LongPressed";

        /// <summary>
        /// The OnGroupLongPressed.
        /// </summary>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="view">The view<see cref="View"/>.</param>
        private void OnGroupLongPressed(object? parameter, View view)
        {
            if (this.GroupLongPressedCommand?.CanExecute(parameter) == true)
            {
                this.GroupLongPressedCommand?.Execute(parameter);
            }

            // if (this.longPressedGroups.Contains(parameter))
            // {
            //    this.longPressedGroups.Remove(parameter);
            //    this.longPressedVisuals.Remove(view);
            //    VisualStateManager.GoToState(view, VisualStateManager.CustomVisualStates.Normal);
            // }
            // else
            // {
            //    this.longPressedGroups.Add(parameter);
            //    this.longPressedVisuals.Add(view);
            //    // var popOver = VisualStateManager.GetVisualStateGroups(view);
            //    VisualStateManager.GoToState(view, CustomCollectionViewStates.LongPressed);
            // }

            if (parameter is not null && this.longPressedGroups.Remove(parameter))
            {
                this.longPressedVisuals.Remove(view);
                VisualStateManager.GoToState(view, VisualStateManager.CommonStates.Normal);
            }
            else if (parameter is not null)
            {
                this.longPressedGroups.Add(parameter);
                this.longPressedVisuals.Add(view);
                VisualStateManager.GoToState(view, CustomCollectionViewStates.LongPressed);
            }
            // this.InvalidateMeasure();
            // this.InvalidateMeasureOverride();
        }

        /// <summary>
        /// The OnGroupSelectionChanged.
        /// </summary>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="view">The view<see cref="View"/>.</param>
        private void OnGroupSelectionChanged(object? parameter, View view)
        {
            if (this.GroupSelectionChangedCommand?.CanExecute(parameter) == true)
            {
                this.GroupSelectionChangedCommand?.Execute(parameter);
            }

            // if (this.selectedGroups.Contains(parameter))
            // {
            //    this.selectedGroups.Remove(parameter);
            //    this.selectedGroupVisuals.Remove(view);
            //    VisualStateManager.GoToState(view, VisualStateManager.CustomVisualStates.Normal);
            // }
            // else
            // {
            //    this.selectedGroups.Add(parameter);
            //    this.selectedGroupVisuals.Add(view);
            //    VisualStateManager.GoToState(view, VisualStateManager.CustomVisualStates.Selected);
            // }

            if (parameter != null && this.selectedGroups.Remove(parameter))
            {
                // this.selectedGroups.Remove(parameter);
                this.selectedGroupVisuals.Remove(view);
                VisualStateManager.GoToState(view, VisualStateManager.CommonStates.Normal);
            }
            else if (parameter != null)
            {
                this.selectedGroups.Add(parameter);
                this.selectedGroupVisuals.Add(view);
                VisualStateManager.GoToState(view, VisualStateManager.CommonStates.Selected);
            }

            // #if ANDROID
            //            AndroidX.RecyclerView.Widget.RecyclerView rv = this.Handler.PlatformView as AndroidX.RecyclerView.Widget.RecyclerView;
            //            Microsoft.Maui.Controls.LinearItemsLayout lil = this.Handler.PlatformView as Microsoft.Maui.Controls.LinearItemsLayout;
            //            if (rv != null)
            //            {
            //                rv.Invalidate();
            //            }
            //            var popOver = this.Handler.PlatformView;
            //            if (popOver != null)
            //            {
            //                // popOver.
            //            }
            // #endif

        }

        /// <summary>
        /// The OnHeaderSelected.
        /// </summary>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        private void OnItemSelected(object? parameter/*, View visualChild*/)
        {
            try
            {
                if (this.SelectionMode == SelectionMode.Single)
                {
                    this.Children.ForEach(fe => VisualStateManager.GoToState((VisualElement)fe, VisualStateManager.CommonStates.Normal));

                    if (this.SelectedItem != parameter)
                    {
                        this.SelectedItem = parameter;
                    }
                }
                else if (this.SelectionMode == SelectionMode.Multiple)
                {
                    // bool itemSelected = false;
#if ANDROID
                    // Todo: Check why this is different on Android
                    if (this.SelectionChangedCommand != null)
                    {
                        if (this.SelectionChangedCommand.CanExecute(parameter))
                        {
                            this.SelectionChangedCommand.Execute(parameter);
                            this.SelectedItems.Remove(parameter);
                            this.SelectedItems.Clear();
                        }
                    }

                    return;
#else


                    bool itemSelected = this.SelectedItems.Any(a => a == parameter);
                    if (itemSelected)
                    {
                        // VisualStateManager.GoToState(visualChild, VisualStateManager.CustomVisualStates.Normal);
                        if (this.ItemsSelected)
                        {
                            this.SelectedItems.Remove(parameter);
                        }
                        else
                        {
                            this.SelectedItem = null;
                        }
                    }
                    else
                    {
                        if (this.ItemsSelected)
                        {
                            this.SelectedItems.Add(parameter);
                        }
                        else
                        {
                            this.SelectedItem = parameter;
                        }
                    }
#endif
                }
            }
            catch (Exception)
            {
                throw;
            }

            this.OnPropertyChanged(nameof(this.SelectedItem));
        }

        #endregion
    }
}
