using RimWorld;
using Verse;

namespace Core_Imp
{
    /// <summary>
    /// Provides strongly typed references to Core Imperialis
    /// definitions used by its gameplay systems.
    /// </summary>
    [DefOf]
    public static class CoreImperialisDefOf
    {
        #region Job Definitions

        /// <summary>
        /// The job used to study STC fragments at a Cogitator.
        /// </summary>
        public static JobDef GW_StudySTCFragment;

        #endregion

        #region Thing Definitions

        /// <summary>
        /// The Imperial Cogitator research building.
        /// </summary>
        public static ThingDef GW_Cogitator;

        #endregion

        #region Initialization

        /// <summary>
        /// Ensures the RimWorld definition references are initialized.
        /// </summary>
        static CoreImperialisDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(
                typeof(CoreImperialisDefOf));
        }

        #endregion
    }
}