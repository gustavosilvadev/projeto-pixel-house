namespace Formatura.Api.DTOs;

public class TurmaDetalhesDto
{
    public int IdTurma { get; set; }

    public string NomeTurma { get; set; } = string.Empty;

    public int AnoFormatura { get; set; }

    public string Status { get; set; } = string.Empty;

    public int TotalPedidosAprovados { get; set; }

    public decimal ReceitaTotal { get; set; }
}