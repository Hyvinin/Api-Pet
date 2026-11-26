using ApiPets.Data;
using ApiPets.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        private readonly AppDbContext _context;

        public AuthController(SymmetricSecurityKey chave, AppDbContext context)
        {
            this.chave = chave;
            _context = context;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public ActionResult Login(LoginRequest dados)
        {
            var usuario = _context.Pessoas.FirstOrDefault(u => u.Email == dados.Email);

            if (usuario == null)
                return Unauthorized("E-mail ou senha incorretos.");

            if (usuario.Senha != dados.Senha)
                return Unauthorized("E-mail ou senha incorretos.");

            var expiracao = DateTime.UtcNow.AddMinutes(5);
            var token = new JwtSecurityToken(issuer: "ApiPets", audience: "Pessoa",
                claims: new[] { new Claim(ClaimTypes.Email, dados.Email) },
                expires: expiracao,
                signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                tipo = "Bearer",
                expiraEm = expiracao
            });

        }
    }
}