using System.Text.Json;
using VECTO_Test_Task;
using VECTO_Test_Task.Image;
using VECTO_Test_Task.Plugins;

//This would be done during startup to configure what plugins are available
string json = File.ReadAllText("config.json");
var config = JsonSerializer.Deserialize<RootConfig>(json);
if (config == null)
{
    throw new Exception("Failed to load configuration.");
}

var pluginManager = new PluginManager();
pluginManager.LoadPlugins(config.Plugins);

var imageProcessor = new ImageProcessor(pluginManager);

//This would be done during runtime to apply plugin effects to the images
var imageData = new DummyImageData("DummyImage");
Console.WriteLine(imageData.Data); //Output: DummyImage
var operations = new List<PluginCommand>()
{
    new PluginCommand()
    {
        PluginName = "Resize",
        parameters = new Dictionary<string, object>() { { "size", 100 } }
    },
    new PluginCommand()
    {
        PluginName = "Blur",
        parameters = new Dictionary<string, object>() { { "radius", 2 } }
    }
};
imageProcessor.ApplyEffects(imageData, operations);
Console.WriteLine(imageData.Data); //Output: DummyImage, Resized to 100, Blurred with radius 2

