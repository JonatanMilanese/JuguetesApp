using JuguetesApp.Services;
using Microsoft.Extensions.Logging;

namespace JuguetesApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            // Servicios personalizados
            builder.Services.AddSingleton<UsuarioService>();
            builder.Services.AddSingleton<JugueteService>();

            
            return builder.Build();
        }
    }
}
