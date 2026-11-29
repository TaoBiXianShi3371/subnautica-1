using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace ECCLibrary
{
    /// <summary>
    /// Main and only config file for ECCLibrary.
    /// </summary>
    [Menu("ECCLibrary")]
    public class ECCConfig : ConfigFile
    {
        /// <summary>
        /// Registers the four example creatures that ship with the library and loads the
        /// example asset bundle. Off by default: the examples exist for mod developers,
        /// not for players, and loading them costs start-up time and a PDA entry.
        /// </summary>
        [Toggle("Load example content", Tooltip = "If checked, the example creatures (Example Creature, Cloned Creature, Leviathan, Shark) are registered and the example asset bundle is loaded. Unchecked = faster start-up and no example entries in the PDA. Restart required.")]
        public bool LoadExampleContent;

        /// <summary>
        /// Toggle for the example shark spawn location. Only has an effect when example content is loaded.
        /// </summary>
        [Toggle("Example shark can spawn", Tooltip = "If checked, the shark creature from the ECC Library example mod will spawn. Restart required.")]
        public bool EnableExampleShark;
    }
}
