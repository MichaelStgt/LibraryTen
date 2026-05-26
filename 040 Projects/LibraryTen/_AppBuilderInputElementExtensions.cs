namespace LibraryTen
{
    using LibraryTen.Handler;
    //     using Microsoft.Maui.Platform;
    //#if ANDROID
    //    using AndroidX.AppCompat.Widget;
    //    using Android.Widget;

    //    using Microsoft.Maui.Handlers;
    //    using LibraryTen.Handler;
    //#endif
    public static class AppBuilderInputElementExtensions
    {
        public static MauiAppBuilder InputElementBorder(this MauiAppBuilder builder, bool removeBorder = false, /*params*/ Type[]? args = default)
        {
            builder.ConfigureMauiHandlers(h =>
            {
                if (removeBorder && args.Contains(typeof(Entry)))
                {
                    CustomEntryHandler.RemoveBorder = true;
                }

                h.AddHandler<Microsoft.Maui.Controls.DatePicker, LibraryTen.Handler.CustomDatePickerHandler>();
                h.AddHandler<Microsoft.Maui.Controls.Entry, CustomEntryHandler>();
                h.AddHandler<Microsoft.Maui.Controls.Editor, LibraryTen.Handler.CustomEditorHandler>();
                h.AddHandler<Microsoft.Maui.Controls.Picker, LibraryTen.Handler.CustomPickerHandler>();
                h.AddHandler<Microsoft.Maui.Controls.TimePicker, LibraryTen.Handler.CustomTimePickerHandler>();
            });

            return builder;
        }
    }
}
