// <copyright file="VisualStateManagerExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Maui.Controls
{
    public static class CustomVisualStates
    {
        public const string Normal = "Normal";
        public const string Disabled = "Disabled";
        public const string Focused = "Focused";
        public const string Selected = "Selected";
        public const string PointerOver = "PointerOver";
        public const string Collapsed = "Collapsed";
        public const string Expanded = "Expanded";
    }

    public static class VisualStateManagerExtensions
    {
        public static void GoToState(this VisualElement view, string stateName)
        {
            VisualStateManager.GoToState(view, stateName);
        }
        public static bool IsVisualStateActive(this VisualElement view, string stateName)
        {
            var groups = VisualStateManager.GetVisualStateGroups(view);
            if (groups == null)
            {
                return false;
            }

            foreach (var group in groups)
            {
                var current = group?.CurrentState;
                if (current != null && string.Equals(current.Name, stateName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
