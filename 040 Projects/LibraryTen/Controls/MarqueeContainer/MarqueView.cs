// <copyright file="MarqueView.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls;

using Microsoft.Maui.Controls;

public class MarqueeView : ContentView
{
    private readonly Grid contentContainer = new();

    public static readonly BindableProperty IsRunningProperty =
        BindableProperty.Create(nameof(IsRunning), typeof(bool), typeof(MarqueeView), false, propertyChanged: OnIsRunningChanged);

    public bool IsRunning
    {
        get => (bool)this.GetValue(IsRunningProperty);
        set => this.SetValue(IsRunningProperty, value);
    }

    public static readonly BindableProperty SpeedProperty =
        BindableProperty.Create(nameof(Speed), typeof(double), typeof(MarqueeView), 100.0);

    public double Speed
    {
        get => (double)this.GetValue(SpeedProperty);
        set => this.SetValue(SpeedProperty, value);
    }

    public MarqueeView()
    {
        // Simple internal structure
        base.Content = this.contentContainer;
        this.Unloaded += (s, e) => this.StopAnimation();
    }

    protected override void OnChildAdded(Element child)
    {
        if (child == this.contentContainer)
        {
            base.OnChildAdded(child);
            return;
        }

        if (child is View view)
        {
            this.Dispatcher.Dispatch(() =>
            {
                this.contentContainer.Children.Clear();
                this.contentContainer.Children.Add(view);
                view.TranslationX = this.Width;
                if (this.IsRunning)
                {
                    this.StartAnimation();
                }
            });
        }
    }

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

    private void StartAnimation()
    {
        if (this.contentContainer.Children.Count == 0)
        {
            return;
        }

        var view = this.contentContainer.Children[0] as View;
        if (view == null || this.Width <= 0)
        {
            return;
        }

        this.AbortAnimation("MarqueeAnimation");

        // Use Measure to find the real size of the Label/Content
        var measure = view.Measure(double.PositiveInfinity, this.Height > 0 ? this.Height : double.PositiveInfinity);
        double contentWidth = measure.Width;

        //// DEVELOPER WARNING LOGIC
        //CheckForLayoutIssues(contentWidth);

        var animation = new Animation(v => view.TranslationX = v, this.Width, -contentWidth);
        animation.Commit(this, "MarqueeAnimation", 16, this.GetDuration(contentWidth), Easing.Linear, repeat: () => this.IsRunning);
    }

    //private void CheckForLayoutIssues(double contentWidth)
    //{
    //    // If we are in a Centered Grid or Auto-column, 
    //    // this.Width might be smaller than the Window width.
    //    var windowWidth = Application.Current?.MainPage?.Width ?? 0;

    //    if (this.Width < windowWidth && contentWidth > this.Width)
    //    {
    //        Debug.WriteLine("************************************************************");
    //        Debug.WriteLine($"[MarqueeView Warning]: Control width ({this.Width}) is smaller than window width.");
    //        Debug.WriteLine("Content may 'leak' outside the control bounds on some platforms.");
    //        Debug.WriteLine("Consider using HorizontalOptions='Fill' or a fixed WidthRequest.");
    //        Debug.WriteLine("************************************************************");
    //    }
    //}

    private uint GetDuration(double contentWidth)
    {
        double totalDistance = this.Width + contentWidth;
        return (uint)((totalDistance / this.Speed) * 1000);
    }

    private void StopAnimation()
    {
        this.AbortAnimation("MarqueeAnimation");
        if (this.contentContainer.Children.Count > 0 && this.contentContainer.Children[0] is View view)
        {
            view.TranslationX = this.Width;
        }
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width > 0 && this.IsRunning)
        {
            this.StartAnimation();
        }
    }
}