using AppAtendimentos.Services;

var atendimentoService = new AtendimentoService();
atendimentoService.RealizarAtendimento();

Console.WriteLine("\nPressione qualquer tecla para encerrar...");
Console.ReadKey();
