
using MySql.Data.MySqlClient;

namespace atv_final.Database
{
    public static class ConexaoMySQL
    {
        public static MySqlConnection ObterConexao()
        {
            string? conexao = Environment.GetEnvironmentVariable(
                "ATV_FINAL_CONNECTION_STRING");

            if (string.IsNullOrWhiteSpace(conexao))
            {
                throw new InvalidOperationException(
                    "A conexão com o banco não foi configurada.");
            }

            return new MySqlConnection(conexao);
        }
    }
}
