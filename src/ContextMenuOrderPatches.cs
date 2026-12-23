using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;
using UnityEngine;

namespace OpenMyPlates
{
    /// <summary>
    /// The menu lists its buttons in the order of ContextInteractions&lt;EItemInfoButton&gt;.
    /// AllInteractions, which is a static list of every EItemInfoButton in enum order: Inspect is
    /// value 0 and Open is value 15.
    ///
    /// 4.1 reordered that list in a postfix on the getter. In 5.0 the getter is a one-line field
    /// read whose native body is shared with unrelated getters (BSG.GameSettings get_Value,
    /// IOneItemOperation get_From1, ...), so a detour there would fire for those too. The list
    /// itself is a plain static field instead: it is swapped for an Open-first copy for the
    /// duration of the menu build and swapped back afterwards, which leaves every other menu in
    /// the game untouched and needs no patch on shared code at all.
    /// </summary>
    internal static class ContextMenuOrder
    {
        private static Il2CppSystem.Collections.Generic.IEnumerable<EItemInfoButton> _originalInteractions;

        /// <summary>
        /// Points the shared interaction list at an Open-first copy. Does nothing when Open is
        /// already first (or absent), and on any failure the list simply stays as it was.
        /// </summary>
        internal static void Apply()
        {
            try
            {
                var current = ContextInteractions<EItemInfoButton>._allInteractions;
                if (current == null)
                {
                    return;
                }

                var ordered = Il2CppConversions.ToManagedList(current);
                int index = ordered.IndexOf(EItemInfoButton.Open);
                if (index <= 0)
                {
                    return;
                }

                ordered.RemoveAt(index);
                ordered.Insert(0, EItemInfoButton.Open);

                _originalInteractions = current;
                ContextInteractions<EItemInfoButton>._allInteractions = Il2CppConversions.ToIl2CppList(ordered);
            }
            catch (Exception ex)
            {
                _originalInteractions = null;
                Plugin.LogSource.LogWarning($"OpenMyPlates: could not put Open first in the context menu: {ex}");
            }
        }

        /// <summary>Puts the original interaction list back. Safe to call when nothing was swapped.</summary>
        internal static void Restore()
        {
            if (_originalInteractions == null)
            {
                return;
            }

            try
            {
                ContextInteractions<EItemInfoButton>._allInteractions = _originalInteractions;
            }
            catch (Exception ex)
            {
                Plugin.LogSource.LogWarning($"OpenMyPlates: could not restore the context menu order: {ex}");
            }
            finally
            {
                _originalInteractions = null;
            }
        }
    }

    /// <summary>
    /// Sets up (and tears down) the Open-first menu around ItemUiContext.ShowContextMenu, which
    /// builds the right-click menu synchronously.
    /// </summary>
    internal sealed class ShowContextMenuPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // 5.0 added the click position to the signature.
            return AccessTools.Method(
                typeof(ItemUiContext),
                nameof(ItemUiContext.ShowContextMenu),
                new[] { typeof(ItemContext), typeof(Vector2) });
        }

        [PatchPrefix]
        public static void Prefix(ItemUiContext __instance, ItemContext itemContext)
        {
            bool moveOpenToTop = Plugin.Enabled.Value
                && __instance != null
                && itemContext != null
                && itemContext.ViewType != EItemViewType.Empty
                && Plugin.IsArmoredRig(itemContext.Item)
                && Plugin.IsPlayerInventoryContext(__instance.ContextType);

            if (moveOpenToTop)
            {
                ContextMenuOrder.Apply();
            }
        }

        [PatchPostfix]
        public static void Postfix()
        {
            ContextMenuOrder.Restore();
        }
    }
}
