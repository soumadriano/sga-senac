using MySql.Data.MySqlClient;
using System;

namespace SGA.Data
{
    public static class Conexao
    {
        private static string connectionString = "Server=localhost;Database=SGA;Uid=root;Pwd=root;";

        public static MySqlConnection ObterConexao()
        {
            return new MySqlConnection(connectionString);
        }

        public static void TestarConexao()
        {
            try
            {
                using (var conexao = ObterConexao())
                {
                    conexao.Open();
                    Console.WriteLine("✅ Conexão com MySQL funcionando!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erro: {ex.Message}");
            }
        }
    }
}