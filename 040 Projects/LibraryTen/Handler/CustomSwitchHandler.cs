// <copyright file="CustomSwitchHandler.cs" company="Behr, Michael">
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
    public class CustomSwitchHandler : Microsoft.Maui.Handlers.SwitchHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSwitchHandler"/> class.
        /// </summary>
        public CustomSwitchHandler()
        {
#if WINDOWS
            Microsoft.Maui.Handlers.SwitchHandler.Mapper.AppendToMapping("NoOnOffContent", (handler, view) =>
            {

                handler.PlatformView.OnContent = null;
                handler.PlatformView.OffContent = null;

                if (handler.VirtualView.MinimumWidth > 0)
                {
                    handler.PlatformView.MinWidth = handler.VirtualView.MinimumWidth;
                }
                else
                {
                    handler.PlatformView.MinWidth = 0;
                }

                // Set the MaxWidth Property to prevent the ON/OFF Text on Windows to use space
                handler.PlatformView.MaxWidth = handler.VirtualView.MaximumWidth;


            });
#endif
        }
    }
}
