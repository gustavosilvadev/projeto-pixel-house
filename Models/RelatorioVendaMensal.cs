namespace Formatura.Api.Models;
public class RelatorioVendaMensal
{
    public int IdEmpresa { get; set; }

    public DateTime MesReferencia { get; set; }

    public string RazaoSocial { get; set; }

    public int TotalPedidos { get; set; }

    public decimal ReceitaTotal { get; set; }

    public DateTime DataCarga { get; set; }
}