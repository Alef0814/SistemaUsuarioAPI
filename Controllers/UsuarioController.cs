
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaUsuariosAPI.Models;
using SistemaUsuariosAPI.Services;


namespace SistemaUsuariosAPI.Controller
{
    [ApiController]
    [Route("Usuario")]
    public class UsuarioController : ControllerBase
    {
        UsuarioService service = new UsuarioService();
        TokenService tokenService = new TokenService();

        [HttpGet]
        [Authorize]
        public IActionResult ListarUsuarios()
        {
            return Ok(service.ListarTodos());
        }

        [HttpPost]
        
        public IActionResult CadastrarUsuario([FromBody] Usuario usuario)
        {
            string resultado = service.Cadastrar(usuario);
            if(resultado == "Usuário já Cadastrado!")
            return BadRequest(resultado); 

            return Ok(resultado);
            
        }

        [HttpDelete("{id}")]
        [Authorize]
        public IActionResult RemoverUsuario(int id)
        {
            service.Remover(id);
            return Ok("Usuário removido com sucesso!");
        }

        [HttpPost("login")]
        public IActionResult FazerLogin([FromBody] LoginRequest request)
        {
            bool loginOk = service.Login(request.Nome, request.Senha);

            if (loginOk)
            {
                var usuario = new Usuario{Nome = request.Nome, Senha = request.Senha};
                string token = tokenService.GerarToken(usuario);
                return Ok(new{mensagem = "Bem-vindo" + usuario.Nome, token = token});
            }
        

                return Unauthorized("Nome ou senha inválidos");


        }

        [HttpPut("id")]
        [Authorize]
        public IActionResult AlterarSenha(int id,[FromBody] Usuario usuario)
        {
            service.AlterarSenha(id, usuario.Senha);
            return Ok("Senha alterada");
        }
        
    }
}