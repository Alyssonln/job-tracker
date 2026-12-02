using JobTracker.Application.Abstractions;

namespace JobTracker.Application.Conta;

/// <summary>Envia um novo link de confirmação para o e-mail da conta da sessão atual.</summary>
public sealed record ReenviarConfirmacaoDeEmail;

public enum ResultadoDoReenvio
{
    Enviado,
    JaConfirmado,
}

internal sealed class ReenviarConfirmacaoDeEmailHandler(IContaService contas, EnvioDaConfirmacaoDeEmail confirmacao)
    : ICommandHandler<ReenviarConfirmacaoDeEmail, ResultadoDoReenvio>
{
    public async Task<ResultadoDoReenvio> HandleAsync(ReenviarConfirmacaoDeEmail command, CancellationToken cancellationToken)
    {
        // O endpoint exige sessão; sem conta aqui, o estado é inconsistente.
        var conta = await contas.ObterContaAtualAsync(cancellationToken)
            ?? throw new InvalidOperationException("Reenvio de confirmação sem conta na sessão.");

        if (conta.EmailConfirmado)
        {
            return ResultadoDoReenvio.JaConfirmado;
        }

        await confirmacao.EnviarAsync(conta.Id, cancellationToken);
        return ResultadoDoReenvio.Enviado;
    }
}
