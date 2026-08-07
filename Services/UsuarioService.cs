using SistemaUsuariosAPI.Models;
using SistemaUsuariosAPI.Repositories;

namespace SistemaUsuariosAPI.Services
{
    public class UsuarioService
    {
        UsuarioRepository repository = new UsuarioRepository();

        public List<Usuario> ListarTodos()
        {
            return repository.ListarTodos();
        }

        public string Cadastrar(Usuario usuario)
        {
            if(repository.ExisteNome(usuario.Nome))
            return "Usuário já cadastrado!";

            repository.Cadastrar(usuario);
            return "Usuário Cadastrado com sucesso!";
        }
        public void Remover(int id)
        {
            repository.Remover(id);

        }
        public bool Login(string nome, string senha)
        {
            return repository.Login(nome, senha);
        } 
        public void AlterarSenha(int id, string novaSenha)
        {
            repository.AlterarSenha(id, novaSenha );
        }
    }
}