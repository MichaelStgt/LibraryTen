// <copyright file="EventToCommandBehavior.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using System.Globalization;
using System.Reflection;
using System.Windows.Input;

/// <summary>
/// The <see cref="EventToCommandBehavior"/> is a behavior that allows the user to invoke a <see cref="ICommand"/> through an event. It is designed to associate Commands to events exposed by controls that were not designed to support Commands. It allows you to map any arbitrary event on a control to a Command.
/// </summary>
public partial class EventToCommandBehavior : BaseBehavior<VisualElement>
{
    readonly MethodInfo eventHandlerMethodInfo = typeof(EventToCommandBehavior).GetTypeInfo().GetDeclaredMethod(nameof(OnTriggerHandled)) ?? throw new InvalidOperationException($"Cannot find method {nameof(OnTriggerHandled)}");

    Delegate? eventHandler;

    EventInfo? eventInfo;

    /// <summary>
    /// Defines the EventNameProperty.
    /// </summary>
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(
        nameof(EventName),
        typeof(string),
        typeof(EventToCommandBehavior),
        defaultValue: default,
        propertyChanged: OnEventNamePropertyChanged);

    /// <summary>
    /// Gets or sets the EventName.
    /// </summary>
    public string EventName
    {
        get
        {
            return (string)this.GetValue(EventNameProperty);
        }

        set
        {
            this.SetValue(EventNameProperty, value);
        }
    }

    /// <summary>
    /// Defines the CommandProperty.
    /// </summary>
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
        nameof(Command),
        typeof(ICommand),
        typeof(EventToCommandBehavior),
        defaultValue: default);

    /// <summary>
    /// Gets or sets the Command.
    /// </summary>
    public ICommand Command
    {
        get
        {
            return (ICommand)this.GetValue(CommandProperty);
        }

        set
        {
            this.SetValue(CommandProperty, value);
        }
    }

    /// <summary>
    /// Defines the CommandParameterProperty.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
        nameof(CommandParameter),
        typeof(object),
        typeof(EventToCommandBehavior),
        defaultValue: default);

    /// <summary>
    /// Gets or sets the CommandParameter.
    /// </summary>
    public object CommandParameter
    {
        get
        {
            return (object)this.GetValue(CommandParameterProperty);
        }

        set
        {
            this.SetValue(CommandParameterProperty, value);
        }
    }

    /// <summary>
    /// Defines the EventArgsConverterProperty.
    /// </summary>
    public static readonly BindableProperty EventArgsConverterProperty =
        BindableProperty.Create(
        nameof(EventArgsConverter),
        typeof(IValueConverter),
        typeof(EventToCommandBehavior),
        defaultValue: default);

    /// <summary>
    /// Gets or sets the EventArgsConverter.
    /// </summary>
    public IValueConverter EventArgsConverter
    {
        get
        {
            return (IValueConverter)this.GetValue(EventArgsConverterProperty);
        }

        set
        {
            this.SetValue(EventArgsConverterProperty, value);
        }
    }

    /// <inheritdoc/>
    protected override void OnAttachedTo(VisualElement bindable)
    {
        base.OnAttachedTo(bindable);
        this.RegisterEvent();
    }

    /// <inheritdoc/>
    protected override void OnDetachingFrom(VisualElement bindable)
    {
        this.UnregisterEvent();
        base.OnDetachingFrom(bindable);
    }

    static void OnEventNamePropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((EventToCommandBehavior)bindable).RegisterEvent();
    }

    void RegisterEvent()
    {
        this.UnregisterEvent();

        var eventName = this.EventName;
        if (this.View is null || string.IsNullOrWhiteSpace(eventName))
        {
            return;
        }

        if (this.View.BindingContext == null)
        {
            Debug.WriteLine($"{nameof(EventToCommandBehavior)}: The BindingContext is null. Event registration deferred.");
        }

        this.eventInfo = this.View.GetType().GetRuntimeEvent(eventName) ??
            throw new ArgumentException($"{nameof(EventToCommandBehavior)}: Couldn't resolve the event.", nameof(this.EventName));

        ArgumentNullException.ThrowIfNull(this.eventInfo.EventHandlerType);
        ArgumentNullException.ThrowIfNull(this.eventHandlerMethodInfo);

        this.eventHandler = this.eventHandlerMethodInfo.CreateDelegate(this.eventInfo.EventHandlerType, this) ??
            throw new ArgumentException($"{nameof(EventToCommandBehavior)}: Couldn't create event handler.", nameof(this.EventName));

        this.eventInfo.AddEventHandler(this.View, this.eventHandler);
    }

    void UnregisterEvent()
    {
        if (this.eventInfo is not null && this.eventHandler is not null)
        {
            this.eventInfo.RemoveEventHandler(this.View, this.eventHandler);
        }

        this.eventInfo = null;
        this.eventHandler = null;
    }

    /// <summary>
    /// Virtual method that executes when a Command is invoked
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="eventArgs"></param>
    [Microsoft.Maui.Controls.Internals.Preserve(Conditional = true)]
    protected virtual void OnTriggerHandled(object? sender = null, object? eventArgs = null)
    {
        var parameter = this.CommandParameter
            ?? this.EventArgsConverter?.Convert(eventArgs, typeof(object), null, CultureInfo.InvariantCulture);

        var command = this.Command;
        if (command?.CanExecute(parameter) ?? false)
        {
            command.Execute(parameter);
        }
    }
}
