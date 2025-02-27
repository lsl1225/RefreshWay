using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using ECommons;
using ECommons.Automation;
using FFXIVClientStructs.FFXIV.Component.GUI;
using PartyFinderTweaks.Windows;
using System;
using static ECommons.GenericHelpers;

namespace PartyFinderTweaks;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/pftweaks";

    public Configuration Configuration { get; init; }

    public readonly WindowSystem WindowSystem = new("PartyFinderTweaks");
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
            HelpMessage = "/pftweaks Change settings."
        });

        Service.PluginInterface.UiBuilder.Draw += DrawUI;

        // This adds a button to the plugin installer entry of this plugin which allows
        // to toggle the display status of the configuration ui
        Service.PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUI;

        Service.Framework.Update += RefreshPF;
    }

    public void Dispose()
    {
        Service.Framework.Update -= RefreshPF;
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
            var refreshBtn = addon->UldManager.SearchNodeById(47)->GetAsAtkComponentButton();

            if (IsKeyPressed(ECommons.Interop.LimitedKeys.F5))
            {
                pfThrottleTime = Environment.TickCount64 + (pfRefreshSeconds * 1000);
                Callback.Fire(addon, true, 17);
            }
        }
    }
}
