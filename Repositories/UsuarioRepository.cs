

using Microsoft.Data.SqlClient;
using SistemaUsuariosAPI.Models;

namespace SistemaUsuariosAPI.Repositories
{
    public class UsuarioRepository
    {
        string conexao = "Server=localhost,1433;Database=SistemaUsuarios;User Id=SA;Password=NovaSenha123;TrustServerCertificate=True";

        public List<Usuario> ListarTodos()
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();

            string sql = "SELECT * FROM Usuarios";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            List<Usuario> usuarios = new List<Usuario>();
            while (reader.Read())
            {
                usuarios.Add(new Usuario
                {
                    Id =(int) reader["Id"],
                    Nome = reader["Nome"].ToString(),
                    Senha = reader["Senha"].ToString(),
                });
            }
            conn.Close();
            return usuarios;
        }

        public bool ExisteNome(string nome)
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();

            string sql = "SELECT * FROM Usuarios Where Nome = @Nome";
            SqlCommand  cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nome", nome);
            SqlDataReader reader = cmd.ExecuteReader();

            bool existe = reader.Read();
            conn.Close();
            return existe;
        }

        public void Cadastrar(Usuario usuario)
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();

            string sql = "INSERT INTO Usuarios(Nome, Senha) VALUES(@Nome, @Senha)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Nome", usuario.Nome);
            cmd.Parameters.AddWithValue("@Senha", usuario.Senha);
            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public void Remover(int Id)
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();

            string sql = "DELETE FROM Usuarios Where Id = @Id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", Id);
            cmd.ExecuteNonQuery();

            conn.Close();        
        }

        public bool Login(string nome, string senha)
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();
            string sql = "SELECT * FROM Usuarios Where Nome = @Nome And Senha = @Senha";
            SqlCommand cmd = new SqlCommand (sql, conn);
            cmd.Parameters.AddWithValue("@Nome",nome);
            cmd.Parameters.AddWithValue("@Senha", senha);
            SqlDataReader reader = cmd.ExecuteReader();

            bool encontrou = reader.Read();
            conn.Close();
            return encontrou;
        }

        public void AlterarSenha(int id, string novaSenha)
        {
            SqlConnection conn = new SqlConnection(conexao);
            conn.Open();

            string sql = "UPDATE Usuarios SET Senha = @NovaSenha WHERE Id = @Id";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@NovaSenha", novaSenha);
            cmd.ExecuteNonQuery ();

            conn.Close();

        }
    }
}