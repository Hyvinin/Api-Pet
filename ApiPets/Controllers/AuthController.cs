
using ApiPets.Data;
using ApiPets.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiPets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly SymmetricSecurityKey chave;
        private readonly AppDbContext context;
        private readonly IPasswordHasher<Pessoa> passwordHasher;

        public AuthController(
            SymmetricSecurityKey chave,
            AppDbContext context,
            IPasswordHasher<Pessoa> passwordHasher)
        {
            this.chave = chave;
            this.context = context;
            this.passwordHasher = passwordHasher;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult> Login(LoginRequest dados)
        {
            var usuario = await context.Pessoas
                .Include(p => p.Tipo)
                .FirstOrDefaultAsync(u => u.Email == dados.Email);

            if (usuario == null)
                return Unauthorized("E-mail ou senha incorretos.");

            bool senhaValida = false;

            try
            {
                var resultado = passwordHasher.VerifyHashedPassword(
                    usuario,
                    usuario.Senha,
                    dados.Senha
                );

                senhaValida =
                    resultado != PasswordVerificationResult.Failed;

                if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    usuario.Senha = passwordHasher.HashPassword(
                        usuario,
                        dados.Senha
                    );

                    await context.SaveChangesAsync();
                }
            }
            catch (FormatException)
            {
                senhaValida = false;
            }

            // Compatibilidade com contas antigas que possuem senha em texto puro.
            if (!senhaValida && usuario.Senha == dados.Senha)
            {
                usuario.Senha = passwordHasher.HashPassword(
                    usuario,
                    dados.Senha
                );

                await context.SaveChangesAsync();

                senhaValida = true;
            }

            if (!senhaValida)
                return Unauthorized("E-mail ou senha incorretos.");

            var expiracao = DateTime.UtcNow.AddMinutes(5);

            var token = new JwtSecurityToken(
                issuer: "ApiPets",
                audience: "Pessoa",
                claims: new[]
                {
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Role, usuario.Tipo?.NomeTipo ?? "Usuário")
                },
                expires: expiracao,
                signingCredentials: new SigningCredentials(
                    chave,
                    SecurityAlgorithms.HmacSha256
                )
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                tipo = "Bearer",
                expiraEm = expiracao,
                usuario = new
                {
                    usuario.Id,
                    usuario.Nome,
                    usuario.Email,
                    tipo = usuario.Tipo?.NomeTipo
                }
            });
        }
    }
}
