using ApiPets.Data;
using ApiPets.Models;
using ApiPets.Repositories;
using ApiPets.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();

// Banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Configuração da chave JWT
var chaveConfigurada = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(chaveConfigurada) ||
    Encoding.UTF8.GetByteCount(chaveConfigurada) < 32)
{
    throw new InvalidOperationException(
        "A chave JWT não foi configurada corretamente."
    );
}

var chave = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(chaveConfigurada)
);

builder.Services.AddSingleton(chave);

// Serviços
builder.Services.AddScoped<PetService>();
builder.Services.AddScoped<AdocaoService>();
builder.Services.AddScoped<PessoaService>();

// Repositórios
builder.Services.AddScoped<PetRepository>();
builder.Services.AddScoped<AdocaoRepository>();
builder.Services.AddScoped<PessoaRepository>();

// Proteção de senhas
builder.Services.AddScoped<
    IPasswordHasher<Pessoa>,
    PasswordHasher<Pessoa>
>();

// Autenticação JWT
builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme
).AddJwtBearer(options =>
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

        ValidAlgorithms = new[]
        {
            SecurityAlgorithms.HmacSha256
        }
    };
});

// Autorização
builder.Services.AddAuthorization();

var app = builder.Build();

// Cadastro dos tipos e do primeiro administrador
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var hasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Pessoa>>();

    // Cria o tipo Adm, caso não exista
    var tipoAdm = await db.Set<Tipo>()
        .FirstOrDefaultAsync(t => t.NomeTipo == "Adm");

    if (tipoAdm is null)
    {
        tipoAdm = new Tipo
        {
            Id = Guid.NewGuid(),
            NomeTipo = "Adm"
        };

        db.Set<Tipo>().Add(tipoAdm);
    }

    // Cria o tipo Usuário, caso não exista
    var tipoUsuario = await db.Set<Tipo>()
        .FirstOrDefaultAsync(t => t.NomeTipo == "Usuário");

    if (tipoUsuario is null)
    {
        db.Set<Tipo>().Add(new Tipo
        {
            Id = Guid.NewGuid(),
            NomeTipo = "Usuário"
        });
    }

    await db.SaveChangesAsync();

    // Verifica se já existe um administrador
    var administradorExiste = await db.Pessoas
        .AnyAsync(p => p.TipoId == tipoAdm.Id);

    if (!administradorExiste)
    {
        var nomeAdmin = builder.Configuration["Admin:Nome"];
        var emailAdmin = builder.Configuration["Admin:Email"];
        var senhaAdmin = builder.Configuration["Admin:Senha"];

        if (string.IsNullOrWhiteSpace(nomeAdmin) ||
            string.IsNullOrWhiteSpace(emailAdmin) ||
            string.IsNullOrWhiteSpace(senhaAdmin) ||
            senhaAdmin.Length < 8)
        {
            throw new InvalidOperationException(
                "Configure Admin:Nome, Admin:Email e Admin:Senha nos User Secrets."
            );
        }

        // Impede cadastrar um administrador com e-mail já utilizado
        var emailExiste = await db.Pessoas
            .AnyAsync(p => p.Email == emailAdmin);

        if (emailExiste)
        {
            throw new InvalidOperationException(
                "O e-mail configurado para o administrador já pertence a outra conta."
            );
        }

        var administrador = new Pessoa
        {
            Id = Guid.NewGuid(),
            Nome = nomeAdmin,
            Email = emailAdmin,
            TipoId = tipoAdm.Id
        };

        administrador.Senha = hasher.HashPassword(
            administrador,
            senhaAdmin
        );

        db.Pessoas.Add(administrador);

        await db.SaveChangesAsync();
    }
}

// Configuração da aplicação
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();