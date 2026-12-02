using 'main.bicep'

// Valores vêm das variáveis do repositório no GitHub (Settings > Secrets and variables > Actions >
// Variables), repassadas pelo workflow. Nenhum é segredo: são nomes e identificadores.
param regiao = readEnvironmentVariable('AZURE_REGIAO', 'brazilsouth')
param nomeDoApp = readEnvironmentVariable('AZURE_NOME_DO_APP', 'jobtracker')
param emailDosAlertas = readEnvironmentVariable('EMAIL_DOS_ALERTAS', '')
param administradorDoBancoNome = readEnvironmentVariable('AZURE_ADMIN_DO_BANCO_NOME', '')
param administradorDoBancoClientId = readEnvironmentVariable('AZURE_CLIENT_ID', '')
param inicioDoOrcamento = readEnvironmentVariable('INICIO_DO_ORCAMENTO', '')
