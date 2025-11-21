
using System.Globalization;
using GestionIT.Data;
using GestionIT.Interfaces;
using GestionIT.Mappings;
using GestionIT.Options;
using GestionIT.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;

namespace GestionIT;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<DGDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("GestionITConnection")));

        builder.Services.AddAutoMapper(typeof(GestionProfile));
        builder.Services.Configure<CorreoOptions>(builder.Configuration.GetSection("Correo"));

        builder.Services.AddScoped<ITicketServicio, TicketServicio>();
        builder.Services.AddScoped<IMensajeTicketServicio, MensajeTicketServicio>();
        builder.Services.AddScoped<IPersonaServicio, PersonaServicio>();
        builder.Services.AddScoped<IAdjuntoTicketServicio, AdjuntoTicketServicio>();
        builder.Services.AddScoped<ICorreoServicio, CorreoServicio>();

        var supportedCultures = new[]
        {
            new CultureInfo("es-MX"),
            new CultureInfo("es-ES")
        };

        CultureInfo.DefaultThreadCurrentCulture = supportedCultures[0];
        CultureInfo.DefaultThreadCurrentUICulture = supportedCultures[0];

        builder.Services.Configure<RequestLocalizationOptions>(options =>
        {
            options.DefaultRequestCulture = new RequestCulture(supportedCultures[0]);
            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
        });

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRequestLocalization();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
