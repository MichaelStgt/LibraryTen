// <copyright file="CustomTimePickerHandler.cs" company="Behr, Michael">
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
    public class CustomTimePickerHandler : TimePickerHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomTimePickerHandler"/> class.
        /// </summary>
        public CustomTimePickerHandler()
        {

#if WINDOWS
            TimePickerHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                // Add this to remove the padding around the switch as well
                handler.PlatformView.MinWidth = handler.VirtualView.MinimumWidth;
                handler.PlatformView.MinHeight = handler.VirtualView.MinimumHeight;
                handler.PlatformView.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
            });
#endif
        }
    }
}
