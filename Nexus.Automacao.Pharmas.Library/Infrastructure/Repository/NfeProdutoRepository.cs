using Dapper;
using Microsoft.Extensions.Configuration;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Entities;
using Nexus.Automacao.Pharmas.Library.Infrastructure.Repository.Interfaces;

namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Repository;

public class NfeProdutoRepository : NewsitexBaseRepository, INfeProdutoRepository
{
    private const string SqlGetProdutosByChaveNfe = @"
        SELECT
            t.item.value('(cProd)[1]', 'VARCHAR(50)') AS Sku,
            t.item.value('(cEAN)[1]', 'VARCHAR(20)') AS Ean,
            t.item.value('(xProd)[1]', 'VARCHAR(200)') AS Descricao,
            t.item.value('(qCom)[1]', 'FLOAT') AS Quantidade,
            t.item.value('(NCM)[1]', 'VARCHAR(15)') AS Ncm,
            t.item.value('(xPed)[1]', 'VARCHAR(20)') AS Pedido,
            @CHAVE_NFE AS ChaveNfe
        FROM RepositorioXML.dbo.tb_xml xml WITH (NOLOCK)
        CROSS APPLY (
            SELECT CAST(REPLACE(REPLACE(CAST(xml.xml AS VARCHAR(MAX)),
                'xmlns=""http://www.portalfiscal.inf.br/nfe""', ''),
                '<?xml version=""1.0"" encoding=""UTF-8""?>', '') AS XML)
        ) AS XML_Limpo(Doc)
        CROSS APPLY XML_Limpo.Doc.nodes('//prod') AS t(item)
        WHERE xml.CHAVE_ACESSO = @CHAVE_NFE";

    public NfeProdutoRepository(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<IEnumerable<NfeProduto>> GetProdutosByChaveNfeAsync(string chaveNfe)
    {
        using var connection = CreateConnection();
        return await connection.QueryAsync<NfeProduto>(SqlGetProdutosByChaveNfe, new { CHAVE_NFE = chaveNfe });
    }

    public async Task<IEnumerable<NfeProduto>> GetProdutosByChavesNfeAsync(IEnumerable<string> chavesNfe)
    {
        var resultado = new List<NfeProduto>();

        using var connection = CreateConnection();

        foreach (var chave in chavesNfe)
        {
            var produtos = await connection.QueryAsync<NfeProduto>(SqlGetProdutosByChaveNfe, new { CHAVE_NFE = chave });
            resultado.AddRange(produtos);
        }

        return resultado;
    }
}
