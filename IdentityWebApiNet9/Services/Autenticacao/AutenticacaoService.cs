using IdentityWebApiNet9.Dtos;
using IdentityWebApiNet9.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace IdentityWebApiNet9.Services.Autenticacao
{
    public class AutenticacaoService : IAutenticacaoService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AutenticacaoService(UserManager<ApplicationUser> userManager, 
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task<ResponseModel<string>> Login(LoginDto loginDto)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            try
            {
                var user = await _userManager.FindByNameAsync(loginDto.Usuario);

                if (user == null)
                {
                    response.Mensagem = "Credenciais inválidas";
                    response.Status = false;
                    return response;
                }

                var validPassword = await _userManager.CheckPasswordAsync(user, loginDto.Senha);

                if (!validPassword)
                {
                    response.Mensagem = "Credenciais inválidas";
                    response.Status = false;
                    return response;
                }

                //Criação de token JWT para login bem-sucedido
                var authClains = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("nome", user.NomeCompleto),
                    new Claim("usuario", user.UserName),
                    new Claim(ClaimTypes.NameIdentifier, user.Id)
                };

                var userRoles = await _userManager.GetRolesAsync(user);
                foreach (var role in userRoles)
                {
                    authClains.Add(new Claim(ClaimTypes.Role, role));
                }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                        issuer: _configuration["Jwt:Issuer"],
                        audience: _configuration["Jwt:Audience"],
                        claims: authClains,
                        expires: DateTime.Now.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpireInMinutes"])),
                        signingCredentials: creds
                    );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                response.Dados = tokenString;
                response.Mensagem = "Login realizado com sucesso!";
                response.Status = true;
                return response;

            }
            catch (Exception ex)
            {
                response.Mensagem = ex.Message;
                response.Status = false;
                return response;
            }
        }

        public async Task<ResponseModel<string>> Registrar(RegistroDto registroDto)
        {
            ResponseModel<string> response = new ResponseModel<string>();

            try
            {

                var user = new ApplicationUser
                {
                    Email = registroDto.Email,
                    NomeCompleto = registroDto.NomeCompleto,
                    UserName = registroDto.Usuario
                };

                var result = await _userManager.CreateAsync(user, registroDto.Senha);

                if (!result.Succeeded)
                {
                    response.Dados = string.Join(", ", result.Errors.Select(e => e.Description));
                    response.Status = false;
                    return response;
                }

                var rolesInvalidas = new List<string>();

                foreach (var role in registroDto.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        rolesInvalidas.Add(role);
                    }
                }

                if (rolesInvalidas.Any())
                {
                    response.Dados = $" As seguintes roles são inválidas: {string.Join(", ", rolesInvalidas)}";
                    response.Status = false;
                    return response;
                }

                foreach (var role in registroDto.Roles)
                {
                    await _userManager.AddToRoleAsync(user, role);
                }

                response.Mensagem = "Usuário registrado com sucesso!";
                return response;

            }
            catch (Exception ex)
            {
                response.Mensagem = ex.Message;
                response.Status = false;
                return response;

            }
        }
    }
}
