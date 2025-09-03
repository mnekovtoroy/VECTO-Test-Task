using VECTO_Test_Task.Image;

namespace VECTO_Test_Task.Plugins
{
    public class BlurPlugin : IPlugin
    {
        public void Apply(IImageData image, Dictionary<string, object>? parameters)
        {
            //dummy logic
            int r = Convert.ToInt32(parameters?["radius"]);
            image.Data += $", blurred with radius of {r}";
        }
    }
}
