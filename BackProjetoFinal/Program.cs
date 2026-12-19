using BackProjetoFinal.Data;
using BackProjetoFinal.Repositories;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

//❗CORS (permite que o frontend acesse a API)❗
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//❗ENTITY (Supabase / PostgreSQL)❗
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

//❗INJEÇÕES (uma p/ cada repository) DE DEPENDÊNCIA❗
builder.Services.AddScoped<IGrupoRepository, GrupoRepository>();
builder.Services.AddScoped<IIngredientesRepository, IngredientesRepository>();
builder.Services.AddScoped<IPratoRepository, PratoRepository>();
builder.Services.AddScoped<IRefeicaoRepository, RefeicaoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

//❗SERVICES❗
builder.Services.AddScoped<IGrupoService, GrupoService>();
builder.Services.AddScoped<IIngredientesService, IngredientesService>();
builder.Services.AddScoped<IPratoService, PratoService>();
builder.Services.AddScoped<IRefeicaoService, RefeicaoService>();
builder.Services.AddScoped<IAuthService, AuthService>();

//❗JWT❗
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"]
        };
    });

//❗SWAGGER + BOTÃO AUTHORIZE❗
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {seu token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

var app = builder.Build();

//❗SWAGGER LIBERADO NO AR❗
app.UseSwagger();
app.UseSwaggerUI();

// Comentado porque o Render já gerencia HTTPS
// app.UseHttpsRedirection();

app.UseCors("PermitirFrontend");

//❗FRONT-END (wwwroot)❗
app.UseDefaultFiles();
app.UseStaticFiles();

//❗JWT❗
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

//❗PORTA DINÂMICA DO RENDER❗
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");

app.Run();
