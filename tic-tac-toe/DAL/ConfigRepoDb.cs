using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class ConfigRepoDb : IConfigRepo
{
    private readonly AppDbContext _ctx;

    public ConfigRepoDb(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public List<string> GetConfigNames(string? userName)
    {
        CheckAndCreateInitialConfig();
        
        return _ctx.Configs
            .Where(c => c.UserName == userName || c.UserName == null)
            .OrderBy(c => c.ModifiedAt)
            .Select(c => c.ConfigName)
            .ToList();
    }

    public List<Config> GetConfigs(string userName)
    {
        return _ctx.Configs
            .Where(c => c.UserName == userName || c.UserName == null)
            .ToList();
    }

    public Config GetConfigByName(string configName, string userName)
    {
        var config = _ctx.Configs
            .Where(c => c.UserName == userName || c.UserName == null)
            .First(c => c.ConfigName == configName);
        
        return config;
    }
    
    public Config GetConfigById(Guid configId, string userName)
    {
        var config = _ctx.Configs
            .Where(c => c.UserName == userName || c.UserName == null)
            .First(c => c.Id == configId);
        
        return config;
    }

    public Guid SaveConfig(Config config, string? userName = null)
    {
        config.ModifiedAt = DateTime.Now;
        config.UserName = userName;
        
        _ctx.Configs.Add(config);
        _ctx.SaveChanges();
        
        return config.Id;
    }

    public Guid UpdateConfig(Config config, string? userName)
    {
        config.ModifiedAt = DateTime.Now;
        config.UserName = userName;
        
        _ctx.Configs.Update(config);
        _ctx.SaveChanges();
        
        return config.Id;
    }


    public Guid DeleteConfigById(Guid id,  string? userName)
    {
        var config = _ctx.Configs
            .Where(c => c.UserName == userName || c.UserName == null)
            .First(c => c.Id == id);

        _ctx.Configs.Remove(config);
        _ctx.SaveChanges();

        return config.Id;
    }

    public void CheckAndCreateInitialConfig()
    {
        if (!_ctx.Configs.Any())
        {
            var configRepo = new ConfigRepo();
            var configNames = configRepo.GetConfigurationNames();
            
            foreach (var config in configNames.
                         Select(configName => configRepo.GetConfigurationByName(configName)))
            {
                
                SaveConfig(config);
            }
        }
    }
    
}