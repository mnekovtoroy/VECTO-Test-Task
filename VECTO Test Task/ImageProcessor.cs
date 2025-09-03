using VECTO_Test_Task.Image;
using VECTO_Test_Task.Plugins;

namespace VECTO_Test_Task
{
    public class ImageProcessor
    {
        private PluginManager _pluginManager;

        public ImageProcessor(PluginManager pluginMagager)
        {
            _pluginManager = pluginMagager;
        }

        public void ApplyEffects(IImageData imageData, IEnumerable<PluginCommand> pluginConfigs)
        {
            foreach (var pluginConfig in pluginConfigs)
            {
                IPlugin? plugin = _pluginManager.GetPlugin(pluginConfig.PluginName);
                if (plugin != null)
                {
                    plugin.Apply(imageData, pluginConfig.parameters);
                }
                else
                {
                    throw new Exception($"Plugin {pluginConfig.PluginName} not found.");
                }
            }
        }
    }
}
