using API.Semaforo.Interfaces;
using API.Semaforo.Servicios;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<ISensorProximidadServicio, SensorProximidadServicio>();
builder.Services.AddScoped<ISensorCamaraServicio, SensorCamaraServicio>();
builder.Services.AddScoped<ISensorInfrarojoServicio, SensorInfrarojoServicio>();
builder.Services.AddScoped<ISensorMovimientoServicio, SensorMovimientoServicio>();
builder.Services.AddScoped<ISensorPresenciaServicio, SensorPresenciaServicio>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Semáforo Inteligente - Sensores",
        Version = "v1",
        Description = "API REST para la gestión de sensores del Semáforo Inteligente. " +
                      "Cubre sensores de: Proximidad, Cámara, Infrarrojo, Movimiento y Presencia."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Semáforo Inteligente v1");
        c.RoutePrefix = "swagger"; 
    });
}

app.UseCors();            
app.UseHttpsRedirection();

app.UseDefaultFiles();    
app.UseStaticFiles();     
app.UseAuthorization();
app.MapControllers();

app.Run();