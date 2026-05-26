// <copyright file="TouchBehavior.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using LibraryTen.Core;
using LibraryTen.Extensions;

/// <summary>
/// <see cref="PlatformBehavior{TView,TPlatformView}"/> that adds additional actions for user interactions 
/// </summary>
public partial class TouchBehavior : BasePlatformBehavior<VisualElement>
{


    #region IsEnabledProperty

    /// <summary>
    /// Defines the IsEnabledProperty.
    /// </summary>
    public static readonly BindableProperty IsEnabledProperty =
        BindableProperty.Create(
        nameof(IsEnabled),
        typeof(bool),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.IsEnabled,
        propertyChanged: OnIsEnabledPropertyChanged);

    /// <summary>
    /// Gets or sets the IsEnabled.
    /// </summary>
    public bool IsEnabled
    {
        get
        {
            return (bool)this.GetValue(IsEnabledProperty);
        }

        set
        {
            this.SetValue(IsEnabledProperty, value);
        }
    }

    /// <summary>
    /// The OnIsEnabledPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnIsEnabledPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnIsEnabledPropertyChanged((bool)oldValue, (bool)newValue);
            }
        }
    }

    /// <summary>
    /// The OnIsEnabledPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="bool" /></param>
    /// <param name="newValue">The newValue<see cref="bool" /></param>
    private void OnIsEnabledPropertyChanged(bool oldValue, bool newValue)
    {
    }

    #endregion IsEnabled


    ///// <summary>
    ///// Gets or sets a value indicating whether the behavior is enabled.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.IsEnabled)]
    //public partial bool IsEnabled
    //{
    //    get; set;
    //}

    /// <summary>
    /// The visual state for when the <see cref="TouchState"/> is <see cref="TouchState.Default"/>.
    /// </summary>
    public const string UnpressedVisualState = "Unpressed";

    /// <summary>
    /// The visual state for when the <see cref="TouchState"/> is <see cref="TouchState.Pressed"/>.
    /// </summary>
    public const string PressedVisualState = "Pressed";

    /// <summary>
    /// The visual state for when the <see cref="HoverState"/> is <see cref="HoverState.Hovered"/>.
    /// </summary>
    public const string HoveredVisualState = "Hovered";

    readonly WeakEventManager weakEventManager = new();
    readonly GestureManager gestureManager = new();

    /// <summary>
    /// Fires when <see cref="CurrentTouchStatus"/> changes.
    /// </summary>
    public event EventHandler<TouchStatusChangedEventArgs> CurrentTouchStatusChanged
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when <see cref="CurrentTouchState"/> changes.
    /// </summary>
    public event EventHandler<TouchStateChangedEventArgs> CurrentTouchStateChanged
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when <see cref="CurrentInteractionStatus"/> changes.
    /// </summary>
    public event EventHandler<TouchInteractionStatusChangedEventArgs> InteractionStatusChanged
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when <see cref="CurrentHoverStatus"/> changes.
    /// </summary>
    public event EventHandler<HoverStatusChangedEventArgs> HoverStatusChanged
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when <see cref="CurrentHoverState"/> changes.
    /// </summary>
    public event EventHandler<HoverStateChangedEventArgs> HoverStateChanged
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when a touch gesture has completed.
    /// </summary>
    public event EventHandler<TouchGestureCompletedEventArgs> TouchGestureCompleted
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }

    /// <summary>
    /// Fires when a long press gesture has completed.
    /// </summary>
    public event EventHandler<LongPressCompletedEventArgs> LongPressCompleted
    {
        add => this.weakEventManager.AddEventHandler(value);
        remove => this.weakEventManager.RemoveEventHandler(value);
    }




    internal bool CanExecute => this.IsEnabled
        && this.Element?.IsEnabled is true
        && (this.Command?.CanExecute(this.CommandParameter) ?? true);

    internal VisualElement? Element
    {
        get => this.View;
        set
        {
            if (this.View is not null)
            {
                this.gestureManager.Reset();
                this.SetChildrenInputTransparent(false);
            }
            this.gestureManager.AbortAnimations(this, CancellationToken.None).SafeFireAndForget<TaskCanceledException>(ex => Trace.WriteLine(ex));
            this.View = value;

            if (value is not null)
            {
                this.SetChildrenInputTransparent(this.ShouldMakeChildrenInputTransparent);
                this.ForceUpdateState(CancellationToken.None, false).SafeFireAndForget<TaskCanceledException>(ex => Trace.WriteLine(ex));
            }
        }
    }
}