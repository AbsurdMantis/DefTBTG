using CommunityToolkit.Maui;
using DefTBTG.ViewModels;
using DefTBTG.Views;
using Microsoft.Extensions.Logging;

namespace DefTBTG
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<ClienteAdd>();
            builder.Services.AddSingleton<MainViewModel>();

            return builder.Build();
        }
    }
}
