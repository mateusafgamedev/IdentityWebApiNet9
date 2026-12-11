using IdentityWebApiNet9.Dtos;
using IdentityWebApiNet9.Services.Autenticacao;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentityWebApiNet9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoService _autenticacaoService;
        public AutenticacaoController(IAutenticacaoService autenticacaoService)
        {
            _autenticacaoService = autenticacaoService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar(RegistroDto registroDto)
        {
            var result = await _autenticacaoService.Registrar(registroDto);

            if(!result.Status) return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _autenticacaoService.Login(loginDto);
            if(!result.Status) return BadRequest(result);
            return Ok(result);
        }
    }
}
