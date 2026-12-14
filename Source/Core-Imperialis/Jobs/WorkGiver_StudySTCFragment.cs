using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace Core_Imp
{
    /// <summary>
    /// Assigns jobs for delivering STC fragments to a Cogitator
    /// and performing the associated research study.
    /// </summary>
    public class WorkGiver_StudySTCFragment : WorkGiver_Scanner
    {
        #region Properties

        /// <inheritdoc />
        public override ThingRequest PotentialWorkThingRequest =>
            ThingRequest.ForDef(CoreImperialisDefOf.GW_Cogitator);

        #endregion

        #region Job Eligibility

        /// <summary>
        /// Determines whether a Cogitator is eligible to receive work.
        /// </summary>
        /// <param name="pawn">The pawn requesting work.</param>
        /// <param name="cogitator">The target Cogitator.</param>
        /// <param name="forced">Whether the job is player-forced.</param>
        /// <returns>Whether work may be assigned.</returns>
        private bool CanUseCogitator(
            Pawn pawn,
            Building_Cogitator cogitator,
            bool forced)
        {
            if (cogitator == null ||
                !cogitator.Spawned ||
                !cogitator.Working ||
                cogitator.StudyAlreadyCompleted ||
                cogitator.IsForbidden(pawn))
            {
                return false;
            }

            if (!pawn.CanReserve(
                    cogitator,
                    1,
                    -1,
                    null,
                    forced))
            {
                return false;
            }

            return pawn.CanReach(
                cogitator,
                PathEndMode.InteractionCell,
                Danger.Some);
        }

        /// <inheritdoc />
        public override bool HasJobOnThing(
            Pawn pawn,
            Thing t,
            bool forced = false)
        {
            if (t is not Building_Cogitator cogitator ||
                !CanUseCogitator(pawn, cogitator, forced))
            {
                return false;
            }

            // Deliver any currently available required fragments.
            if (cogitator.NeedsItems)
            {
                foreach (var requirement in
                         cogitator.StudyRequirementsNotMet())
                {
                    if (FindFragment(
                            pawn,
                            requirement.StudyObject) != null)
                    {
                        return true;
                    }
                }

                JobFailReason.Is(
                    "GW_STCFragmentsRequired".Translate());

                return false;
            }

            // Research itself requires an operational Cogitator.
            if (!cogitator.CanBeWorkedOnNow.Accepted)
            {
                return false;
            }

            return pawn.CanReserveSittableOrSpot(
                cogitator.InteractionCell,
                forced);
        }

        #endregion

        #region Job Assignment

        /// <inheritdoc />
        public override Job JobOnThing(
            Pawn pawn,
            Thing t,
            bool forced = false)
        {
            if (t is not Building_Cogitator cogitator ||
                !CanUseCogitator(pawn, cogitator, forced))
            {
                return null;
            }

            if (cogitator.NeedsItems)
            {
                foreach (var requirement in
                         cogitator.StudyRequirementsNotMet())
                {
                    Thing fragment = FindFragment(
                        pawn,
                        requirement.StudyObject);

                    if (fragment == null)
                    {
                        continue;
                    }

                    Job haulJob = JobMaker.MakeJob(
                        JobDefOf.HaulToContainer,
                        fragment,
                        cogitator);

                    haulJob.count = Mathf.Min(
                        requirement.NumberRequired,
                        fragment.stackCount);

                    return haulJob;
                }

                // Do not start research if ingredients are missing
                // and no valid hauling job could be created.
                return null;
            }

            if (!cogitator.CanBeWorkedOnNow.Accepted ||
                !pawn.CanReserveSittableOrSpot(
                    cogitator.InteractionCell,
                    forced))
            {
                return null;
            }

            return JobMaker.MakeJob(
                CoreImperialisDefOf.GW_StudySTCFragment,
                cogitator,
                1200,
                checkOverrideOnExpiry: true);
        }

        #endregion

        #region Ingredient Search

        /// <summary>
        /// Finds the closest reachable and reservable study object.
        /// </summary>
        /// <param name="pawn">
        /// The pawn that will deliver the item.
        /// </param>
        /// <param name="defToFind">
        /// The required study object definition.
        /// </param>
        /// <returns>
        /// An available item stack, or null if none can be found.
        /// </returns>
        private Thing FindFragment(
            Pawn pawn,
            ThingDef defToFind)
        {
            if (defToFind == null)
            {
                return null;
            }

            return GenClosest.ClosestThingReachable(
                pawn.Position,
                pawn.Map,
                ThingRequest.ForDef(defToFind),
                PathEndMode.ClosestTouch,
                TraverseParms.For(pawn),
                9999f,
                thing =>
                    !thing.IsForbidden(pawn) &&
                    pawn.CanReserve(thing));
        }

        #endregion
    }
}