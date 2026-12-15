using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using UnityEngine.EventSystems;

namespace OpenMyPlates
{
    /// <summary>
    /// Vanilla double-click on an armored rig executes the "Open" interaction, which shows the
    /// rig's magazine/storage grids. This patch redirects that double-click to the same window
    /// the right-click "Inspect" entry opens (the item info window with the 3D preview and the
    /// armor plate slots).
    ///
    /// ItemView.OnClick is the shared entry point for item views in the inventory grid and in the
    /// equipment slots (GridItemView/SlotItemView call into it), so one patch covers both places.
    /// </summary>
    [HarmonyPatch(typeof(ItemView), nameof(ItemView.OnClick))]
    internal static class ItemViewOnClickPatch
    {
        // ItemView.ItemUiContext is a protected field, which Harmony can read for us.
        private static readonly AccessTools.FieldRef<ItemView, ItemUiContext> UiContextField =
            AccessTools.FieldRefAccess<ItemView, ItemUiContext>("ItemUiContext");

        private static bool Prefix(ItemView __instance, PointerEventData.InputButton button, bool doubleClick)
        {
            // F12 toggle (ConfigurationManager). Read live so it can be switched at runtime.
            if (!Plugin.Enabled.Value)
            {
                return true;
            }

            // Only left double-clicks on searched items (matches vanilla OnClick behavior).
            if (button != PointerEventData.InputButton.Left || !doubleClick || !__instance.IsSearched)
            {
                return true;
            }

            Item item = __instance.Item;
            if (!Plugin.IsArmoredRig(item))
            {
                return true;
            }

            ItemContext itemContext = __instance.ItemContext;
            if (itemContext == null || itemContext.ViewType == EItemViewType.Empty)
            {
                return true;
            }

            ItemUiContext itemUiContext = UiContextField(__instance);
            if (itemUiContext == null || !Plugin.IsPlayerInventoryContext(itemUiContext.ContextType))
            {
                return true;
            }

            // Same call the right-click "Inspect" interaction ends up using.
            itemUiContext.Inspect(itemContext, null);
            return false;
        }
    }
}
