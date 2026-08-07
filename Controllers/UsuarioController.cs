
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

        [HttpGet]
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
        public IActionResult RemoverUsuario(int id)
        {
            service.Remover(id);
            return Ok("Usuário removido com sucesso!");
        }

        [HttpPost("login")]
        public IActionResult FazerLogin([FromBody] Usuario usuario)
        {
            bool loginOk = service.Login(usuario.Nome, usuario.Senha);
            if(loginOk)
                return Ok("Bem-vindo" + usuario.Nome);

                return Unauthorized("Nome ou senha inválidos");
        }

        [HttpPut]
        public IActionResult AlterarSenha(int id,[FromBody] Usuario usuario)
        {
            service.AlterarSenha(id, usuario.Senha);
            return Ok("Senha Alterada");
        }
        
    }
}