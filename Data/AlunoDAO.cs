using MySql.Data.MySqlClient;
using SGA.Models;
using System.Collections.Generic;

namespace SGA.Data
{
    public static class AlunoDAO
    {
        // CREATE
        public static void AdicionarAluno(Aluno aluno)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO Alunos (Nome, CPF, Endereco, Telefone) VALUES (@Nome, @CPF, @Endereco, @Telefone)",
                    conexao);
                cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
                cmd.Parameters.AddWithValue("@CPF", aluno.CPF);
                cmd.Parameters.AddWithValue("@Endereco", aluno.Endereco);
                cmd.Parameters.AddWithValue("@Telefone", aluno.Telefone);
                cmd.ExecuteNonQuery();
            }
        }

        // READ (Todos os alunos)
        public static List<Aluno> ListarAlunos()
        {
            var lista = new List<Aluno>();
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();
                var cmd = new MySqlCommand("SELECT * FROM Alunos", conexao);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Aluno
                        {
                            Id = reader.GetInt32("Id"),
                            Nome = reader.GetString("Nome"),
                            CPF = reader.GetString("CPF"),
                            Endereco = reader.GetString("Endereco"),
                            Telefone = reader.GetString("Telefone")
                        });
                    }
                }
            }
            return lista;
        }

        // UPDATE
        public static void AtualizarAluno(Aluno aluno)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();
                var cmd = new MySqlCommand(
                    "UPDATE Alunos SET Nome=@Nome, CPF=@CPF, Endereco=@Endereco, Telefone=@Telefone WHERE Id=@Id",
                    conexao);
                cmd.Parameters.AddWithValue("@Id", aluno.Id);
                cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
                cmd.Parameters.AddWithValue("@CPF", aluno.CPF);
                cmd.Parameters.AddWithValue("@Endereco", aluno.Endereco);
                cmd.Parameters.AddWithValue("@Telefone", aluno.Telefone);
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public static void RemoverAluno(int id)
        {
            using (var conexao = Conexao.ObterConexao())
            {
                conexao.Open();
                var cmd = new MySqlCommand("DELETE FROM Alunos WHERE Id=@Id", conexao);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}