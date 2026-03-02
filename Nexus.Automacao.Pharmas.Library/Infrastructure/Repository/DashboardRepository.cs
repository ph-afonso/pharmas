using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;
using Nexus.Automacao.Pharmas.Shared.DTOs;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class DashboardRepository : BaseRepository, IDashboardRepository
{
    public DashboardRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<DashboardResumoResponse> GetResumoAsync()
    {
        const string sql = @"
            -- Totais gerais
            SELECT
                SUM(CASE WHEN COD_AGENDAMENTO_STATUS = 1 THEN 1 ELSE 0 END) AS TotalPendentes,
                SUM(CASE WHEN COD_AGENDAMENTO_STATUS = 2 THEN 1 ELSE 0 END) AS TotalEmProcessamento,
                SUM(CASE WHEN COD_AGENDAMENTO_STATUS = 3 AND CAST(DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TotalSucessoHoje,
                SUM(CASE WHEN COD_AGENDAMENTO_STATUS = 4 AND CAST(DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TotalErroHoje,
                SUM(CASE WHEN COD_AGENDAMENTO_STATUS = 5 AND CAST(DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS TotalCanceladoHoje
            FROM TB_AGENDAMENTO_SOLICITACAO
            WHERE FL_EXCLUIDO = 0;

            -- Por tipo de robo
            SELECT
                s.COD_ROBO_TIPO AS CodRoboTipo,
                r.DS_ROBO_TIPO AS DsRoboTipo,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 1 THEN 1 ELSE 0 END) AS Pendentes,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 2 THEN 1 ELSE 0 END) AS EmProcessamento,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 3 AND CAST(s.DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS SucessoHoje,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 4 AND CAST(s.DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS ErroHoje
            FROM TB_AGENDAMENTO_SOLICITACAO s
            INNER JOIN TB_ROBO_TIPO r ON s.COD_ROBO_TIPO = r.COD_ROBO_TIPO
            WHERE s.FL_EXCLUIDO = 0
            GROUP BY s.COD_ROBO_TIPO, r.DS_ROBO_TIPO
            ORDER BY r.DS_ROBO_TIPO;

            -- Por filial (top 10 com mais atividade hoje)
            SELECT TOP 10
                c.COD_FILIAL AS CodFilial,
                c.DS_FILIAL_SIGLA AS DsFilialSigla,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 1 THEN 1 ELSE 0 END) AS Pendentes,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 2 THEN 1 ELSE 0 END) AS EmProcessamento,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 3 AND CAST(s.DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS SucessoHoje,
                SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 4 AND CAST(s.DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS ErroHoje
            FROM TB_AGENDAMENTO_SOLICITACAO s
            INNER JOIN TB_ROBO_CONFIGURACAO c ON s.COD_ROBO_CONFIGURACAO = c.COD_ROBO_CONFIGURACAO
            WHERE s.FL_EXCLUIDO = 0
            GROUP BY c.COD_FILIAL, c.DS_FILIAL_SIGLA
            ORDER BY (SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 1 THEN 1 ELSE 0 END) +
                      SUM(CASE WHEN s.COD_AGENDAMENTO_STATUS = 2 THEN 1 ELSE 0 END) +
                      SUM(CASE WHEN CAST(s.DT_FIM_PROCESSAMENTO AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END)) DESC";

        using var connection = CreateConnection();
        using var multi = await connection.QueryMultipleAsync(sql);

        var totais = await multi.ReadFirstAsync<dynamic>();
        var porRobo = (await multi.ReadAsync<DashboardPorRoboResponse>()).ToList();
        var porFilial = (await multi.ReadAsync<DashboardPorFilialResponse>()).ToList();

        var totalSucessoHoje = (int)(totais.TotalSucessoHoje ?? 0);
        var totalErroHoje = (int)(totais.TotalErroHoje ?? 0);
        var totalProcessadoHoje = totalSucessoHoje + totalErroHoje;

        return new DashboardResumoResponse
        {
            TotalPendentes = (int)(totais.TotalPendentes ?? 0),
            TotalEmProcessamento = (int)(totais.TotalEmProcessamento ?? 0),
            TotalSucessoHoje = totalSucessoHoje,
            TotalErroHoje = totalErroHoje,
            TotalCanceladoHoje = (int)(totais.TotalCanceladoHoje ?? 0),
            TaxaSucessoHoje = totalProcessadoHoje > 0 ? Math.Round((decimal)totalSucessoHoje / totalProcessadoHoje * 100, 2) : 0,
            PorRobo = porRobo,
            PorFilial = porFilial
        };
    }
}
