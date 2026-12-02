namespace JobTracker.Application.Abstractions;

/// <summary>Resultado de um comando que não devolve dados.</summary>
public readonly record struct Unit
{
    public static Unit Value => default;
}
