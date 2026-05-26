// <copyright file="MarqueContainer.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Microsoft.Maui;
    using Microsoft.Maui.Controls;

    [ContentProperty("Content")]
    public partial class MarqueeView : ContentView
    {
        #region Fields

        public static new readonly BindableProperty ContentProperty =
            BindableProperty.Create(
            nameof(Content),
            typeof(View),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnContentPropertyChanged);

        public static readonly BindableProperty IsRunningProperty =
            BindableProperty.Create(
            nameof(IsRunning),
            typeof(bool),
            typeof(MarqueeView),
            defaultValue: default,
            propertyChanged: OnIsRunningPropertyChanged);

        private readonly ScrollView ContentContainer = new ScrollView { Orientation = ScrollOrientation.Horizontal };

        bool isTimerActive = true;

        #endregion

        #region Constructors

        public MarqueeView()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Properties

        public new View? Content
        {
            get
            {
                return (View?)this.GetValue(ContentProperty);
            }
            set
            {
                this.SetValue(ContentProperty, value);
            }
        }

        public bool IsRunning
        {
            get
            {
                return (bool)this.GetValue(IsRunningProperty);
            }

            set
            {
                this.SetValue(IsRunningProperty, value);
            }
        }

        #endregion

        #region Methods

        internal void InitializeComponent()
        {
            var x = this.Content;
        }

        private static void OnContentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            MarqueeView declaringType = (MarqueeView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPropertyChanged((View?)oldValue, (View?)newValue);
                }
            }
        }

        private static void OnIsRunningPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            MarqueeView declaringType = (MarqueeView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsRunningPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        private void InitializeComponent(View? view)
        {
            if (view != null)
            {
                view.SizeChanged += (s, e) =>
                {
                    view.TranslationX = this.ContentContainer.Width;
                };

                this.ContentContainer.Content = view;
                //view.Measure(double.PositiveInfinity, double.PositiveInfinity);
                //view.TranslationX = this.ContentContainer.Width;
                //if (false)
                //{
                //    this.Dispatcher.StartTimer(TimeSpan.FromMilliseconds(10), () =>
                //    {
                //        if (!this.isTimerActive)
                //        {
                //            return false; // Stop the timer
                //        }

                //        MainThread.BeginInvokeOnMainThread(() =>
                //        {
                //            view?.TranslationX -= 5d; //  this.MovementSize;
                //            if (view.TranslationX < -(view.Width / 2))
                //            // if (view.TranslationX < -(view.Width - 5d))
                //            // if (view.TranslationX < -5d)
                //            {
                //                view.TranslationX = this.ContentContainer.Width;
                //            }

                //            if (this.ContentContainer.Width > 0 && Math.Abs(view.TranslationX) > Math.Max(this.ContentContainer.Width + view.Width, view.Width))
                //            //if (this.ContentContainer.Width > 0 && Math.Abs(view.TranslationX) > Math.Max(this.ContentContainer.Width, view.Width))
                //            //if (this.ContentContainer.Width > 0 && Math.Abs(view.TranslationX) > this.ContentContainer.Width - view.Width)
                //            //if (this.ContentContainer.Width > 0 && Math.Abs(view.TranslationX) > view.Width)
                //            {
                //                // view.TranslationX = this.ContentContainer.Width;
                //            }

                //            // return true; // this.IsRunning;
                //        });

                //        return true; // Continue the timer
                //    });
                //}
                base.Content = this.ContentContainer;
            }
        }

        private void OnContentPropertyChanged(View? oldValue, View? newValue)
        {
            // First initialized
            this.InitializeComponent(newValue);
        }

        private async void OnIsRunningPropertyChanged(bool oldValue, bool newValue)
        {
            if (this.Content is View view)
            {
                if (newValue)
                {
                    // View? view = this.Content;

                    //if (view != null)
                    //{
                    //    //animation = new Animation(v => view.TranslationX = v, this.ContentContainer.Width, -(this.ContentContainer.Width + view.Width));
                    //    //animation = new Animation(v => view.TranslationX = v, this.ContentContainer.Width, -(view.Width));
                    //    animation = new Animation(v => view.TranslationX = v, this.ContentContainer.Width, -view.Width);
                    //    /*var*/
                    //    // animation = new Animation(v => view.TranslationX = v, this.ContentContainer.Width, -(view.Width));
                    //    // this.animation = new Animation(v => this.TestMarque.TranslationX = v, 100, -(this.Width + this.TestMarque.Width));
                    //    animation.Commit(this, "SimpleAnimation", 16, 6000,
                    //        Easing.Linear, finished: (v, c) => view.TranslationX = this.Width, () => true);
                    //}
                    this.Dispatcher.StartTimer(TimeSpan.FromMilliseconds(10), () =>
                    {
                        if (!this.IsRunning)
                        {
                            view.TranslationX = this.ContentContainer.Width;
                            return false; // Stop the timer
                        }

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            view?.TranslationX -= 5d; //  this.MovementSize;
                            if (view?.TranslationX < -(view?.Width / 2))
                            {
                                view.TranslationX = this.ContentContainer.Width;
                            }
                        });

                        return true; // Continue the timer
                    });

                }
                //else
                //{
                //    view.TranslationX = this.ContentContainer.Width;
                //    //this.isTimerActive = false;
                //    //this.AbortAnimation("SimpleAnimation");
                //}
            }
        }

        #endregion
    }
}
