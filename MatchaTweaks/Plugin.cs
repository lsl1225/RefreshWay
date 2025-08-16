using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using ECommons;
using ECommons.Automation;
using ECommons.Automation.UIInput;
using FFXIVClientStructs.FFXIV.Component.GUI;
using MatchaTweaks.Windows;
using System;
using static ECommons.GenericHelpers;

namespace MatchaTweaks;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/mtweaks";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("MatchaTweaks");
    private ConfigWindow ConfigWindow { get; init; }
    public IDalamudPluginInterface PluginInterface { get; init; }

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        PluginInterface = pluginInterface;
        Service.Initialize(pluginInterface);
        ECommonsMain.Init(pluginInterface, this, Module.All);

        Configuration = Service.PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

        ConfigWindow = new ConfigWindow(this);

        WindowSystem.AddWindow(ConfigWindow);

        Service.CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "/mtweaks Change settings."
        });

        Service.PluginInterface.UiBuilder.Draw += DrawUI;

        // This adds a button to the plugin installer entry of this plugin which allows
        // to toggle the display status of the configuration ui
        Service.PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUI;

        Service.Framework.Update += RefreshPF;
        Service.Framework.Update += WKSAutoInitiate;
    }

    public void Dispose()
    {
        Service.Framework.Update -= RefreshPF;
        Service.Framework.Update -= WKSAutoInitiate;

        ECommonsMain.Dispose();

        WindowSystem.RemoveAllWindows();

        ConfigWindow.Dispose();

        Service.CommandManager.RemoveHandler(CommandName);
    }

    private void OnCommand(string command, string args) => ToggleConfigUI();

    private void DrawUI() => WindowSystem.Draw();

    public void ToggleConfigUI() => ConfigWindow.Toggle();

    private long pfThrottleTime = Environment.TickCount64;
    private readonly long pfRefreshSeconds = 1;

    private unsafe void RefreshPF(IFramework framework)
    {
        if (!Configuration.IsPressF5RefreshingPF)
            return;
        if (!(Environment.TickCount64 >= pfThrottleTime))
            return;
        if (TryGetAddonByName<AtkUnitBase>("LookingForGroup", out var addon) && addon is not null && addon->IsVisible)
        {
            if (IsKeyPressed(ECommons.Interop.LimitedKeys.F5))
            {
                pfThrottleTime = Environment.TickCount64 + (pfRefreshSeconds * 1000);
                Callback.Fire(addon, true, 17);
            }
        }
    }

    private bool isWksInitiateClicked = false;

    private unsafe void WKSAutoInitiate(IFramework framework)
    {
        if (!Configuration.WksAutoInitiate)
            return;

        if (TryGetAddonByName<AtkUnitBase>("WKSMission", out var addon) && addon is not null && addon->IsVisible)
        {
            if (!isWksInitiateClicked)
            {
                if (TryGetAddonByName<AtkUnitBase>("SelectYesno", out var yesNo) && addon is not null && addon->IsVisible)
                {
                    var text = yesNo->GetTextNodeById(2)->GetText();
                    // FIXME: add multilanguage support
                    if (text.ToString().Contains("Commence selected mission"))
                    {
                        return;
                    }
                }
                isWksInitiateClicked = true;
                framework.RunOnTick(() =>
                {
                    addon->GetComponentButtonById(94)->ClickAddonButton(addon);
                    Service.PluginLog.Debug("WKS Mission Auto Initiated!");
                }, delayTicks: 15);
            }
        }
        else
        {
            if (isWksInitiateClicked)
            {
                isWksInitiateClicked = false;
            }
        }
    }
}
