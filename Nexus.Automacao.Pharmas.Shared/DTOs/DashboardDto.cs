namespace Nexus.Automacao.Pharmas.Shared.DTOs;

/// <summary>
/// DTO de resumo do dashboard
/// </summary>
public class DashboardResumoResponse
{
    public int TotalPendentes { get; set; }
    public int TotalEmProcessamento { get; set; }
    public int TotalSucessoHoje { get; set; }
    public int TotalErroHoje { get; set; }
    public int TotalCanceladoHoje { get; set; }
    public decimal TaxaSucessoHoje { get; set; }
    public List<DashboardPorRoboResponse> PorRobo { get; set; } = new();
    public List<DashboardPorFilialResponse> PorFilial { get; set; } = new();
}

/// <summary>
/// DTO de estatisticas por tipo de robo
/// </summary>
public class DashboardPorRoboResponse
{
    public int CodRoboTipo { get; set; }
    public string DsRoboTipo { get; set; } = string.Empty;
    public int Pendentes { get; set; }
    public int EmProcessamento { get; set; }
    public int SucessoHoje { get; set; }
    public int ErroHoje { get; set; }
}

/// <summary>
/// DTO de estatisticas por filial
/// </summary>
public class DashboardPorFilialResponse
{
    public int CodFilial { get; set; }
    public string DsFilialSigla { get; set; } = string.Empty;
    public int Pendentes { get; set; }
    public int EmProcessamento { get; set; }
    public int SucessoHoje { get; set; }
    public int ErroHoje { get; set; }
}

/// <summary>
/// DTO para filtros de listagem de solicitacoes
/// </summary>
public class AgendamentoSolicitacaoFiltro
{
    public int? CodRoboTipo { get; set; }
    public int? CodRoboConfiguracao { get; set; }
    public int? CodAgendamentoStatus { get; set; }
    public string? CodReferenciaExterna { get; set; }
    public DateTime? DtCriacaoInicio { get; set; }
    public DateTime? DtCriacaoFim { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 50;
}

/// <summary>
/// DTO de resposta paginada
/// </summary>
/// <typeparam name="T">Tipo do item</typeparam>
public class PaginatedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalPaginas => TamanhoPagina > 0 ? (int)Math.Ceiling(TotalItems / (double)TamanhoPagina) : 0;
    public bool TemProximaPagina => Pagina < TotalPaginas;
    public bool TemPaginaAnterior => Pagina > 1;
}
