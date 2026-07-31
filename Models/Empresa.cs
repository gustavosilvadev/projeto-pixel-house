using System.ComponentModel.DataAnnotations;

namespace Formatura.Api.Models;

public class Empresa
{
    [Key]
    public int IdEmpresa { get; set; }

    public string RazaoSocial { get; set; } = string.Empty;

    public string CNPJ { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public ICollection<Turma> Turmas { get; set; } = new List<Turma>();
}