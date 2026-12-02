using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace JobTracker.Application.Email;

/// <summary>Monta e-mails de conta em HTML simples e em texto puro, com o mesmo conteúdo.</summary>
public static class ModelosDeEmail
{
    /// <summary>Escapa só o que é perigoso em HTML, mantendo acentos legíveis.</summary>
    private static readonly HtmlEncoder Html = HtmlEncoder.Create(UnicodeRanges.All);

    /// <summary>
    /// Parágrafos seguidos de um botão com o link. Todo texto é escapado no HTML, porque pode
    /// conter dados informados pela pessoa (como o nome).
    /// </summary>
    public static MensagemDeEmail Montar(string para, string assunto, IReadOnlyList<string> paragrafos, string textoDoBotao, Uri link)
    {
        ArgumentNullException.ThrowIfNull(paragrafos);
        ArgumentNullException.ThrowIfNull(link);

        var html = new StringBuilder()
            .Append("<!doctype html><html lang=\"pt-BR\"><body style=\"font-family:Arial,sans-serif;font-size:16px;line-height:1.5;color:#1f2937\">");
        foreach (var paragrafo in paragrafos)
        {
            html.Append("<p>").Append(Html.Encode(paragrafo)).Append("</p>");
        }

        var href = Html.Encode(link.AbsoluteUri);
        html.Append("<p><a href=\"").Append(href)
            .Append("\" style=\"display:inline-block;padding:10px 18px;background:#111827;color:#ffffff;text-decoration:none;border-radius:6px\">")
            .Append(Html.Encode(textoDoBotao)).Append("</a></p>")
            .Append("<p style=\"font-size:13px;color:#6b7280\">Se o botão não funcionar, copie e cole este endereço no navegador:<br>")
            .Append(href).Append("</p></body></html>");

        var texto = new StringBuilder();
        foreach (var paragrafo in paragrafos)
        {
            texto.AppendLine(paragrafo).AppendLine();
        }

        texto.Append(textoDoBotao).Append(": ").AppendLine(link.AbsoluteUri);

        return new MensagemDeEmail(para, assunto, html.ToString(), texto.ToString());
    }
}
