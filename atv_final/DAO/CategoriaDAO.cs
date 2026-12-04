
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using atv_final.Database;
using atv_final.Model;

namespace atv_final.DAO
{
    public class CategoriaDAO
    {
        // CREATE - Cadastrar categoria
        public int Cadastrar(Categoria categoria)
        {
            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                INSERT INTO categorias
                    (nome, descricao, ativo)
                VALUES
                    (@nome, @descricao, @ativo)";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue(
                "@nome", categoria.Nome);

            comando.Parameters.AddWithValue(
                "@descricao",
                (object?)categoria.Descricao ?? DBNull.Value);

            comando.Parameters.AddWithValue(
                "@ativo", categoria.Ativo);

            comando.ExecuteNonQuery();

            return checked((int)comando.LastInsertedId);
        }

        // READ - Listar categorias
        public List<Categoria> Listar(
            bool somenteAtivas = true)
        {
            List<Categoria> categorias = new();

            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                SELECT id_categoria, nome, descricao, ativo
                FROM categorias
                WHERE (@somenteAtivas = 0 OR ativo = 1)
                ORDER BY nome";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue(
                "@somenteAtivas", somenteAtivas);

            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                categorias.Add(MapearCategoria(reader));
            }

            return categorias;
        }

        // READ - Buscar categoria pelo ID
        public Categoria? BuscarPorId(int id)
        {
            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                SELECT id_categoria, nome, descricao, ativo
                FROM categorias
                WHERE id_categoria = @id";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", id);

            using var reader = comando.ExecuteReader();

            if (reader.Read())
            {
                return MapearCategoria(reader);
            }

            return null;
        }

        // READ - Pesquisar categorias pelo nome
        public List<Categoria> Pesquisar(string nome)
        {
            List<Categoria> categorias = new();

            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                SELECT id_categoria, nome, descricao, ativo
                FROM categorias
                WHERE nome LIKE @nome
                  AND ativo = 1
                ORDER BY nome";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue(
                "@nome", $"%{nome}%");

            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                categorias.Add(MapearCategoria(reader));
            }

            return categorias;
        }

        // UPDATE - Atualizar categoria
        public bool Atualizar(Categoria categoria)
        {
            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                UPDATE categorias
                SET nome = @nome,
                    descricao = @descricao
                WHERE id_categoria = @id
                  AND ativo = 1";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue(
                "@nome", categoria.Nome);

            comando.Parameters.AddWithValue(
                "@descricao",
                (object?)categoria.Descricao ?? DBNull.Value);

            comando.Parameters.AddWithValue(
                "@id", categoria.IdCategoria);

            return comando.ExecuteNonQuery() > 0;
        }

        // DELETE - Exclusão lógica
        public bool Excluir(int id)
        {
            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                UPDATE categorias
                SET ativo = 0
                WHERE id_categoria = @id
                  AND ativo = 1";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", id);

            return comando.ExecuteNonQuery() > 0;
        }

        // Reativar categoria
        public bool Reativar(int id)
        {
            using var conexao =
                ConexaoMySQL.ObterConexao();

            conexao.Open();

            string sql = @"
                UPDATE categorias
                SET ativo = 1
                WHERE id_categoria = @id
                  AND ativo = 0";

            using var comando =
                new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@id", id);

            return comando.ExecuteNonQuery() > 0;
        }

        // Converte o registro do banco em um objeto
        private Categoria MapearCategoria(
            MySqlDataReader reader)
        {
            return new Categoria
            {
                IdCategoria =
                    reader.GetInt32("id_categoria"),

                Nome =
                    reader.GetString("nome"),

                Descricao =
                    reader.IsDBNull(
                        reader.GetOrdinal("descricao"))
                    ? null
                    : reader.GetString("descricao"),

                Ativo =
                    reader.GetBoolean("ativo")
            };
        }
    }
}
