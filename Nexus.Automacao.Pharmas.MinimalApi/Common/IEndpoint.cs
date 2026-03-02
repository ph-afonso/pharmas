namespace Nexus.Automacao.Pharmas.MinimalApi.Common;

/// <summary>
/// Interface para endpoints da Minimal API
/// </summary>
public interface IEndpoint
{
    static abstract void Map(IEndpointRouteBuilder app);
}
