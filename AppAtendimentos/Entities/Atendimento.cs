using AppAtendimentos.Enums;

namespace AppAtendimentos.Entities
{
    /// <summary>
    /// Modelo de entidade para representar o atendimento.
    /// </summary>
    public class Atendimento
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DataHora { get; set; } = DateTime.Now;
        public string NomeUsuario { get; set; } = string.Empty;
        public string Pergunta { get; set; } = string.Empty;
        public string Resposta { get; set; } = string.Empty;
        public NivelCriticidade NivelCriticidade { get; set; }
    }
}