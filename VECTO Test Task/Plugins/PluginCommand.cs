using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VECTO_Test_Task.Plugins
{
    public class PluginCommand
    {
        public required string PluginName { get; set; }

        public Dictionary<string, object>? parameters { get; set; }
    }
}
