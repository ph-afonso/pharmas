namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

/// <summary>
/// Repositorio para operacoes de ocorrencias no banco Newsitex (FemsaZeus)
/// </summary>
public interface IOcorrenciaNewsitexRepository
{
    /// <summary>
    /// Verifica se existe ocorrencia aberta para a chave NFe informada.
    /// Retorna tipo da ocorrencia, dados do conhecimento e filial.
    /// </summary>
    Task<OcorrenciaAbertaDto?> GetOcorrenciaAbertaAsync(string chaveNfe);

    /// <summary>
    /// Obtem dados do conhecimento (CTE) a partir da chave NFe.
    /// Retorna COD_CONHECIMENTOS, IDENT_FILIAIS, NR_IMPRESSO_CONHECIMENTOS.
    /// </summary>
    Task<DadosConhecimentoDto?> GetDadosConhecimentoAsync(string chaveNfe);

    /// <summary>
    /// Encerra uma ocorrencia via PR_ENCERRA_OCORRENCIAS_MASSA.
    /// </summary>
    Task EncerrarOcorrenciaAsync(int codConhecimentos, int codUsuario, int codFilial, int codOcorrenciaTipo);

    /// <summary>
    /// Abre uma ocorrencia tipo 140 via PR_I_TB_OCORRENCIAS_MASSA.
    /// </summary>
    Task AbrirOcorrencia140Async(int identFilial, int nrImpressoConhecimentos, int codUsuario, int codFilial, string observacao);

    /// <summary>
    /// Obtem o COD_OCORRENCIAS da ultima ocorrencia 140 aberta para o conhecimento.
    /// </summary>
    Task<int?> GetCodOcorrencia140AbertaAsync(int nrImpressoConhecimentos, int codFilial);

    /// <summary>
    /// Vincula um arquivo (screenshot/PDF) a uma ocorrencia via TB_OCORRENCIAS_TRATATIVAS.
    /// Segue o mesmo padrao do Nexus.AgendamentoDPA.
    /// </summary>
    Task VincularAnexoOcorrenciaAsync(int codOcorrencia, string nomeArquivo, byte[] arquivoBytes);
}

/// <summary>
/// Ocorrencia aberta encontrada para uma NFe
/// </summary>
public class OcorrenciaAbertaDto
{
    public int CodOcorrenciaTipo { get; set; }
    public int IdentFilial { get; set; }
    public int NrOcorrencia { get; set; }
    public string? Observacao { get; set; }
    public DateTime? DataAgendamento { get; set; }
    public string? HoraAgendamento { get; set; }
}

/// <summary>
/// Dados do conhecimento (CTE) associado a uma NFe
/// </summary>
public class DadosConhecimentoDto
{
    public int CodConhecimentos { get; set; }
    public int IdentFilial { get; set; }
    public int NrImpressoConhecimentos { get; set; }
    public int CodFilial { get; set; }
}
