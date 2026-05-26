// <copyright file="MauiProgram.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool
{
    using CommunityToolkit.Maui;
    using CommunityToolkit.Maui.Core;
    using CommunityToolkit.Maui.Storage;
    using LibraryTen.LicenseTool.Data;
    using LibraryTen.LicenseTool.Repositories;
    using LibraryTen.LicenseTool.View;
    using LibraryTen.LicenseTool.ViewModel;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The maui program.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Creates maui app.
        /// </summary>
        /// <returns>A MauiApp</returns>
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont(LibraryTen.LicenseTool.Resources.MaterialDesignIcons.FileName, LibraryTen.LicenseTool.Resources.MaterialDesignIcons.FontFamily);
            })
                .UseMauiCommunityToolkitCore()
                .UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<IFileSaver>(FileSaver.Default);
            builder.Services.AddSingleton<IFileSystem>(FileSystem.Current);
            builder.Services.AddSingleton<IFolderPicker>(FolderPicker.Default);
            builder.Services.AddSingleton<LicenseDatabase>();
            builder.Services.AddSingleton<CustomerRepository>();
            builder.Services.AddSingleton<GeneratedLicenseRepository>();
            builder.Services.AddTransient<LicenseGenerationViewModel>();
            builder.Services.AddTransient<CustomerListViewModel>();
            builder.Services.AddTransient<CustomerEditPage>();

            builder.Services.AddTransient<CustomerEditViewModel>();
            builder.Services.AddTransient<CustomerEditPage>();
            return builder.Build();
        }
    }
}