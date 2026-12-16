using AppAtendimentos.Entities;
using dotenv.net;
using OpenAI.Chat;

namespace AppAtendimentos.Clients
{
    /// <summary>
    /// Classe para integração com a API da OpenAI
    /// </summary>
    public class OpenAiClient
    {
        private readonly string apiKey;
        public OpenAiClient()
        {
            DotEnv.Load();
            apiKey = Environment.GetEnvironmentVariable("GPTKEY") ?? string.Empty;
        }

        public string Enviar(Atendimento atendimento)
        {
            List<ChatMessage> mensagens =
            [
                new SystemChatMessage("""
                    Você é um atendente de suporte técnico de informática.
                    Responda em português, de forma clara e objetiva.
                    Seja cordial e trate o usuário pelo seu nome.
                    Explique soluções técnicas passo a passo.
                    Detalhe sua resposta conforme o nível de criticidade da pergunta do usuário.
                    Não responda perguntas que não sejam relacionadas a tecnologia.
                """),

                new UserChatMessage($"""
                    Nome do usuário: {atendimento.NomeUsuario},
                    Pergunta: {atendimento.Pergunta},
                    Nível de criticidade: {atendimento.NivelCriticidade}
                """),
            ];

            var client = new ChatClient("gpt-6-luna", apiKey);

            ChatCompletion resposta = client.CompleteChatAsync(mensagens).Result;

            return resposta.Content.First().Text;
        }
    }
}