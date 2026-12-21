using Ardalis.GuardClauses;
using Azure.Identity;
using Microsoft.Extensions.Configuration;

namespace __SOLUTION__.Integration.Tests;
public static class Configuration
{
    public static IConfiguration InitConfiguration()
    {
        var config = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json")
           .Build();

       
        return config;
    }
    public static IConfiguration InitConfigurationKeyVault()
    {
        var config = InitConfiguration();

        var keyVaultUrl = config.GetSection("keyVaultUrl").Value;
        Guard.Against.NullOrEmpty(keyVaultUrl);

        var keyVaultUri = new Uri(keyVaultUrl);
        var credential = new DefaultAzureCredential();


        var configWithKeyVault = new ConfigurationBuilder()
           .AddJsonFile("appsettings.json")
           .AddAzureKeyVault(keyVaultUri, credential)
           .Build();

        return configWithKeyVault;
    }
}
