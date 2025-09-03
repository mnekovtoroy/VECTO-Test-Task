using VECTO_Test_Task.Image;

namespace VECTO_Test_Task.Plugins
{
    public class ResizePlugin : IPlugin
    {
        public void Apply(IImageData image, Dictionary<string, object>? parameters)
        {
            //resize application
            //dummy logic
            int size = Convert.ToInt32(parameters?["size"]);
            image.Data += $", resized to {size}";
        }
    }
}
