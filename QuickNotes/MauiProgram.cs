using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using QuickNotes.Services;
using QuickNotes.ViewModels;
using QuickNotes.Views;

namespace QuickNotes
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
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ====== DI (Inversion of Control) ======
            // Servicio de datos (InMemory por ahora)
            builder.Services.AddSingleton<INoteService, InMemoryNoteService>();

            // ViewModels
            builder.Services.AddSingleton<NotesViewModel>();

            // Views
            builder.Services.AddSingleton<NotesPage>();
            // =======================================

            return builder.Build();
        }
    }
}
