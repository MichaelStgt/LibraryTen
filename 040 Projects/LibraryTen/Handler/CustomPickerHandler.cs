// <copyright file="CustomPickerHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Handler
{
    // using Microsoft.Maui.Platform;
#if WINDOWS
    using Microsoft.Maui.Platform;
    using Microsoft.UI.Xaml.Controls;
#endif
#if ANDROID
    // We do need this only on Android:
    // to call: handler.PlatformView.SetBackground(...)
    using Microsoft.Maui.Controls.Platform;
#endif
    /// <summary>
    /// The custom collection view handler.
    /// </summary>
    public class CustomPickerHandler : PickerHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPickerHandler"/> class.
        /// </summary>
        public CustomPickerHandler()
        {
            Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("RemoveInputElementLines", (handler, view) =>
            {
#if ANDROID

                if (handler.VirtualView is Picker)
                {
                    var border = new Android.Graphics.Drawables.GradientDrawable();
                    border.SetShape(Android.Graphics.Drawables.ShapeType.Rectangle);
                    border.SetStroke(4, Android.Graphics.Color.Red);
                    border.SetCornerRadius(4);
                    handler.PlatformView.SetBackground(border);
                    return;
                }
#endif

#if WINDOWS
                PickerHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
                {
                    if (view.Title != string.Empty)
                    {
                        Debug.WriteLine("Do not set the Title Text of the Picker element");
                    }
                });
#endif
            });

        }
    }
}
