using AppAtendimentos.Clients;
using AppAtendimentos.Entities;
using AppAtendimentos.Enums;
using AppAtendimentos.Repositories;

namespace AppAtendimentos.Services
{
    /// <summary>
    /// Uma classe de serviço para executar um atendimento.
    /// </summary>
    public class AtendimentoService
    {
        /// <summary>
        /// Método para executar um novo atendimento ao usuário.
        /// </summary>
        public void RealizarAtendimento()
        {
            Console.WriteLine("\nAtendimento de Suporte Inteligente\n");

            var atendimento = new Atendimento();

            Console.Write("Nome       | ");
            atendimento.NomeUsuario = Console.ReadLine() ?? string.Empty;

            Console.Write("Pergunta   | ");
            atendimento.Pergunta = Console.ReadLine() ?? string.Empty;

            foreach (var item in Enum.GetValues<NivelCriticidade>())
            {
                Console.WriteLine($"\t{(int)item} - {item}");
            }

            Console.Write("Criticidade | ");
            atendimento.NivelCriticidade = (NivelCriticidade)int.Parse(Console.ReadLine() ?? string.Empty);

            var openAiClient = new OpenAiClient();

            var resposta = openAiClient.Enviar(atendimento);

            Console.WriteLine("\nResposta\n");
            Console.WriteLine(resposta);

            atendimento.Resposta = resposta;

            var atendimentoRepository = new AtendimentoRepository();

            atendimentoRepository.SalvarAtendimento(atendimento);

            Console.WriteLine("\nAtendimento realizado com sucesso!\n");
        }
    }
}