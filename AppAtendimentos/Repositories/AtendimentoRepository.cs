using AppAtendimentos.Entities;
using Dapper;
using dotenv.net;
using Microsoft.Data.SqlClient;

namespace AppAtendimentos.Repositories
{
    /// <summary>
    /// Uma classe para guardar os dados do atendimento num banco de dados SQLServer.
    /// </summary>
    public class AtendimentoRepository
    {
        private readonly string connectionString;

        public AtendimentoRepository()
        {
            DotEnv.Load();
            connectionString = Environment.GetEnvironmentVariable("CONNECTIONSTRING") ?? string.Empty;
        }

        public void SalvarAtendimento(Atendimento atendimento)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                var sql = """
                    INSERT INTO ATENDIMENTOS (ID, DATAHORA, NOMEUSUARIO, PERGUNTA, RESPOSTA, NIVELCRITICIDADE)
                    VALUES(@Id, @DataHora, @NomeUsuario, @Pergunta, @Resposta, @NivelCriticidade)
                """;

                connection.Execute(sql, atendimento);
            }
        }
    }
}