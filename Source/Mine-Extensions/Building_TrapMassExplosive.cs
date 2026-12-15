// Original implementation based on RimWorld.Building_TrapExplosive.
// Migrated to the RimWorld 1.7 API as part of the GrimWorld continuation.

using RimWorld;
using UnityEngine;
using Verse;

namespace mine_extensions
{
    /// <summary>
    /// An explosive trap that requires a pawn to meet a minimum combined
    /// body, equipment, and inventory mass before it can activate.
    /// </summary>
    public class Building_TrapMassExplosive : Building_Trap
    {
        #region Fields

        /// <summary>
        /// The minimum combined pawn mass required to trigger the trap.
        /// </summary>
        public float reqMass = 300f;

        #endregion

        #region Trap Activation

        /// <inheritdoc />
        protected override void SpringSub(Pawn p)
        {
            GetComp<CompExplosive>().StartWick(p);
        }

        /// <inheritdoc />
        protected override float SpringChance(Pawn p)
        {
            // Preserve the original GrimWorld mass requirement.
            float combinedMass =
                MassUtility.GearAndInventoryMass(p) +
                p.GetStatValue(StatDefOf.Mass);

            if (combinedMass < reqMass)
            {
                return 0f;
            }

            // Pawns explicitly immune to traps cannot activate them.
            if (p.kindDef.immuneToTraps)
            {
                return 0f;
            }

            float springChance = 1f;

            // Preserve the original GrimWorld trap chance behavior
            // while using RimWorld 1.7's animal classification.
            if (KnowsOfTrap(p))
            {
                if (p.IsAnimal)
                {
                    springChance = 0.2f;
                    springChance *=
                        def.building.trapPeacefulWildAnimalsSpringChanceFactor;
                }
                else
                {
                    springChance = 0.25f;
                }
            }

            // Apply the trap-specific and pawn-specific chance modifiers.
            springChance *=
                this.GetStatValue(StatDefOf.TrapSpringChance) *
                p.GetStatValue(StatDefOf.PawnTrapSpringChance);

            return Mathf.Clamp01(springChance);
        }

        #endregion
    }
}