using VECTO_Test_Task.Image;

namespace VECTO_Test_Task.Plugins
{
    public interface IPlugin
    {
        void Apply(IImageData image, Dictionary<string, object>? parameters);
    }
}
