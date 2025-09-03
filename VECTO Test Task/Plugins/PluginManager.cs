using VECTO_Test_Task.Plugins.Configs;

namespace VECTO_Test_Task.Plugins
{
    public class PluginManager
    {
        private Dictionary<string, IPlugin> _plugins = new Dictionary<string, IPlugin>();

        public void LoadPlugins(List<PluginConfig> pluginConfigs)
        {
            foreach (var cfg in pluginConfigs)
            {
                Type? type = Type.GetType(cfg.Class);
                if (type == null)
                {
                    Console.WriteLine($"[ERROR] Cannot find class {cfg.Class}");
                    continue;
                }

                var plugin = (IPlugin?)Activator.CreateInstance(type);
                if(plugin != null)
                {
                    _plugins[cfg.Name] = plugin;
                }
            }
        }

        public IPlugin? GetPlugin(string name)
        {
            return _plugins.ContainsKey(name) ? _plugins[name] : null;
        }
    }
}
