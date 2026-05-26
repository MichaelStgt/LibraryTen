// <copyright file="CustomCollectionViewHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Handler
{
    /// <summary>
    /// The custom collection view Handler.
    /// </summary>
    public class CustomCollectionViewHandler : Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomCollectionViewHandler"/> class.
        /// </summary>
        public CustomCollectionViewHandler()
        {
#if WINDOWS
            Mapper.AppendToMapping("IsMultiSelectCheckBoxEnabled", (handler, _) =>
            {
                handler.PlatformView.IsMultiSelectCheckBoxEnabled = false;
            });
#endif
        }
    }
}
