using BackProjetoFinal.Data;
using Microsoft.EntityFrameworkCore;
using BackProjetoFinal.Repositories;
using BackProjetoFinal.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


//❗SWAGGER❗

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//❗ENTITY❗

var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");

builder.Services.AddDbContext<AppDbContext>(options =>
options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

//❗INJEÇÕES (uma p/ cada repository) DE DEPENDÊNCIA❗

builder.Services.AddScoped<IGrupoRepository, GrupoRepository>();
builder.Services.AddScoped<IIngredientesRepository, IngredientesRepository>();
builder.Services.AddScoped<IPratoRepository, PratoRepository>();
builder.Services.AddScoped<IRefeicaoRepository, RefeicaoRepository>();

//❗SERVICES❗

builder.Services.AddScoped<IGrupoService, GrupoService>();
builder.Services.AddScoped<IIngredientesService, IngredientesService>();
builder.Services.AddScoped<IPratoService, PratoService>();


//❗TEM Q IMPORTAR ANTES DESSA VAR❗
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    //❗ADICIONANDO ❗
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
