# Casos de uso com handlers próprios, sem MediatR

Os controllers da API são finos e chamam diretamente handlers de casos de uso da camada Application, definidos por interfaces próprias (um handler por comando ou consulta), registrados na injeção de dependência. Comportamentos transversais (validação, logging) são aplicados com decorators. Não usamos MediatR nem outra biblioteca de mediação.

O MediatR, padrão de fato em projetos .NET com Clean Architecture, passou a ter licença comercial em 2025. Para o tamanho deste projeto, handlers explícitos dão o mesmo desacoplamento entre API e casos de uso sem dependência externa, sem registro de chave de licença e sem a indireção de um mediador: o controller mostra exatamente qual handler é executado.

## Considered Options

- MediatR com licença gratuita para uso pessoal — descartado: dependência com licença comercial e chave a gerenciar, sem ganho funcional aqui.
- Alternativa gratuita com a mesma ideia (Mediator gerado em compilação, Wolverine) — descartada: troca uma dependência por outra menos conhecida, mantendo a indireção.
