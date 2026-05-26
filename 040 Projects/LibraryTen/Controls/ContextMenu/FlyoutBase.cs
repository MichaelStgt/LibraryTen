// <copyright file="ContextMenuButton.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2025.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Controls
{
    using CommunityToolkit.Maui.Views;
    using System.Collections;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;

    /// <summary>
    /// The flyout base.
    /// </summary>
    public abstract class FlyoutBase : Element, IFlyout
    {
        /// <summary>
        /// The context flyout property.
        /// </summary>
        public static readonly BindableProperty ContextFlyoutProperty = BindableProperty.CreateAttached("ContextFlyout", typeof(FlyoutBase), typeof(FlyoutBase), null,
            propertyChanged: (bo, oldV, newV) =>
            {
                // bo.AddRemoveLogicalChildren(oldV, newV);
            });

        /// <summary>
        /// Set context flyout.
        /// </summary>
        /// <param name="b">The B.</param>
        /// <param name="value">The value.</param>
        public static void SetContextFlyout(BindableObject b, FlyoutBase value)
        {
            b.SetValue(ContextFlyoutProperty, value);
        }

        /// <summary>
        /// Get context flyout.
        /// </summary>
        /// <param name="b">The B.</param>
        /// <returns>A FlyoutBase</returns>
        public static FlyoutBase GetContextFlyout(BindableObject b)
        {
            return (FlyoutBase)b.GetValue(ContextFlyoutProperty);
        }
    }
}
