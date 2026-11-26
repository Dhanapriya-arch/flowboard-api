targetScope = 'resourceGroup'
@description('Globally unique name for the App Service.')
param appName string
@description('Azure region for the resources.')
param location string = resourceGroup().location
@description('SQL administrator login. Use a dedicated deployment account in real environments.')
param sqlAdminLogin string
@secure()
param sqlAdminPassword string
@secure()
param jwtSigningKey string

var sqlServerName = toLower('${appName}-sql')
var databaseName = 'FlowBoard'

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: '${appName}-plan'
  location: location
  sku: { name: 'B1', tier: 'Basic' }
  properties: { reserved: true }
  kind: 'linux'
}

resource sqlServer 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: sqlServerName
  location: location
  properties: {
    administratorLogin: sqlAdminLogin
    administratorLoginPassword: sqlAdminPassword
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
  }
}

resource azureServicesFirewall 'Microsoft.Sql/servers/firewallRules@2023-08-01-preview' = {
  parent: sqlServer
  name: 'AllowAzureServices'
  properties: { startIpAddress: '0.0.0.0', endIpAddress: '0.0.0.0' }
}

resource database 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sqlServer
  name: databaseName
  location: location
  sku: { name: 'Basic', tier: 'Basic' }
  properties: { collation: 'SQL_Latin1_General_CP1_CI_AS', maxSizeBytes: 2147483648 }
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: appName
  location: location
  kind: 'app,linux'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: true
      minTlsVersion: '1.2'
      appSettings: [
        { name: 'ASPNETCORE_ENVIRONMENT', value: 'Production' }
        { name: 'Jwt__Key', value: jwtSigningKey }
        { name: 'Jwt__Issuer', value: appName }
        { name: 'Jwt__Audience', value: 'FlowBoard.Client' }
      ]
      connectionStrings: [
        { name: 'FlowBoard', connectionString: 'Server=tcp:${sqlServer.properties.fullyQualifiedDomainName},1433;Initial Catalog=${databaseName};Persist Security Info=False;User ID=${sqlAdminLogin};Password=${sqlAdminPassword};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;', type: 'SQLAzure' }
      ]
    }
  }
  dependsOn: [database, azureServicesFirewall]
}

output apiUrl string = 'https://${app.properties.defaultHostName}'
