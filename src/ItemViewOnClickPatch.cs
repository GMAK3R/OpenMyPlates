using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine.EventSystems;

namespace OpenMyPlates
{
    /// <summary>
    /// Vanilla double-click on an armored rig executes the "Open" interaction, which shows the
    /// rig's magazine/storage grids. This redirects that double-click to the same window the
    /// right-click "Inspect" entry opens (the item info window with the 3D preview and the armor
    /// plate slots).
    ///
    /// ItemView.OnClick stays the shared entry point for item views, but 5.0 added an override on
    /// GridItemView (which SlotItemView inherits), so both implementations are patched - one for
    /// plain ItemViews, one for everything in a grid or an equipment slot.
    /// </summary>
    internal static class ArmoredRigDoubleClick
    {
        /// <summary>
        /// Opens the inspect window when the click is a left double-click on a searched armored rig
        /// in one of the player's own inventories. Returns true when the vanilla click must be
        /// skipped because the mod took over.
        /// </summary>
        internal static bool TryOpenInspect(ItemView itemView, PointerEventData.InputButton button, bool doubleClick)
        {
            // F12 toggle (ConfigurationManager). Read live so it can be switched at runtime.
            if (!Plugin.Enabled.Value)
            {
                return false;
            }

            // Only left double-clicks on searched items (matches vanilla OnClick behavior).
            if (button != PointerEventData.InputButton.Left || !doubleClick || itemView == null || !itemView.IsSearched)
            {
                return false;
            }

            Item item = itemView.Item;
            if (!Plugin.IsArmoredRig(item))
            {
                return false;
            }

            ItemContext itemContext = itemView.ItemContext;
            if (itemContext == null || itemContext.ViewType == EItemViewType.Empty)
            {
                return false;
            }

            // 4.1 had this as a protected field; 5.0 exposes it as a property.
            var itemUiContext = itemView.ItemUiContext;
            if (itemUiContext == null || !Plugin.IsPlayerInventoryContext(itemUiContext.ContextType))
            {
                return false;
            }

            try
            {
                // Same call the right-click "Inspect" interaction ends up using.
                itemUiContext.Inspect(itemContext, null);
            }
            catch (Exception ex)
            {
                // Never swallow the click: let vanilla open the rig instead of doing nothing.
                Plugin.LogSource.LogWarning($"OpenMyPlates: could not open the inspect window, falling back to vanilla: {ex}");
                return false;
            }

            return true;
        }
    }

    internal sealed class ItemViewOnClickPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnClick));
        }

        [PatchPrefix]
        public static bool Prefix(ItemView __instance, PointerEventData.InputButton button, bool doubleClick)
        {
            return !ArmoredRigDoubleClick.TryOpenInspect(__instance, button, doubleClick);
        }
    }

    internal sealed class GridItemViewOnClickPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.OnClick));
        }

        [PatchPrefix]
        public static bool Prefix(GridItemView __instance, PointerEventData.InputButton button, bool doubleClick)
        {
            return !ArmoredRigDoubleClick.TryOpenInspect(__instance, button, doubleClick);
        }
    }
}
