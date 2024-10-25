using Dalamud.Game.Addon.Events;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Game.ClientState.Keys;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System;

namespace PartyFinderTweaks.Utils
{
    public class Hooks
    {

        private Plugin plugin;

        private bool HotkeyF5IsHeld => Service.KeyState[VirtualKey.F5];
        private bool HotkeyCtrlIsHeld => Service.KeyState[VirtualKey.CONTROL];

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

                Service.EventManager.AddEvent((nint)addon, (nint)targetNode, AddonEventType.MouseOver, TooltipHandler);
                Service.EventManager.AddEvent((nint)addon, (nint)targetNode, AddonEventType.MouseOut, TooltipHandler);
            }
        }

        private void TooltipHandler(AddonEventType type, IntPtr addon, IntPtr node)
        {
            unsafe
            {
                
            }
        }

    }
}
