using Brio.Activaciones.Api.Endpoints;
using Brio.Activaciones.Application.Abstractions.Persistence;
using Brio.Activaciones.Application.Prospects.ListProspects;
using Brio.Activaciones.Application.Prospects.RegisterProspect;
using Brio.Activaciones.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabaseInfrastructure(builder.Configuration);
builder.Services.AddScoped<RegisterProspectHandler>();
builder.Services.AddScoped<ListProspectsHandler>();

var app = builder.Build();

app.MapProspectEndpoints();

app.Run();

public partial class Program;
