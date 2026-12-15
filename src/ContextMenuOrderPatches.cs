using System;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using UnityEngine;

namespace OpenMyPlates
{
    /// <summary>
    /// While the right-click menu is being built for an armored rig, this flag tells the button
    /// creation patch below to move the "Open" entry to the top (above "Inspect").
    /// It is set and cleared synchronously around ItemUiContext.ShowContextMenu, so it can never
    /// leak into other menus or other items.
    /// </summary>
    [HarmonyPatch(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu))]
    internal static class ContextMenuOrderPatch
    {
        internal static bool MoveOpenToTop;

        private static void Prefix(ItemUiContext __instance, ItemContext itemContext)
        {
            MoveOpenToTop = Plugin.Enabled.Value
                && __instance != null
                && itemContext != null
                && itemContext.ViewType != EItemViewType.Empty
                && Plugin.IsArmoredRig(itemContext.Item)
                && Plugin.IsPlayerInventoryContext(__instance.ContextType);
        }

        private static void Postfix()
        {
            MoveOpenToTop = false;
        }
    }

    /// <summary>
    /// InteractionButtonsContainer.CreateContextButton(string, ...) is the non-generic overload
    /// every context-menu button goes through; the key argument is the EItemInfoButton name.
    /// </summary>
    [HarmonyPatch(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateContextButton),
        new[]
        {
            typeof(string), typeof(string), typeof(SimpleContextMenuButton), typeof(RectTransform),
            typeof(Sprite), typeof(Action), typeof(Action), typeof(bool), typeof(bool)
        })]
    internal static class ContextMenuOpenButtonPatch
    {
        private static void Postfix(string key, SimpleContextMenuButton __result)
        {
            if (!ContextMenuOrderPatch.MoveOpenToTop || __result == null)
            {
                return;
            }

            if (key == nameof(EItemInfoButton.Open))
            {
                __result.transform.SetAsFirstSibling();
            }
        }
    }
}
