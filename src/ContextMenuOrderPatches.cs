using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;

namespace OpenMyPlates
{
    /// <summary>
    /// While the right-click menu is being built for an armored rig, this flag tells the
    /// interaction-order patch below to list "Open" first.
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
    /// Reorders the interaction enumeration only while an armored rig's context menu is being
    /// built, so InteractionButtonsContainer creates the Open button first (above Inspect).
    ///
    /// Reordering at creation time is important: moving an existing button with
    /// SetAsFirstSibling puts it before the menu background child, which makes it appear dark
    /// and blocks clicks. Creating it in order keeps the normal button state and layering.
    /// </summary>
    [HarmonyPatch(typeof(BaseItemContextInteractions), nameof(BaseItemContextInteractions.AllInteractions), MethodType.Getter)]
    internal static class AllInteractionsOrderPatch
    {
        private static IEnumerable<EItemInfoButton> Postfix(IEnumerable<EItemInfoButton> __result)
        {
            if (!ContextMenuOrderPatch.MoveOpenToTop || __result == null)
            {
                return __result;
            }

            List<EItemInfoButton> interactions = __result.ToList();
            int openIndex = interactions.IndexOf(EItemInfoButton.Open);
            if (openIndex <= 0)
            {
                return interactions;
            }

            var reordered = new List<EItemInfoButton>(interactions.Count);
            reordered.Add(EItemInfoButton.Open);
            for (int i = 0; i < interactions.Count; i++)
            {
                if (i != openIndex)
                {
                    reordered.Add(interactions[i]);
                }
            }

            return reordered;
        }
    }
}
