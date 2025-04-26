using Dalamud.Configuration;
using Dalamud.Plugin;
using System;

namespace MatchaTweaks;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public bool IsPressF5RefreshingPF { get; set; } = true;
    public bool WksAutoInitiate { get; set; } = false;

    // the below exist just to make saving less cumbersome
    public void Save()
    {
        Service.PluginInterface.SavePluginConfig(this);
    }
}
