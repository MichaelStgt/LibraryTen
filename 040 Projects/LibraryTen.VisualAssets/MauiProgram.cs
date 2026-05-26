using CommunityToolkit.Maui;
using LibraryTen.VisualAssets.Resources;
using LibraryTen.VisualAssets.Resources.Generated;
using Microsoft.Extensions.Logging;
using MVVMBaseTen.Common;

namespace LibraryTen.VisualAssets
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                .UseAllIconFonts()
                .UseMauiCommunityToolkit();
            builder.ConfigureAutoFonts();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            Type[] inputElement = { typeof(Entry), typeof(Editor) };
            builder.InputElementBorder(removeBorder: true, args: inputElement);

            // builder.Services.AddSingleton<MauiControlSamplesViewModel>();
            // RegisterNavigation(builder);
            // builder.RegisterSingletonServices(/*typeof(MauiProgram),*/ typeof(MVVMBaseTen.ViewModel.IObservableViewModel));
            builder.RegisterSingletonServices(typeof(MVVMBaseTen.Common.ISingletonDependency));
            return builder.Build();
        }

        private static void RegisterNavigation(in MauiAppBuilder builder)
        {
            // var assembly = typeof(AppShell).Assembly;
            var assembly = typeof(MauiProgram).Assembly;

            //var x = assembly.GetTypes(); // .Where(w => w.Name == "MauiControlSamplesViewModel");
            //foreach (var y in x)
            //{
            //    if (y.Name.Contains("ViewModel"))
            //    {
            //        System.Diagnostics.Debug.WriteLine("---");
            //        System.Diagnostics.Debug.WriteLine(y.FullName);
            //        System.Diagnostics.Debug.WriteLine("---");
            //    }
            //}

            // Find all types that implement IShellNavigationTarget, and are actual classes (not the interface itself or abstract classes)
            var viewTypes = assembly.GetTypes()
                .Where(t => typeof(MVVMBaseTen.ViewModel.IObservableViewModel).IsAssignableFrom(t)
                          && !t.IsInterface
                          && !t.IsAbstract
                         );

            // Iterate and register each dynamically
            foreach (var type in viewTypes)
            {
                System.Diagnostics.Debug.WriteLine("Register SingleTon");


                builder.Services.AddSingleton(type);
                System.Diagnostics.Debug.WriteLine(type.FullName);
                System.Diagnostics.Debug.WriteLine("End Register SingleTon");
                // Routing.RegisterRoute(type.Name, type);
            }
        }
    }
}