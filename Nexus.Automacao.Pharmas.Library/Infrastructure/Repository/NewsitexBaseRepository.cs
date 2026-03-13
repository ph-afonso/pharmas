using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

/// <summary>
/// Classe base para repositorios que conectam ao banco Newsitex
/// </summary>
public abstract class NewsitexBaseRepository
{
    private readonly string _connectionString;

    protected NewsitexBaseRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("NewsitexConnection")
            ?? throw new InvalidOperationException("Connection string 'NewsitexConnection' not found.");
    }

    protected IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
