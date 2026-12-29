using Dalamud.Game.ClientState.Keys;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System;

namespace RefreshWay;

public sealed class Plugin : IDalamudPlugin
{
    private const int RefreshIntervalMs = 1000;
    private readonly IFramework framework;
    private readonly IGameGui gameGui;
    private readonly IKeyState keyState;
    private long nextRefreshTime;

    public Plugin(IFramework framework, IGameGui gameGui, IKeyState keyState)
    {
        this.framework = framework;
        this.gameGui = gameGui;
        this.keyState = keyState;
        framework.Update += RefreshPF;
    }

    public void Dispose()
    {
        framework.Update -= RefreshPF;
    }

    private unsafe void RefreshPF(IFramework framework)
    {
        var now = Environment.TickCount64;
        if (now < nextRefreshTime || !keyState[VirtualKey.F5])
            return;

        var addon = gameGui.GetAddonByName<AddonLookingForGroup>("LookingForGroup");
        if (addon == null || !addon->IsVisible)
            return;

        var button = addon->RefreshResultsButton;
        if (button == null || !button->IsEnabled)
            return;

        nextRefreshTime = now + RefreshIntervalMs;
        // Firing the callback directly skips the button's click sound.
        button->PlaySoundEffect();
        var action = new AtkValue { Type = AtkValueType.Int, Int = 17 };
        addon->FireCallback(1, &action, true);
    }
}
