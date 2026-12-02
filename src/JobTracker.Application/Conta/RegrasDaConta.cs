using System.Globalization;
using System.Net.Mail;

namespace JobTracker.Application.Conta;

/// <summary>Regras de acesso à conta, num só lugar para a validação, o Identity e as mensagens.</summary>
public static class RegrasDaConta
{
    /// <summary>Senha: só comprimento mínimo, sem regras de composição.</summary>
    public const int TamanhoMinimoDaSenha = 8;

    public const int TamanhoMaximoDoNome = 100;

    /// <summary>Falhas de login seguidas que bloqueiam a conta.</summary>
    public const int TentativasAntesDoBloqueio = 5;

    public static readonly TimeSpan DuracaoDoBloqueio = TimeSpan.FromMinutes(15);

    /// <summary>Validade dos links enviados por e-mail (confirmação, recuperação, troca de e-mail).</summary>
    public static readonly TimeSpan ValidadeDosLinksPorEmail = TimeSpan.FromHours(1);

    /// <summary>Senha abaixo do tamanho mínimo (ou ausente).</summary>
    public static bool SenhaCurta(string? senha) => (senha ?? string.Empty).Length < TamanhoMinimoDaSenha;

    /// <summary>Mensagem de senha curta, a mesma no cadastro e na redefinição.</summary>
    public static readonly string MensagemDeSenhaCurta = $"A senha deve ter pelo menos {TamanhoMinimoDaSenha} caracteres.";

    /// <summary>A validade dos links como aparece nos e-mails ("1 hora").</summary>
    public static string ValidadeDosLinksPorExtenso
    {
        get
        {
            var horas = ValidadeDosLinksPorEmail.TotalHours.ToString(CultureInfo.InvariantCulture);
            return horas == "1" ? "1 hora" : $"{horas} horas";
        }
    }

    /// <summary>Formato aceito para e-mail: um endereço só, sem espaços sobrando, com domínio que tenha ponto.</summary>
    public static bool EmailValido(string? email)
    {
        var limpo = email?.Trim();
        return !string.IsNullOrEmpty(limpo)
            && MailAddress.TryCreate(limpo, out var endereco)
            && endereco.Address == limpo
            && endereco.Host.Contains('.', StringComparison.Ordinal);
    }
}
