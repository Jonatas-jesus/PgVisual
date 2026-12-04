
using MySql.Data.MySqlClient;
using atv_final.Database;
using atv_final.Model;

namespace atv_final.DAO
{
    public class UsuarioDAO
    {
        public Usuario? BuscarPorLogin(string login)
        {
            using var conexao = ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                SELECT id_usuario, nome, email, login,
                       senha_hash, perfil, ativo, data_cadastro
                FROM Usuarios
                WHERE login = @login
                AND ativo = 1";

            using var cmd = new MySqlCommand(sql, conexao);

            cmd.Parameters.AddWithValue("@login", login);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    Nome = reader.GetString("nome"),
                    Email = reader.GetString("email"),
                    Login = reader.GetString("login"),
                    SenhaHash = reader.GetString("senha_hash"),
                    Perfil = reader.GetString("perfil"),
                    Ativo = reader.GetBoolean("ativo"),
                    DataCadastro = reader.GetDateTime("data_cadastro")
                };
            }

            return null;
        }
    }
}
