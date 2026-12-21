using System;
using System.Data.SqlClient;

namespace MercadoDeepzDesktop.Repository
{
    public class Conexao
    {
        // O @ permite usar a barra invertida do localdb sem dar erro no C#
        // Adicionei o TrustServerCertificate para evitar erros de SSL comuns em ambiente local
        private string connectionString = Environment.GetEnvironmentVariable("DEEPZ_CONNECTION_STRING") ?? @"Server=localhost\SQLEXPRESS;Database=deepz;Integrated Security=True;TrustServerCertificate=True;";

        public SqlConnection ObterConexao()
        {
            return new SqlConnection(connectionString);
        }
    }
}
