// <copyright file="EventToCommandBehaviorGeneric.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using System.Globalization;

/// <summary>
/// This <see cref="EventToCommandBehavior"/> cast the sender object to a specific type defined by the user.
/// </summary>
/// <typeparam name="TType">The type that you want to receive in your <see cref="Microsoft.Maui.Controls.Command"/> </typeparam>
public sealed partial class EventToCommandBehavior<TType> : EventToCommandBehavior
{
    /// <inheritdoc/>
    protected override void OnTriggerHandled(object? sender = null, object? eventArgs = null)
    {
        var parameter = this.CommandParameter
            ?? this.EventArgsConverter?.Convert(eventArgs, typeof(object), null, CultureInfo.InvariantCulture)
            ?? eventArgs;

        if (parameter is not TType)
        {
            // changing it to the default value to avoid a cast exception
            parameter = default(TType);
        }

        var command = this.Command;
        if (command?.CanExecute(parameter) ?? false)
        {
            command.Execute(parameter);
        }
    }
}