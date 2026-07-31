using System.ComponentModel.DataAnnotations;

namespace Formatura.Api.Models;
public class Turma
{
    [Key]
    public int IdTurma { get; set; }

    public int IdEmpresa { get; set; }

    public string NomeTurma { get; set; }

    public int AnoFormatura { get; set; }

    public string Status { get; set; }

    public Empresa Empresa { get; set; }

    public ICollection<Pedido> Pedidos { get; set; }
}