using Dalamud.Game.Addon.Events;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Game.ClientState.Keys;
using Dalamud.IoC;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System;

namespace PartyFinderTweaks.Utils
{
    public class Hooks
    {
        [PluginService] internal static IAddonEventManager EventManager { get; private set; } = null!;

        private Plugin plugin;

        private bool HotkeyIsHeld => (Service.KeyState[VirtualKey.SHIFT] || !Config.Shift) && (Service.KeyState[VirtualKey.CONTROL] || !Config.Ctrl) && (Service.KeyState[VirtualKey.MENU] || !Config.Alt) && (Config.Ctrl || Config.Shift || Config.Alt);

        public Hooks(Plugin plugin)
        {
            this.plugin = plugin;
        }

        public void OnPostSetup(AddonEvent type, AddonArgs args)
        {
            unsafe
            {
                var addon = (AtkUnitBase*)args.Addon;

                var targetNode = addon->GetNodeById(22);

                targetNode->NodeFlags |= NodeFlags.EmitsEvents | NodeFlags.RespondToMouse | NodeFlags.HasCollision;

                EventManager.AddEvent((nint)addon, (nint)targetNode, AddonEventType.MouseOver, TooltipHandler);
                EventManager.AddEvent((nint)addon, (nint)targetNode, AddonEventType.MouseOut, TooltipHandler);
            }
        }

        private void TooltipHandler(AddonEventType type, IntPtr addon, IntPtr node)
        {
            unsafe
            {
                var addonId = ((AtkUnitBase*)addon)->ID;

                switch (type)
                {
                    case AddonEventType.MouseOver:
                        AtkStage.GetSingleton()->TooltipManager.ShowTooltip(addonId, (AtkResNode*)node, "This is a tooltip.");
                        break;

                    case AddonEventType.MouseOut:
                        AtkStage.GetSingleton()->TooltipManager.HideTooltip(addonId);
                        break;
                }
            }
        }

    }
}
