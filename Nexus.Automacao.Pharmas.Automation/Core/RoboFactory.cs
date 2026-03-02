using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Nexus.Automacao.Pharmas.Automation.Core;

/// <summary>
/// Factory para criacao de instancias de robos
/// </summary>
public class RoboFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RoboFactory> _logger;
    private readonly Dictionary<string, Type> _roboTypes = new();

    public RoboFactory(IServiceProvider serviceProvider, ILogger<RoboFactory> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// Registra um tipo de robo
    /// </summary>
    public void RegisterRoboType<T>(string tipoRobo) where T : IRoboAutomation
    {
        _roboTypes[tipoRobo.ToUpper()] = typeof(T);
        _logger.LogInformation("Tipo de robo registrado: {TipoRobo} -> {Type}", tipoRobo, typeof(T).Name);
    }

    /// <summary>
    /// Cria uma instancia do robo pelo tipo
    /// </summary>
    public IRoboAutomation CreateRobo(string tipoRobo)
    {
        var tipoUpper = tipoRobo.ToUpper();

        if (!_roboTypes.TryGetValue(tipoUpper, out var roboType))
        {
            throw new ArgumentException($"Tipo de robo nao registrado: {tipoRobo}");
        }

        _logger.LogInformation("Criando instancia do robo: {TipoRobo}", tipoRobo);
        return (IRoboAutomation)_serviceProvider.GetRequiredService(roboType);
    }

    /// <summary>
    /// Verifica se um tipo de robo esta registrado
    /// </summary>
    public bool IsRegistered(string tipoRobo)
    {
        return _roboTypes.ContainsKey(tipoRobo.ToUpper());
    }

    /// <summary>
    /// Lista todos os tipos de robos registrados
    /// </summary>
    public IEnumerable<string> GetRegisteredTypes()
    {
        return _roboTypes.Keys;
    }
}
