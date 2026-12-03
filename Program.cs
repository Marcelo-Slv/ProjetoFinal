using Microsoft.EntityFrameworkCore;
using OffFoodApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Banco de dados: usa a conexão do Somee configurada no appsettings.json.
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoSomee"));
});

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
