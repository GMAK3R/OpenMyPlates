using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;

namespace OpenMyPlates
{
    [BepInPlugin(Guid, "OpenMyPlates", "1.3.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.openmyplates";

        internal static ManualLogSource Log;

        /// <summary>
        /// Runtime toggle, editable in-game through the F12 (ConfigurationManager) menu.
        /// Read live, so changes apply immediately without restarting.
        /// </summary>
        internal static ConfigEntry<bool> Enabled;

        private void Awake()
        {
            Log = Logger;

            Enabled = Config.Bind(
                "General",
                "Enabled",
                true,
                "Enable OpenMyPlates: double-clicking an armored rig opens its Inspect / armor-plate window, and its context menu lists Open first. Toggle this in the F12 menu.");

            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);

            Log.LogInfo($"OpenMyPlates loaded (Enabled = {Enabled.Value}).");
        }

        /// <summary>Armored rig = tactical vest that has an armor holder (built-in armor or plate slots).</summary>
        internal static bool IsArmoredRig(Item item)
        {
            return item is Vest && item.GetItemComponent<ArmorHolderComponent>() != null;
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
