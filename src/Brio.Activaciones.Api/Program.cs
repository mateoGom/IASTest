using Brio.Activaciones.Api.Endpoints;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Prospects.ListProspects;
using Brio.Activaciones.Application.Prospects.RegisterProspect;
using Brio.Activaciones.Application.Prospects.DeleteProspect;
using Brio.Activaciones.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .SetIsOriginAllowed(origin =>
        {
            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
            {
                return false;
            }

            return uri.Scheme == Uri.UriSchemeHttp
                && (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                    || uri.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase));
        })
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddDatabaseInfrastructure(builder.Configuration);
builder.Services.AddScoped<RegisterProspectHandler>();
builder.Services.AddScoped<ListProspectsHandler>();
builder.Services.AddScoped<DeleteProspectHandler>();

var app = builder.Build();

app.UseCors("Frontend");
app.MapProspectEndpoints();

app.Run();

public partial class Program;
