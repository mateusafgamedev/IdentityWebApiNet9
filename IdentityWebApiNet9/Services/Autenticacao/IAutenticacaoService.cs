using IdentityWebApiNet9.Dtos;
using IdentityWebApiNet9.Model;

namespace IdentityWebApiNet9.Services.Autenticacao
{
    public interface IAutenticacaoService
    {
        Task<ResponseModel<string>> Registrar(RegistroDto registroDto);
        Task<ResponseModel<string>> Login(LoginDto loginDto);
    }
}
