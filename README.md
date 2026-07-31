# Formatura API by Pixel House

API desenvolvida em ASP.NET Core 8 utilizando Entity Framework Core, SQL Server e Stored Procedure.

## Execução local
1. Suba o SQL Server: `docker compose up -d`
2. Execute as migrations: `dotnet ef database update`
3. Execute os scripts da pasta `Scripts`:
   - `001_data.sql` (massa de dados)
   - `002_procedure_sp_ConsolidarVendasMensais.sql` (criação da Stored Procedure)
4. Inicie a API: `dotnet run`

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| **GET** | `/api/turmas/{id}` | Retorna os dados da turma com total de pedidos aprovados e receita total. |
| **POST** | `/api/turmas` | Cria uma nova turma. |
| **POST** | `/api/relatorios/consolidar` | Executa a Stored Procedure `sp_ConsolidarVendasMensais`. |
| **GET** | `/api/relatorios/vendas-mensais` | Retorna o relatório consolidado de vendas mensais. |

## Decisões de Design

- Arquitetura em camadas (Controller + Service + Entity Framework Core).
- DTOs para separar contratos da API das entidades.
- SQL Server com Migrations para versionamento do banco.
- Stored Procedure responsável pela consolidação mensal das vendas, evitando duplicidade de registros.