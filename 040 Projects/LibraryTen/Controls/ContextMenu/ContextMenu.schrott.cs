// <copyright file="ContextMenuButton.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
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

    public class ContextMenu
    {
        public static readonly BindableProperty HasShadowProperty =
            BindableProperty.CreateAttached("HasShadow", typeof(bool), typeof(ContextMenu), false);

        public static bool GetHasShadow(BindableObject view)
        {
            return (bool)view.GetValue(HasShadowProperty);
        }

        public static void SetHasShadow(BindableObject view, bool value)
        {
            view.SetValue(HasShadowProperty, value);
        }
    }
}
