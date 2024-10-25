using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace PartyFinderTweaks
{
    public class Service
    {
        [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
        [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
        [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
        [PluginService] internal static IAddonLifecycle AddonLifeCycle { get; private set; } = null!;
        [PluginService] internal static IAddonEventManager EventManager { get; private set; } = null!;
        [PluginService] internal static IKeyState KeyState { get; private set; } = null!;

    }
}
