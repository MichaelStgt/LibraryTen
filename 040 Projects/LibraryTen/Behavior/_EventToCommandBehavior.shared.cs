using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Windows.Input;
using CommunityToolkit.Maui.Converters;

namespace LibraryTen.Behaviors;

/// <summary>
/// The <see cref="EventToCommandBehavior"/> is a behavior that allows the user to invoke a <see cref="ICommand"/> through an event. It is designed to associate Commands to events exposed by controls that were not designed to support Commands. It allows you to map any arbitrary event on a control to a Command.
/// </summary>
public partial class EventToCommandBehavior : BaseBehavior<VisualElement>
{
    readonly MethodInfo eventHandlerMethodInfo = typeof(EventToCommandBehavior).GetTypeInfo().GetDeclaredMethod(nameof(OnTriggerHandled)) ?? throw new InvalidOperationException($"Cannot find method {nameof(OnTriggerHandled)}");

    Delegate? eventHandler;

    EventInfo? eventInfo;

    private string eventName = string.Empty;

    /// <summary>
    /// The name of the event that should be associated with <see cref="Command"/>. This is bindable property.
    /// </summary>
    // [BindableProperty(PropertyChangedMethodName = nameof(OnEventNamePropertyChanged))]
    public string? EventName
    {
        get;
        set;
    }

    /// <summary>
    /// The Command that should be executed when the event configured with <see cref="EventName"/> is triggered. This is a bindable property.
    /// </summary>
    // [BindableProperty]
    public ICommand? Command
    {
        get; set;
    }

    /// <summary>
    /// An optional parameter to forward to the <see cref="Command"/>. This is a bindable property.
    /// </summary>
    // [BindableProperty]
    public object? CommandParameter
    {
        get; set;
    }

    /// <summary>
    /// An optional <see cref="ICommunityToolkitValueConverter"/> that can be used to convert <see cref="EventArgs"/> values, associated with the event configured with <see cref="EventName"/>, to values passed into the <see cref="Command"/>. This is a bindable property.
    /// </summary>
    // [BindableProperty]
    public IValueConverter? EventArgsConverter
    {
        get; set;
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
        => ((EventToCommandBehavior)bindable).RegisterEvent();

    void RegisterEvent()
    {
        this.UnregisterEvent();

        var eventName = this.EventName;
        if (this.View is null || string.IsNullOrWhiteSpace(eventName))
        {
            return;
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