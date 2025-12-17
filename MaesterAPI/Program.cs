using MaesterAPI.Migration;
using MaesterAPI.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddScoped<CadastroRepository>();
builder.Services.AddScoped<DependentesRepository>();
builder.Services.AddScoped<ImagensRepository>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var Allow = "Cors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: Allow,
    builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors(Allow);

// Inicializa o banco
MigrationRunner.ApplyMigrations(builder.Configuration.GetConnectionString("DefaultConnection"));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();