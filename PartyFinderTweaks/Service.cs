using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace PartyFinderTweaks
{
    public class Service
    {
        public static void Initialize(IDalamudPluginInterface pluginInterface) => pluginInterface.Create<Service>();

        [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
        [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
        [PluginService] internal static IFramework Framework { get; private set; } = null!;
    }
}
