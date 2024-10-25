using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using PartyFinderTweaks.Utils;
using PartyFinderTweaks.Windows;
using System.IO;

namespace PartyFinderTweaks;

public sealed class Plugin : IDalamudPlugin
{
    internal Hooks Hooks;

    private const string CommandName = "/pftweaks";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("PartyFinderTweaks");
    private ConfigWindow ConfigWindow { get; init; }

    public Plugin()
    {
        Configuration = Service.PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        // you might normally want to embed resources and load them from the manifest stream
        var goatImagePath = Path.Combine(Service.PluginInterface.AssemblyLocation.Directory?.FullName!, "goat.png");

        ConfigWindow = new ConfigWindow(this);

        Hooks = new Hooks(this);

        WindowSystem.AddWindow(ConfigWindow);

        Service.CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "A useful message to display in /xlhelp"
        });

        Service.PluginInterface.UiBuilder.Draw += DrawUI;

        // This adds a button to the plugin installer entry of this plugin which allows
        // to toggle the display status of the configuration ui
        Service.PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUI;

        EnablePartyFinderWatcher();
    }

    public void Dispose()
    {
        WindowSystem.RemoveAllWindows();

        ConfigWindow.Dispose();

        Service.CommandManager.RemoveHandler(CommandName);

        DisablePartyFinderWatcher();
    }

    private void OnCommand(string command, string args) => ToggleConfigUI();

    private void DrawUI() => WindowSystem.Draw();

    public void ToggleConfigUI() => ConfigWindow.Toggle();

    public void EnablePartyFinderWatcher() => Service.AddonLifeCycle.RegisterListener(AddonEvent.PostDraw, "PvpReward", Hooks.OnPostSetup);
    public void DisablePartyFinderWatcher() => Service.AddonLifeCycle.UnregisterListener(AddonEvent.PostDraw, "PvpReward", Hooks.OnPostSetup);

}
