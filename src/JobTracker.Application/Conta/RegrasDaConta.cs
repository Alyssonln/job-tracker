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
}
