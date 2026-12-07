using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace OpenMyPlates
{
    [BepInPlugin(Guid, "OpenMyPlates", "1.2.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.openmyplates";

        internal static ManualLogSource Log;

        /// <summary>
        /// Runtime toggle, editable in-game through the F12 (ConfigurationManager) menu.
        /// Read on every click, so changes apply immediately without restarting.
        /// </summary>
        internal static ConfigEntry<bool> Enabled;

        private void Awake()
        {
            Log = Logger;

            Enabled = Config.Bind(
                "General",
                "Enabled",
                true,
                "Enable OpenMyPlates: double-clicking an armored rig opens its Inspect / armor-plate window instead of its storage. Toggle this in the F12 menu.");

            new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);

            Log.LogInfo($"OpenMyPlates loaded (Enabled = {Enabled.Value}).");
        }
    }
}
