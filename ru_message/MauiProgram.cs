using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui;
using ru_message.Shared;
using ru_message.Shared.Models;
using Cropper.Blazor.Extensions;


namespace ru_message;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        try {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>();
            
            builder.Services.AddScoped(sp => 
                new HttpClient { BaseAddress = new Uri("http://localhost:5147") }
            );

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddScoped<Scoped_Data>();
            builder.Services.AddCropper();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

            return builder.Build();

        }
        catch (Exception ex)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var path = Path.Combine(desktop, "maui-startup-error.log");
            try { File.WriteAllText(path, ex.ToString()); } catch { }
            throw;
        }
    }
}
