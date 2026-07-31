namespace Formatura.Api.DTOs;

public class CriarTurmaDto
{
    public int IdEmpresa { get; set; }

    public string NomeTurma { get; set; } = string.Empty;

    public int AnoFormatura { get; set; }
}