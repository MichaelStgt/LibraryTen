// <copyright file="CustomCheckBoxHandler.cs" company="Behr, Michael">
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
    public class CustomCheckBoxHandler : CheckBoxHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomCheckBoxHandler"/> class.
        /// </summary>
        public CustomCheckBoxHandler()
        {
#if WINDOWS
            CheckBoxHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                handler.PlatformView.MinWidth = 0;
                handler.PlatformView.Content = null;
            });
#endif
        }
    }
}
