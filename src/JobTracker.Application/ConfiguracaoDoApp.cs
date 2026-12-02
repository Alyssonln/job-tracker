namespace JobTracker.Application;

/// <param name="NomeDoProduto">Nome exibido na interface e nos e-mails (configuração central, produto.json).</param>
/// <param name="Url">Endereço público do app, base dos links enviados por e-mail. Vem da configuração,
/// nunca da requisição, para que um cabeçalho Host forjado não desvie os links.</param>
public sealed record ConfiguracaoDoApp(string NomeDoProduto, Uri Url)
{
    /// <summary>Link absoluto para uma rota do SPA, com os parâmetros já codificados.</summary>
    public Uri Link(string rota, params (string Nome, string Valor)[] parametros)
    {
        var consulta = string.Join('&', parametros.Select(p => $"{Uri.EscapeDataString(p.Nome)}={Uri.EscapeDataString(p.Valor)}"));
        return new Uri(Url, consulta.Length == 0 ? rota : $"{rota}?{consulta}");
    }
}
