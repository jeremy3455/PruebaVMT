using System.Reflection;
using Application.Extensions;
using Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);
var Configuration = builder.Configuration;
var CORS = "Cors";

builder.Services.AddInjectionInfrastructure(Configuration);
builder.Services.AddInjectionApplication(Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(config =>
{
    config.SwaggerDoc("v1",
        new Microsoft.OpenApi.Models.OpenApiInfo()
        {
            Title = "'SECURITY' Schema.",
            Description = "Includes all CRUD operations for tables related to user's information and authentication.",
            Version = "v1"
        }
    );

    var XMLFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var FileRoute = Path.Combine(AppContext.BaseDirectory, XMLFile);

    config.IncludeXmlComments(FileRoute);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: CORS,
        builder =>
        {
            builder.WithOrigins("http://localhost:4200");
            builder.AllowAnyMethod();
            builder.AllowAnyHeader();
        });
});

var app = builder.Build();
app.UseCors(CORS);


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(config =>
        config.SwaggerEndpoint("v1/swagger.json", "SECURITY Schema API")
    );
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
