// <copyright file="AppBuilderExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen
{
    using LibraryTen.Handler;

    /// <summary>
    /// The app builder extensions.
    /// </summary>
    public static class AppBuilderExtensions
    {
        /// <summary>
        /// Removes the border from the Input Elements.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <param name="removeBorder">If true, remove border.</param>
        /// <param name="args">The args.</param>
        /// <returns>A MauiAppBuilder</returns>
        [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
        [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("ios13.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
        public static MauiAppBuilder InputElementBorder(this MauiAppBuilder builder, bool removeBorder = false, /*params*/ Type[]? args = default)
        {
            builder.ConfigureMauiHandlers(h =>
            {
                if (removeBorder && args.Contains(typeof(DatePicker)))
                {
                    CustomDatePickerHandler.RemoveBorder = true;
                }

                if (removeBorder && args.Contains(typeof(Entry)))
                {
                    CustomEntryHandler.RemoveBorder = true;
                }

                if (removeBorder && args.Contains(typeof(Editor)))
                {
                    CustomEditorHandler.RemoveBorder = true;
                }

                if (removeBorder && args.Contains(typeof(Picker)))
                {
                    CustomPickerHandler.RemoveBorder = true;
                }

                if (removeBorder && args.Contains(typeof(TimePicker)))
                {
                    CustomTimePickerHandler.RemoveBorder = true;
                }

                h.AddHandler<DatePicker, CustomDatePickerHandler>();
                h.AddHandler<Entry, CustomEntryHandler>();
                h.AddHandler<Editor, CustomEditorHandler>();
                h.AddHandler<Picker, CustomPickerHandler>();
                h.AddHandler<TimePicker, CustomTimePickerHandler>();
            });

            return builder;
        }

        /// <summary>
        /// Use library toolkit.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <returns>A MauiAppBuilder</returns>
        [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.17763")]
        [System.Runtime.Versioning.SupportedOSPlatform("android21.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("ios15.0")]
        [System.Runtime.Versioning.SupportedOSPlatform("maccatalyst15.0")]
        public static MauiAppBuilder UseLibraryToolkit(this MauiAppBuilder builder)
        {
            // Think about using the glyph copied from CharacterMap instead of Glyphs from this Font
            builder.ConfigureFonts(fonts =>
            {
                fonts.AddFont(Resources.MaterialDesignIcons.FileName, Resources.MaterialDesignIcons.FontFamily);
                fonts.AddFont(Resources.MaterialSymbols.FileName, Resources.MaterialSymbols.FontFamily);
            });

            // builder.UseMauiCommunityToolkit();

            builder.ConfigureMauiHandlers(h =>
            {
                h.AddHandler<Controls.Popover, PopoverHandler>();
                h.AddHandler<CollectionView, CustomCollectionViewHandler>();
            });

#if WINDOWS
            // Just simply append these Mappings to correct the default Properties of the Windows Controls
            CheckBoxHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                handler.PlatformView.MinWidth = 0;
                handler.PlatformView.Content = null;
            });

            DatePickerHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                handler.PlatformView.MinWidth = handler.VirtualView.MinimumWidth;
                handler.PlatformView.MinHeight = handler.VirtualView.MinimumHeight;
                handler.PlatformView.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Stretch;
                handler.PlatformView.IsTodayHighlighted = true;
            });

            PickerHandler.Mapper.AppendToMapping("PickerTitleWarning", (handler, view) =>
            {
                if (view.Title != string.Empty)
                {
                    Debug.WriteLine("Do not set the Title Text of the Picker element");
                }
            });

            SwitchHandler.Mapper.AppendToMapping("NoOnOffContent", (handler, view) =>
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

            TimePickerHandler.Mapper.AppendToMapping("SetAlignment", (handler, view) =>
            {
                if (handler.PlatformView is Microsoft.UI.Xaml.Controls.TimePicker timePicker && view is TimePicker virtualView)
                {
                    // Add this to remove the padding around the switch as well
                    // Handler.PlatformView.MinWidth = Handler.VirtualView.MinimumWidth;
                    // Handler.PlatformView.MinHeight = Handler.VirtualView.MinimumHeight;
                    handler.PlatformView.MinWidth = virtualView.MinimumWidthRequest;
                    handler.PlatformView.MinHeight = virtualView.MinimumHeightRequest;
                    timePicker.IsTabStop = true;
                    // Handler.PlatformView.HorizontalAlignment = Microsoft.UI.Xaml.HorizontalAlignment.Center;
                    // Handler.PlatformView.VerticalAlignment = Microsoft.UI.Xaml.VerticalAlignment.Bottom;
                    // timePicker.BorderThickness = new Microsoft.UI.Xaml.Thickness(2);
                    // timePicker.BorderBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Colors.Lime.ToWindowsColor());
                    // timePicker.FocusVisualMargin = new Microsoft.UI.Xaml.Thickness(0);
                    //timePicker.Header = "abc";
                    //timePicker.CornerRadius = new Microsoft.UI.Xaml.CornerRadius(8);
                }

            });
#endif


            return builder;
        }


    }
}
