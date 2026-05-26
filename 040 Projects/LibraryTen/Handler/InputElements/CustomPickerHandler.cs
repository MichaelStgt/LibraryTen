// <copyright file="CustomPickerHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Handler
{
#if ANDROID
    using AndroidX.AppCompat.Widget;
    using Android.Widget;
#endif
    using Microsoft.Maui.Handlers;
    using Microsoft.Maui.Platform;

    /// <summary>
    /// The custom collection view Handler.
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
    [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
    [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
    public class CustomPickerHandler : PickerHandler, ICustomInputElementHandler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomPickerHandler"/> class.
        /// </summary>
        public CustomPickerHandler()
        {
            Microsoft.Maui.Handlers.PickerHandler.Mapper.ReplaceMapping<IPicker, Microsoft.Maui.Handlers.IPickerHandler>("UpdateBackground", (handler, view) =>
            {
#if WINDOWS

                Picker e = (Picker)handler.VirtualView;

                if (e != null && RemoveBorder)
                {
                    SetBorder(handler, e);
                }

                static void SetBorder(IPickerHandler handler, Picker e)
                {
                    if (handler.PlatformView is Microsoft.UI.Xaml.Controls.ComboBox pv)
                    {
                        pv.BorderThickness = default;
                        pv.CornerRadius = default;
                        pv.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Transparent.ToWindowsColor());
                    }
                }

#endif

#if ANDROID
                // return;
                // Todo: Check this in the source of .net MAUI
                // There must be an other way to apply the Picker Background
                Picker e = (Picker)handler.VirtualView;
                UpdateBackground(handler, e);
                e.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(e.BackgroundColor)
                        || args.PropertyName == nameof(e.Background))
                    {
                        UpdateBackground(handler, e);
                    }
                };
                return;

                static void UpdateBackground(IPickerHandler handler, Picker e)
                {
                    if (e.Background is SolidColorBrush scb && scb.Color != default)
                    {
                        ApplyBackground(handler.PlatformView, scb.Color);
                    }
                    else
                    {
                        if (e.BackgroundColor is Color c && c != default)
                        {
                            ApplyBackground(handler.PlatformView, c);
                            return;
                        }

                        ApplyBackground(handler.PlatformView, Colors.Transparent);
                    }
                }

                static void ApplyBackground(EditText platformView, Color color)
                {
                    platformView.BackgroundTintList =
                          Android.Content.Res.ColorStateList.ValueOf(color.ToPlatform());
                    // Cache the current padding
                    var padLeft = platformView.PaddingLeft;
                    var padTop = platformView.PaddingTop;
                    var padRight = platformView.PaddingRight;
                    var padBottom = platformView.PaddingBottom;

                    platformView.SetPadding(padLeft, padTop / 4, padRight, padBottom / 4);
                }
#endif
            });
        }

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether to remove the border.
        /// </summary>
        /// <value>A bool</value>
        public static bool RemoveBorder
        {
            get;
            set;
        } = false;

        #endregion
    }
}
