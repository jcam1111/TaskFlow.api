using TaskFlow.Data;
using TaskFlow.Interfaces;
using TaskFlow.Repositories;
using TaskFlow.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// ** REGISTRAR DEPENDENCIAS **
//// Registrar DapperContext como Singleton para que se cree una sola vez.
//builder.Services.AddSingleton<DapperContext>();
//// Registrar el repositorio con un tiempo de vida "Scoped" (una instancia por solicitud HTTP).
//builder.Services.AddScoped<ITaskRepository, TaskRepository>();
//// Y cualquier otro servicio que tengas...
//builder.Services.AddScoped<IUserRepository, UserRepository>(); // Suponiendo que tienes uno para usuarios

// ** REGISTRAR DEPENDENCIAS **
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IStatusRepository, StatusRepository>(); // Asegurarse que esté registrado

// Registrar Servicios (NUEVO)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<TaskService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Tu URL de Angular
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 2. Agrega esto DESPUÉS de app.UseRouting() (si lo tienes) 
// y estrictamente ANTES de app.UseAuthorization() y app.MapControllers();
app.UseCors("AllowAngularApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
