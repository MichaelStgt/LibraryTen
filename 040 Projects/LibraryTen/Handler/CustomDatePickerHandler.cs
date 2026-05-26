// <copyright file="CustomDatePickerHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Handler
{
    /// <summary>
    /// The custom collection view handler.
    /// </summary>
    public class CustomDatePickerHandler : DatePickerHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomDatePickerHandler"/> class.
        /// </summary>
        public CustomDatePickerHandler()
        {

#if WINDOWS
            DatePickerHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                handler.PlatformView.MinWidth = handler.VirtualView.MinimumWidth;
                handler.PlatformView.MinHeight = handler.VirtualView.MinimumHeight;
                handler.PlatformView.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
                handler.PlatformView.IsTodayHighlighted = true;
            });
#endif
        }
    }
}
