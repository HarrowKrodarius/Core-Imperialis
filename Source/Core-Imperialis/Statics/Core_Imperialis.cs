using HarmonyLib;
using Verse;

namespace Core_Imp
{
    /// <summary>
    /// Initializes the Core Imperialis module and registers
    /// its assembly-specific Harmony patches.
    /// </summary>
    public class Core_Imperialis : Mod
    {
        #region Constants

        /// <summary>
        /// The unique Harmony identifier used by Core Imperialis.
        /// </summary>
        private const string ModName = "Core_Imperialis.Mod";

        #endregion

        #region Initialization

        /// <summary>
        /// Initializes the Core Imperialis module.
        /// </summary>
        /// <param name="content">
        /// The content pack associated with Core Imperialis.
        /// </param>
        public Core_Imperialis(ModContentPack content) : base(content)
        {
            // Explicitly identify the assembly to avoid Harmony's
            // obsolete automatic assembly detection mechanism.
            new Harmony(ModName).PatchAll(typeof(Core_Imperialis).Assembly);
        }

        #endregion
    }
}