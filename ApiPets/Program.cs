using ApiPets.Data;
using ApiPets.Models;
using ApiPets.Repositories;
using ApiPets.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var chave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

builder.Services.AddSingleton(chave);
builder.Services.AddScoped<PetService>();
builder.Services.AddScoped<AdocaoService>();
builder.Services.AddScoped<PessoaService>();
builder.Services.AddScoped<PetRepository>();
builder.Services.AddScoped<AdocaoRepository>();
builder.Services.AddScoped<PessoaRepository>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "ApiPets",
        ValidateAudience = true,
        ValidAudience = "Pessoa",
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = chave,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
    };
}
);


builder.Services.AddAuthorization();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    if (!await db.Set<Tipo>().AnyAsync(t => t.NomeTipo == "Adm"))
    {
        db.Set<Tipo>().Add(new Tipo
        {
            Id = Guid.NewGuid(),
            NomeTipo = "Adm"
        });
    }

    if (!await db.Set<Tipo>().AnyAsync(t => t.NomeTipo == "Usuário"))
    {
        db.Set<Tipo>().Add(new Tipo
        {
            Id = Guid.NewGuid(),
            NomeTipo = "Usuário"
        });
    }

    await db.SaveChangesAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.UseStaticFiles();

app.Run();