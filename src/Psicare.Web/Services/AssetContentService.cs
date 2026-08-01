namespace Psicare.Web.Services;

/// <summary>
/// Serviço para leitura segura do CSS principal.
/// Prioriza recurso embutido no assembly — não depende de WebRootPath.
/// </summary>
public interface IAssetContentService
{
    string ObterCssPrincipal();
}

/// <inheritdoc />
public class AssetContentService : IAssetContentService
{
    private const string RecursoCss = "Psicare.Web.wwwroot.css.psicare.css";
    private readonly IWebHostEnvironment _environment;
    private string? _cssCache;

    public AssetContentService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string ObterCssPrincipal()
    {
        if (_cssCache != null)
            return _cssCache;

        // 1) Recurso embutido no assembly (mais confiável)
        var assembly = typeof(AssetContentService).Assembly;
        using (var stream = assembly.GetManifestResourceStream(RecursoCss))
        {
            if (stream != null)
            {
                using var reader = new StreamReader(stream);
                _cssCache = reader.ReadToEnd();
                return _cssCache;
            }
        }

        // 2) Arquivo no disco — múltiplos fallbacks de caminho
        foreach (var cssPath in ObterCaminhosCss())
        {
            if (File.Exists(cssPath))
            {
                _cssCache = File.ReadAllText(cssPath);
                return _cssCache;
            }
        }

        _cssCache = string.Empty;
        return _cssCache;
    }

    private IEnumerable<string> ObterCaminhosCss()
    {
        var nomeArquivo = Path.Combine("css", "psicare.css");

        if (!string.IsNullOrWhiteSpace(_environment.WebRootPath))
            yield return Path.Combine(_environment.WebRootPath, nomeArquivo);

        if (!string.IsNullOrWhiteSpace(_environment.ContentRootPath))
            yield return Path.Combine(_environment.ContentRootPath, "wwwroot", nomeArquivo);

        yield return Path.Combine(AppContext.BaseDirectory, "wwwroot", nomeArquivo);
        yield return Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", nomeArquivo);
    }
}
