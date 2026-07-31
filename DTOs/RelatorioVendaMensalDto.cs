namespace Formatura.Api.DTOs;

public class RelatorioVendaMensalDto
{
    public int IdEmpresa { get; set; }

    public DateTime MesReferencia { get; set; }

    public string RazaoSocial { get; set; } = string.Empty;

    public int TotalPedidos { get; set; }

    public decimal ReceitaTotal { get; set; }

    public DateTime DataCarga { get; set; }
}