using System.Security.Cryptography.X509Certificates;
using Domain;
using FH = Helpers.FileHelper;
using JH = Helpers.JsonHelpers;

namespace DAL;

public class ConfigRepoJson : IConfigRepo
{
    public List<string> GetConfigNames(string? userName)
    {
        CheckAndCreateInitialConfig();

        return Directory
            .GetFiles(FH.PathConfig, "*" + FH.ConfigExtension)
            .Where(fullFileName =>
            {
                var jsonContent = File.ReadAllText(fullFileName);
                var config = System.Text.Json.JsonSerializer.Deserialize<Config>(jsonContent)!; 
                return config.UserName == userName || config.UserName == null; 
            })
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }

    public List<Config> GetConfigs(string? userName)
    {
        CheckAndCreateInitialConfig();

        var configs = new List<Config>();
        
        var configNames = GetConfigNames(userName);

        foreach (var configName in configNames)
        {
            var config = GetConfigByName(configName, userName);
            configs.Add(config!);
        }

        return configs;
    }

    public Config? GetConfigByName(string configName, string? userName)
    {
        CheckAndCreateInitialConfig();
        
        var configJsonStr = File.ReadAllText(FH.PathConfig + configName + FH.ConfigExtension);
        
            
        var config = System.Text.Json.JsonSerializer.Deserialize<Config>(configJsonStr);
        
        if (config?.UserName == userName || config?.UserName == null)
        {
            return config;
        }

        return null;
    }
    
    public Config? GetConfigById(Guid configId, string? userName)
    {
        CheckAndCreateInitialConfig();
        
        var configFiles = Directory.GetFiles(FH.PathConfig, $"*{FH.ConfigExtension}")
            .Where(fullFileName =>
            {
                var jsonContent = File.ReadAllText(fullFileName);
                var config = System.Text.Json.JsonSerializer.Deserialize<Config>(jsonContent)!; 
                return config.UserName == userName || config.UserName == null;  
            });

        foreach (var file in configFiles)
        {
            var configJson = File.ReadAllText(file);
            var config = System.Text.Json.JsonSerializer.Deserialize<Config>(configJson);
 
            if (config != null && config.Id == configId)
            {
                return config;
            }
        }

        return null;
    }
    
    public Guid SaveConfig(Config config, string? userName = null)
    {
        config.Id = Guid.NewGuid();
        config.UserName = userName;
        
        var configJsonStr = System.Text.Json.JsonSerializer.Serialize(config);
        File.WriteAllText(FH.PathConfig + config.ConfigName + FH.ConfigExtension, configJsonStr);
        
        return config.Id;
    }

    public Guid UpdateConfig(Config config, string? userName)
    { ;
        config.UserName = userName;
        
        var configJsonStr = System.Text.Json.JsonSerializer.Serialize(config);
        File.WriteAllText(FH.PathConfig + config.ConfigName + FH.ConfigExtension, configJsonStr);
        
        return config.Id;
    }

    public Guid DeleteConfigById(Guid id, string? userName)
    {
        var config = GetConfigById(id, userName)!;
        var fileName = FH.PathConfig + config.ConfigName + FH.ConfigExtension;

        File.Delete(fileName);

        return config.Id;
    }

    public void DeleteConfigByName(string? configName)
    {
        File.Delete(FH.PathConfig + configName + FH.ConfigExtension);
    }

    public void CheckAndCreateInitialConfig()
    {
        if (!Directory.Exists(FH.PathConfig))
        {
            Directory.CreateDirectory(FH.PathConfig);
        }

        var data = Directory.GetFiles(FH.PathConfig, "*" + FH.ConfigExtension).ToList();
        if (data.Count == 0)
        {
            var configRepo = new ConfigRepo();
            var configNames = configRepo.GetConfigurationNames();
            
            foreach (var config in configNames
                         .Select(configName => configRepo.GetConfigurationByName(configName)))
            {
                SaveConfig(config);
            }
        }
    }
}