using ABC.Employees.Application;
using ABC.Employees.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configurar CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // URL de Angular en desarrollo
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Importante: permite enviar cookies
    });
});

// Agregar Application layer (servicios, validadores)
builder.Services.AddApplication();

// Agregar Infrastructure layer (DbContext, Repositorios, JWT)
builder.Services.AddInfrastructure(builder.Configuration);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Usar CORS (debe ir antes de Authentication y Authorization)
app.UseCors("AllowAngular");

// Usar Authentication y Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

