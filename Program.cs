using MysterHotel.Components;
using MysterHotel.Interfaces;
using MysterHotel.Services;
using MysteryMotel.Services;


namespace MysterHotel
{
    public class Program
    {
        public static void Main(string[] args)
        {
           
            var builder = WebApplication.CreateBuilder(args);
            // Перед builder.Build();
            builder.Services.AddSingleton<JsonDataService>();
            builder.Services.AddSingleton<IDataService, JsonDataService>();
            builder.Services.AddScoped<ProfileService>();
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddHttpClient();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
