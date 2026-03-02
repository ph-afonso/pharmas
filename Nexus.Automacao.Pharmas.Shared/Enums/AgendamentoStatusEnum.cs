namespace Nexus.Automacao.Pharmas.Shared.Enums;

/// <summary>
/// Status de uma solicitacao de agendamento
/// </summary>
public enum AgendamentoStatusEnum
{
    /// <summary>Aguardando processamento na fila</summary>
    Pendente = 1,

    /// <summary>Worker pegou o item e esta processando</summary>
    EmProcessamento = 2,

    /// <summary>Aguardando resposta do portal</summary>
    AguardandoPortal = 3,

    /// <summary>Concluido com sucesso</summary>
    Sucesso = 4,

    /// <summary>Falhou, pode tentar novamente</summary>
    Erro = 5,

    /// <summary>Falhou, nao tentar novamente</summary>
    ErroFatal = 6,

    /// <summary>Cancelado manualmente</summary>
    Cancelado = 7,

    /// <summary>Expirou por timeout</summary>
    Expirado = 8
}
