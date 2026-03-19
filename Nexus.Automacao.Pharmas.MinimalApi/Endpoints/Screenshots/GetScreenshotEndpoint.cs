using Nexus.Automacao.Pharmas.MinimalApi.Common;

namespace Nexus.Automacao.Pharmas.MinimalApi.Endpoints.Screenshots;

public class GetScreenshotEndpoint : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/v1/screenshots", async (string path, IConfiguration config) =>
        {
            if (string.IsNullOrEmpty(path))
                return Results.BadRequest("Parametro 'path' obrigatorio.");

            var basePath = config["Screenshots:BasePath"] ?? "screenshots";

            // Se o path ja eh absoluto e comeca com o basePath, usa direto
            // (compatibilidade com logs antigos que gravaram path absoluto)
            string filePath;
            if (path.StartsWith(basePath) || Path.IsPathRooted(path))
            {
                filePath = path;
            }
            else
            {
                filePath = Path.Combine(basePath, path.Replace('/', Path.DirectorySeparatorChar));
            }

            // Seguranca: impedir path traversal
            var fullBase = Path.GetFullPath(basePath);
            var fullFile = Path.GetFullPath(filePath);
            if (!fullFile.StartsWith(fullBase))
                return Results.Forbid();

            if (!File.Exists(filePath))
                return Results.NotFound();

            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            var contentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream"
            };

            var bytes = await File.ReadAllBytesAsync(filePath);
            return Results.File(bytes, contentType, Path.GetFileName(filePath));
        })
        .WithName("GetScreenshot")
        .WithTags("Screenshots")
        .WithSummary("Retorna o arquivo de screenshot pelo caminho relativo")
        .Produces(200)
        .Produces(404);
    }
}
