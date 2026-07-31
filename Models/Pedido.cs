using System.ComponentModel.DataAnnotations;

namespace Formatura.Api.Models;
public class Pedido
{
    [Key]
    public int IdPedido { get; set; }

    public int IdTurma { get; set; }

    public DateTime DataPedido { get; set; }

    public string Produto { get; set; }

    public decimal Valor { get; set; }

    public string Status { get; set; }

    public Turma Turma { get; set; }
}