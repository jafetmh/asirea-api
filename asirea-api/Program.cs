using asirea_api.General.Config;
using asirea_api.Hubs;
using asirea_api.IRepository;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Repository;
using asirea_api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Lee la variable de entorno PORT inyectado por Render (para Production)
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://+:{port}");


builder.Services.AddHttpContextAccessor();
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSignalR();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.JWTConfiguration(builder.Configuration);
builder.Services.AddScoped<IAuthenticationToken, AuthenticationToken>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddCloudinaryStorage(builder.Configuration);
builder.Services.AddScoped<IMiembroDeJuntaRepository, MiembroDeJuntaRepository>();
builder.Services.AddScoped<IAdministrativoRepository, AdministrativoRepository>();
builder.Services.AddScoped<IPublicacionRepository, PubliacacionRepository>();
builder.Services.AddScoped<IDocumentoRepository, DocumentoRepository>();
builder.Services.AddScoped<IDocumentoService, DocumentoService>();


builder.Services.AddDbContext<AsireaDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        var allowedOrigins = builder.Configuration
        .GetSection("AllowedOrigins")
        .Get<string[]>() ?? [];

        policy.WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();

    });
});

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();

//hubs
app.MapHub<AppHub>("/appHub");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection(); //Solo local
}

////solo aplica en prod, en dev la api usa applicationUrl definida en launchSettings.json
//if (!app.Environment.IsDevelopment())
//{
//    //Lee la variable de entorno PORT inyectado por Render
//    var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
//    builder.WebHost.UseUrls($"http://+:{port}");
//}
app.UseCors("VuePolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
