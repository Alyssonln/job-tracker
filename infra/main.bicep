// Infraestrutura do JobTracker no Azure, a custo zero: App Service F1 (Linux), Azure SQL no limite
// gratuito com AutoPause, Application Insights, Azure Communication Services (e-mail) e alertas.
// Aplicada pelo workflow "Provisionar infraestrutura" (.github/workflows/provisionar.yml).
targetScope = 'resourceGroup'

@description('Região dos recursos: uma em que a assinatura possa criar o Azure SQL e o plano F1 Linux (o wizard consulta).')
@allowed([
  'brazilsouth'
  'eastus'
  'centralus'
  'westus3'
  'francecentral'
  'swedencentral'
])
param regiao string

@description('Nome do app: vira <nome>.azurewebsites.net e prefixo dos demais recursos. Ex.: jobtracker ou jobtracker-<sufixo>.')
@minLength(3)
@maxLength(40)
param nomeDoApp string

@description('E-mail que recebe o alerta de orçamento.')
param emailDosAlertas string

@description('Nome (login) da identidade administradora do Azure SQL: a identidade do GitHub (OIDC) que provisiona e roda as migrations.')
param administradorDoBancoNome string

@description('Client ID (application ID) dessa identidade no Microsoft Entra ID.')
param administradorDoBancoClientId string

@description('Primeiro dia do mês em que o orçamento começa a valer (yyyy-MM-01). Fixo, para reaplicar sem mudanças.')
param inicioDoOrcamento string

@description('Limite mensal do orçamento, na moeda de cobrança da assinatura.')
param limiteDoOrcamento int = 1

var nomeDoBanco = 'jobtracker'
// Onde o Communication Services guarda os dados das mensagens, conforme a região escolhida.
var localizacoesDosDados = {
  brazilsouth: 'Brazil'
  eastus: 'United States'
  centralus: 'United States'
  westus3: 'United States'
  francecentral: 'France'
  swedencentral: 'Europe'
}
var localizacaoDosDados = localizacoesDosDados[regiao]

// Observabilidade: logs com retenção de 30 dias e teto diário para ficar na cota gratuita (5 GB/mês).
resource workspace 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: '${nomeDoApp}-logs'
  location: regiao
  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
    workspaceCapping: {
      dailyQuotaGb: json('0.15')
    }
  }
}

resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: '${nomeDoApp}-insights'
  location: regiao
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: workspace.id
    // IP do cliente mascarado (padrão): nunca guardar o IP de quem usa o app.
    DisableIpMasking: false
    RetentionInDays: 30
  }
}

// Banco: só autenticação pelo Entra ID; no limite gratuito, pausa em vez de cobrar excedente.
resource sqlServer 'Microsoft.Sql/servers@2023-08-01' = {
  name: '${nomeDoApp}-sql'
  location: regiao
  properties: {
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: true
      login: administradorDoBancoNome
      sid: administradorDoBancoClientId
      tenantId: subscription().tenantId
      principalType: 'Application'
    }
  }
}

// Libera conexões vindas de serviços do Azure (o App Service); o deploy abre e fecha uma regra
// temporária para o IP do runner do GitHub.
resource sqlFirewallAzure 'Microsoft.Sql/servers/firewallRules@2023-08-01' = {
  parent: sqlServer
  name: 'AllowAllWindowsAzureIps'
  properties: {
    startIpAddress: '0.0.0.0'
    endIpAddress: '0.0.0.0'
  }
}

resource sqlDatabase 'Microsoft.Sql/servers/databases@2023-08-01' = {
  parent: sqlServer
  name: nomeDoBanco
  location: regiao
  sku: {
    name: 'GP_S_Gen5_2'
    tier: 'GeneralPurpose'
    family: 'Gen5'
    capacity: 2
  }
  properties: {
    useFreeLimit: true
    freeLimitExhaustionBehavior: 'AutoPause'
    autoPauseDelay: 60
    minCapacity: json('0.5')
    maxSizeBytes: 34359738368
    // Backups na própria região: sem cópia para outro país (LGPD).
    requestedBackupStorageRedundancy: 'Local'
  }
}

// E-mail de conta: domínio gerenciado pelo Azure, sem rastreamento de abertura e cliques.
resource emailService 'Microsoft.Communication/emailServices@2023-04-01' = {
  name: '${nomeDoApp}-email'
  location: 'global'
  properties: {
    dataLocation: localizacaoDosDados
  }
}

resource emailDomain 'Microsoft.Communication/emailServices/domains@2023-04-01' = {
  parent: emailService
  name: 'AzureManagedDomain'
  location: 'global'
  properties: {
    domainManagement: 'AzureManaged'
    userEngagementTracking: 'Disabled'
  }
}

resource communication 'Microsoft.Communication/communicationServices@2023-04-01' = {
  name: '${nomeDoApp}-acs'
  location: 'global'
  properties: {
    dataLocation: localizacaoDosDados
    linkedDomains: [
      emailDomain.id
    ]
  }
}

// Identidade do app no banco. Atribuída pelo usuário porque o client ID dela é conhecido aqui: o
// workflow cria o usuário do banco pelo SID, sem precisar ler o diretório do Entra ID.
resource identidadeDoBanco 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: '${nomeDoApp}-banco'
  location: regiao
}

// App: plano gratuito F1 (Linux), .NET 10. Identidade atribuída pelo sistema para o e-mail e a do
// banco acima; nenhuma senha ou chave de acesso.
resource plano 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: '${nomeDoApp}-plano'
  location: regiao
  kind: 'linux'
  sku: {
    name: 'F1'
    tier: 'Free'
  }
  properties: {
    reserved: true
  }
}

resource webApp 'Microsoft.Web/sites@2024-04-01' = {
  name: nomeDoApp
  location: regiao
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned, UserAssigned'
    userAssignedIdentities: {
      '${identidadeDoBanco.id}': {}
    }
  }
  properties: {
    serverFarmId: plano.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      appCommandLine: 'dotnet JobTracker.Api.dll'
      alwaysOn: false // indisponível no F1: o app dorme sem uso e o SPA mostra "Acordando o servidor…"
      ftpsState: 'Disabled'
      minTlsVersion: '1.2'
      http20Enabled: true
      appSettings: [
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: appInsights.properties.ConnectionString
        }
        {
          name: 'App__Url'
          value: 'https://${nomeDoApp}.azurewebsites.net'
        }
        {
          name: 'Email__Provedor'
          value: 'AzureCommunicationServices'
        }
        {
          name: 'Email__Endpoint'
          value: 'https://${communication.properties.hostName}'
        }
        {
          name: 'Email__Remetente'
          value: 'DoNotReply@${emailDomain.properties.mailFromSenderDomain}'
        }
      ]
      connectionStrings: [
        {
          name: 'JobTracker'
          type: 'SQLAzure'
          connectionString: 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Database=${nomeDoBanco};Authentication=Active Directory Managed Identity;User Id=${identidadeDoBanco.properties.clientId};Encrypt=True;Connect Timeout=60'
        }
      ]
    }
  }
}

// O app envia e-mail pelo Communication Services com a própria identidade (sem chave de acesso).
var contributorRoleId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'b24988ac-6180-42a0-ab88-20f7382dd24c')

resource appEnviaEmail 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: communication
  name: guid(communication.id, webApp.id, contributorRoleId)
  properties: {
    roleDefinitionId: contributorRoleId
    principalId: webApp.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

// Alerta de orçamento (gratuito). Sem alerta de métrica para a cota do banco: regras de métrica são
// cobradas, e o AutoPause já impede cobrança de excedente quando a cota gratuita acaba.
resource orcamento 'Microsoft.Consumption/budgets@2023-11-01' = {
  name: '${nomeDoApp}-orcamento'
  properties: {
    category: 'Cost'
    amount: limiteDoOrcamento
    timeGrain: 'Monthly'
    timePeriod: {
      startDate: inicioDoOrcamento
    }
    notifications: {
      gastoAcimaDoLimite: {
        enabled: true
        operator: 'GreaterThan'
        threshold: 100
        thresholdType: 'Actual'
        contactEmails: [
          emailDosAlertas
        ]
      }
    }
  }
}

output url string = 'https://${webApp.properties.defaultHostName}'
output servidorDoBanco string = sqlServer.properties.fullyQualifiedDomainName
output nomeDoServidorDoBanco string = sqlServer.name
output nomeDoBanco string = nomeDoBanco
output identidadeDoBancoNome string = identidadeDoBanco.name
output identidadeDoBancoClientId string = identidadeDoBanco.properties.clientId
