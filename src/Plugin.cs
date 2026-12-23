using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;
using System;

namespace OpenMyPlates
{
    /// <summary>
    /// SPT 5.0 entry point.
    ///
    /// 4.1 derived from BaseUnityPlugin; BepInEx 6 plugins derive from BasePlugin, which is not a
    /// Unity component, so the wiring happens in Load() instead of Awake().
    /// </summary>
    [BepInPlugin(Guid, "OpenMyPlates", PluginInfo.Version)]
    [BepInDependency(SptCoreGuid)]
    public sealed class Plugin : BasePlugin
    {
        public const string Guid = "com.openmyplates";
        private const string SptCoreGuid = "com.sptushonka.core";

        internal static ManualLogSource LogSource;

        /// <summary>
        /// Runtime toggle, editable in-game through the F12 (ConfigurationManager) menu.
        /// Read live, so changes apply immediately without restarting.
        /// </summary>
        internal static ConfigEntry<bool> Enabled;

        public override void Load()
        {
            LogSource = Log;

            Enabled = Config.Bind(
                "General",
                "Enabled",
                true,
                "Enable OpenMyPlates: double-clicking an armored rig opens its Inspect / armor-plate window, and its context menu lists Open first. Toggle this in the F12 menu.");

            DoPatching();

            LogSource.LogInfo($"OpenMyPlates {PluginInfo.Version} loaded (Enabled = {Enabled.Value}).");
        }

        /// <summary>
        /// Each patch is enabled on its own: Enable() throws when the target method is missing, and
        /// one reshaped game method should not take the rest of the mod down with it.
        /// </summary>
        private static void DoPatching()
        {
            TryEnable(new ItemViewOnClickPatch());
            TryEnable(new GridItemViewOnClickPatch());
            TryEnable(new ShowContextMenuPatch());

            ModulePatch.Summarise("OpenMyPlates");
        }

        private static void TryEnable(ModulePatch patch)
        {
            try
            {
                patch.Enable();
            }
            catch (Exception ex)
            {
                LogSource.LogError($"Failed to enable patch {patch.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Armored rig = tactical vest that carries an armor holder (built-in armor or plate slots).
        ///
        /// Walks Components instead of calling GetItemComponent&lt;T&gt;(): the generic instantiation
        /// has to be resolved by the IL2CPP interop layer at runtime, while a plain type check
        /// against the component list cannot fail to bind.
        /// </summary>
        internal static bool IsArmoredRig(Item item)
        {
            if (!(item is Vest))
            {
                return false;
            }

            var components = item.Components;
            if (components == null)
            {
                return false;
            }

            foreach (var component in components)
            {
                if (component is ArmorHolderComponent)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The item UI contexts that belong to the player's own gear.</summary>
        internal static bool IsPlayerInventoryContext(EItemUiContextType contextType)
        {
            return contextType == EItemUiContextType.InventoryScreen
                || contextType == EItemUiContextType.Hideout
                || contextType == EItemUiContextType.ScavengerInventoryScreen;
        }
    }
}
