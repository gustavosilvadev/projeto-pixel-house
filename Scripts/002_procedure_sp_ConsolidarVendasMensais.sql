CREATE OR ALTER PROCEDURE sp_ConsolidarVendasMensais
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MesReferencia DATE =
        DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

    INSERT INTO RelatorioVendasMensais
    (
        IdEmpresa,
        MesReferencia,
        RazaoSocial,
        TotalPedidos,
        ReceitaTotal,
        DataCarga
    )
    SELECT
        e.IdEmpresa,
        @MesReferencia,
        e.RazaoSocial,
        COUNT(p.IdPedido),
        SUM(p.Valor),
        GETDATE()
    FROM Empresas e
        INNER JOIN Turmas t
            ON t.IdEmpresa = e.IdEmpresa
        INNER JOIN Pedidos p
            ON p.IdTurma = t.IdTurma
    WHERE
        e.Status = 'ATIVO'
        AND t.Status = 'ATIVA'
        AND p.Status = 'APROVADO'
        AND YEAR(p.DataPedido) = YEAR(GETDATE())
        AND MONTH(p.DataPedido) = MONTH(GETDATE())
        AND NOT EXISTS
        (
            SELECT 1
            FROM RelatorioVendasMensais r
            WHERE
                r.IdEmpresa = e.IdEmpresa
                AND r.MesReferencia = @MesReferencia
        )
    GROUP BY
        e.IdEmpresa,
        e.RazaoSocial;
END


-- EXEC sp_ConsolidarVendasMensais;