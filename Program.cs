using HygieneMonitoringApi.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using HygieneMonitoringApi.Services;
using HygieneMonitoringApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHostedService<MqttClientService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowFlutterApp", // Nom de votre politique CORS
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:42953") 
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

builder.Services.AddScoped<InfirmierService>();
builder.Services.AddScoped<AncreService>();
builder.Services.AddScoped<ZoneService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            // Add CORS headers for images
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Methods", "GET");
            ctx.Context.Response.Headers.Add("Access-Control-Allow-Headers", "Content-Type");
                
            // Add cache headers for better performance
            ctx.Context.Response.Headers.Add("Cache-Control", "public,max-age=600");
        }
    }
);

app.UseRouting();

app.UseCors("AllowFlutterApp");

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

app.Run();
