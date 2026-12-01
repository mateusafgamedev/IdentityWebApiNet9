using IdentityWebApiNet9.Dtos;
using IdentityWebApiNet9.Model;
using Microsoft.AspNetCore.Identity;

namespace IdentityWebApiNet9.Services.Autenticacao
{
    public class AutenticacaoService : IAutenticacaoService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AutenticacaoService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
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
