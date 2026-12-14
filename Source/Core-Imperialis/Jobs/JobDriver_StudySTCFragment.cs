using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace Core_Imp
{
    /// <summary>
    /// Performs STC fragment research at an operational Cogitator.
    /// </summary>
    internal class JobDriver_StudySTCFragment : JobDriver
    {
        #region Constants

        /// <summary>
        /// The original default duration of the study toil.
        /// </summary>
        private const int JobEndInterval = 4000;

        /// <summary>
        /// Intellectual skill experience awarded per research tick.
        /// </summary>
        private const float ExperiencePerTick = 0.1f;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Cogitator assigned to the current research job.
        /// </summary>
        private Building_Cogitator Cogitator =>
            TargetThingA as Building_Cogitator;

        #endregion

        #region Reservations

        /// <inheritdoc />
        public override bool TryMakePreToilReservations(
            bool errorOnFailed)
        {
            Building_Cogitator cogitator = Cogitator;

            if (cogitator == null ||
                !cogitator.CanBeWorkedOnNow.Accepted)
            {
                return false;
            }

            if (!pawn.Reserve(
                    cogitator,
                    job,
                    1,
                    -1,
                    null,
                    errorOnFailed))
            {
                return false;
            }

            return pawn.ReserveSittableOrSpot(
                cogitator.InteractionCell,
                job,
                errorOnFailed);
        }

        #endregion

        #region Research Toils

        /// <inheritdoc />
        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);

            this.FailOn(() =>
                Cogitator == null ||
                !Cogitator.CanBeWorkedOnNow.Accepted);

            yield return Toils_Goto.GotoThing(
                TargetIndex.A,
                PathEndMode.InteractionCell);

            Toil studyToil = ToilMaker.MakeToil(
                "StudySTCFragments");

            studyToil.tickAction = PerformStudyTick;

            studyToil.FailOnCannotTouch(
                TargetIndex.A,
                PathEndMode.InteractionCell);

            studyToil.WithProgressBar(
                TargetIndex.A,
                () => Cogitator?.ProgressPercent ?? 0f,
                interpolateBetweenActorAndTarget: false,
                0f);

            studyToil.defaultCompleteMode = ToilCompleteMode.Never;
            studyToil.defaultDuration = JobEndInterval;
            studyToil.activeSkill = () => SkillDefOf.Intellectual;

            yield return studyToil;
        }

        /// <summary>
        /// Performs one tick of research work and completes the
        /// study when all requirements have been satisfied.
        /// </summary>
        private void PerformStudyTick()
        {
            Building_Cogitator cogitator = Cogitator;

            if (cogitator == null ||
                !cogitator.CanBeWorkedOnNow.Accepted)
            {
                pawn.jobs.EndCurrentJob(
                    JobCondition.Incompletable);

                return;
            }

            float workAmount =
                pawn.GetStatValue(StatDefOf.ResearchSpeed) *
                cogitator.GetStatValue(
                    StatDefOf.ResearchSpeedFactor);

            cogitator.DoWork(workAmount);

            pawn.skills?.Learn(
                SkillDefOf.Intellectual,
                ExperiencePerTick);

            // The RimWorld 1.7 API requires an explicit tick delta.
            pawn.GainComfortFromCellIfPossible(
                1,
                chairsOnly: true);

            if (cogitator.ProgressPercent >= 1f)
            {
                cogitator.Finish(pawn);

                // Only report success if the study actually ended.
                pawn.jobs.EndCurrentJob(
                    cogitator.Working
                        ? JobCondition.Incompletable
                        : JobCondition.Succeeded);
            }
        }

        #endregion
    }
}