using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using System;
using System.Numerics;

namespace MatchaTweaks.Windows;

public class ConfigWindow : Window, IDisposable
{
    private Configuration configuration;

    // We give this window a constant ID using ###
    // This allows for labels being dynamic, like "{FPS Counter}fps###XYZ counter window",
    // and the window ID will always be "###XYZ counter window" for ImGui
    public ConfigWindow(Plugin plugin) : base("MatchaTweaks###matchatweaks")
    {
        Flags = ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoScrollbar |
                ImGuiWindowFlags.NoScrollWithMouse;

        Size = new Vector2(262, 90);
        SizeCondition = ImGuiCond.Always;

        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        // Flags must be added or removed before Draw() is being called, or they won't apply
        Flags &= ~ImGuiWindowFlags.NoMove;
    }

    public override void Draw()
    {
        // can't ref a property, so use a local copy
        var IsPressF5RefreshingPF = configuration.IsPressF5RefreshingPF;
        if (ImGui.Checkbox("Press F5 to refresh party finder", ref IsPressF5RefreshingPF))
        {
            configuration.IsPressF5RefreshingPF = IsPressF5RefreshingPF;
            // can save immediately on change, if you don't want to provide a "Save and Close" button
            configuration.Save();
        }
        
        var WksAutoInitiate = configuration.WksAutoInitiate;
        if (ImGui.Checkbox("Auto initiate missions in Sinus Ardorum", ref WksAutoInitiate))
        {
            configuration.WksAutoInitiate = WksAutoInitiate;
            configuration.Save();
        }
    }
}
