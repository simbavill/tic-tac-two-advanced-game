using Domain;

namespace DAL;

public interface IConfigRepo
{
    List<string> GetConfigNames(string? userName);
    List<Config> GetConfigs(string? userName);
    Config? GetConfigByName(string configName, string? userName);
    Config? GetConfigById(Guid configId, string? userName);
    Guid SaveConfig(Config config, string? userName);
    Guid UpdateConfig(Config config, string? userName);
    Guid DeleteConfigById(Guid id, string? userName);
    public void CheckAndCreateInitialConfig();
}