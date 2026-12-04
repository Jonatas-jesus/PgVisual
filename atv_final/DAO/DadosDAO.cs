using System.Data;
using MySql.Data.MySqlClient;
using atv_final.Database;
namespace atv_final.DAO;
public static class DadosDAO
{
    public static MySqlConnection Abrir(){var c=ConexaoMySQL.ObterConexao();try{c.Open();return c;}catch{c.Dispose();throw;}}
    public static MySqlCommand Comando(MySqlConnection c, MySqlTransaction? t,string sql,params object?[] valores){var cmd=new MySqlCommand(sql,c,t);for(int i=0;i<valores.Length;i++)cmd.Parameters.AddWithValue("@p"+i,valores[i]??DBNull.Value);return cmd;}
    public static int Executar(MySqlConnection c,MySqlTransaction? t,string sql,params object?[] v){using var cmd=Comando(c,t,sql,v);return cmd.ExecuteNonQuery();}
    public static object? Escalar(MySqlConnection c,MySqlTransaction? t,string sql,params object?[] v){using var cmd=Comando(c,t,sql,v);return cmd.ExecuteScalar();}
    public static DataTable Consultar(string sql,params object?[] v){using var c=Abrir();using var cmd=Comando(c,null,sql,v);using var r=cmd.ExecuteReader();var dt=new DataTable();dt.Load(r);return dt;}
    public static T Transacao<T>(Func<MySqlConnection,MySqlTransaction,T> acao){using var c=Abrir();using var t=c.BeginTransaction();try{var r=acao(c,t);t.Commit();return r;}catch{t.Rollback();throw;}}
}
