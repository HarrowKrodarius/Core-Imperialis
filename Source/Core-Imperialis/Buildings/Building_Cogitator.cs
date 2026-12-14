using Core_Imp.Dialogs;
using GW_Frame;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace Core_Imp
{
    /// <summary>
    /// An Imperial research facility that studies STC fragments to
    /// unlock additional research prerequisites.
    /// </summary>
    [StaticConstructorOnStartup]
    public class Building_Cogitator : Building, IThingHolder
    {
        #region Constants

        /// <summary>
        /// The amount of research work required per study object.
        /// </summary>
        private const float WorkPerStudyObject = 2500f;

        /// <summary>
        /// The interval between power consumption updates.
        /// </summary>
        private const int PowerUpdateInterval = 250;

        /// <summary>
        /// The interval between study state validation checks.
        /// </summary>
        private const int StudyValidationInterval = 180;

        /// <summary>
        /// The default tick value when no research work has occurred.
        /// </summary>
        private const int DefaultLastWorkedTick = -999;

        #endregion

        #region Textures

        private static readonly Texture2D CancelIcon =
            ContentFinder<Texture2D>.Get("UI/Designators/Cancel");

        private static readonly Texture2D StudySTCFragmentsIcon =
            ContentFinder<Texture2D>.Get("UI/GW_STCFragment_study");

        #endregion

        #region Fields

        /// <summary>
        /// Stores items delivered to the Cogitator for study.
        /// </summary>
        public ThingOwner innerContainer;

        /// <summary>
        /// The item requirements of the currently selected study.
        /// </summary>
        public List<StudyRequirement> studyRequirements;

        [Unsaved(false)]
        private CompPowerTrader cachedPowerComp;

        [Unsaved(false)]
        private float lastWorkAmount = -1f;

        private int lastWorkedTick = DefaultLastWorkedTick;
        private ResearchProjectDef project;
        private float totalWorkRequired;
        private float workDone;
        private bool workingInt;

        #endregion

        #region Properties

        /// <summary>
        /// Gets whether the Cogitator can currently perform research.
        /// </summary>
        public AcceptanceReport CanBeWorkedOnNow
        {
            get
            {
                if (!Spawned || !Working || !HasValidStudy())
                {
                    return false;
                }

                if (StudyAlreadyCompleted)
                {
                    return false;
                }

                if (NeedsItems)
                {
                    return false;
                }

                if (!PowerOn)
                {
                    return "NoPower".Translate().CapitalizeFirst();
                }

                return true;
            }
        }

        /// <summary>
        /// Gets whether additional study objects must be delivered.
        /// </summary>
        public bool NeedsItems =>
            Working && StudyRequirementsNotMet().Any();

        /// <summary>
        /// Gets whether the Cogitator currently has power.
        /// </summary>
        public bool PowerOn => PowerTraderComp?.PowerOn ?? false;

        /// <summary>
        /// Gets the normalized progress of the current study.
        /// </summary>
        public float ProgressPercent =>
            totalWorkRequired > 0f
                ? Mathf.Clamp01(workDone / totalWorkRequired)
                : 0f;

        /// <summary>
        /// Gets the display name of the selected research project.
        /// </summary>
        public string ResearchName =>
            project != null ? project.LabelCap.ToString() : null;

        /// <summary>
        /// Gets whether a study is currently active.
        /// </summary>
        public bool Working => workingInt;

        /// <summary>
        /// Gets the currently selected research project.
        /// </summary>
        public ResearchProjectDef CurrentProject => project;

        /// <summary>
        /// Gets whether the selected study has already been completed
        /// elsewhere or the research project itself is finished.
        /// </summary>
        public bool StudyAlreadyCompleted =>
            project != null &&
            (
                project.IsFinished ||
                StudyManager?.CompletedAllRequirements(project) == true
            );

        /// <summary>
        /// Gets the Framework component responsible for tracking
        /// completed research study requirements.
        /// </summary>
        private WorldComponent_StudyManager StudyManager =>
            Find.World?.GetComponent<WorldComponent_StudyManager>();

        /// <summary>
        /// Gets the cached power component.
        /// </summary>
        private CompPowerTrader PowerTraderComp
        {
            get
            {
                cachedPowerComp ??= this.TryGetComp<CompPowerTrader>();
                return cachedPowerComp;
            }
        }

        #endregion

        #region Initialization and Persistence

        /// <inheritdoc />
        public override void PostPostMake()
        {
            base.PostPostMake();

            studyRequirements = new List<StudyRequirement>();

            innerContainer = new ThingOwner<Thing>(
                this,
                oneStackOnly: false);
        }

        /// <inheritdoc />
        public override void SpawnSetup(
            Map map,
            bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);

            EnsureInitialized();
        }

        /// <inheritdoc />
        public override void ExposeData()
        {
            base.ExposeData();

            // Preserve the original serialization keys for existing saves.
            Scribe_Deep.Look(
                ref innerContainer,
                "innerContainer",
                this);

            Scribe_Values.Look(
                ref workingInt,
                "workingInt",
                false);

            Scribe_Values.Look(
                ref workDone,
                "workDone",
                0f);

            Scribe_Values.Look(
                ref totalWorkRequired,
                "totalWorkRequired",
                0f);

            Scribe_Values.Look(
                ref lastWorkedTick,
                "lastWorkedTick",
                DefaultLastWorkedTick);

            Scribe_Collections.Look(
                ref studyRequirements,
                "studyRequirements",
                LookMode.Deep);

            Scribe_Defs.Look(
                ref project,
                "project");

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                EnsureInitialized();

                // Cached runtime values must not survive loading.
                cachedPowerComp = null;
                lastWorkAmount = -1f;

                workDone = Mathf.Max(0f, workDone);
                totalWorkRequired = Mathf.Max(0f, totalWorkRequired);
            }
        }

        /// <summary>
        /// Ensures the internal container and requirement list exist.
        /// </summary>
        private void EnsureInitialized()
        {
            innerContainer ??= new ThingOwner<Thing>(
                this,
                oneStackOnly: false);

            studyRequirements ??= new List<StudyRequirement>();
        }

        #endregion

        #region Thing Holder Implementation

        /// <inheritdoc />
        public void GetChildHolders(List<IThingHolder> outChildren)
        {
            ThingOwnerUtility.AppendThingHoldersFromThings(
                outChildren,
                GetDirectlyHeldThings());
        }

        /// <inheritdoc />
        public ThingOwner GetDirectlyHeldThings()
        {
            return innerContainer;
        }

        #endregion

        #region Study Validation

        /// <summary>
        /// Determines whether a research project is deliberately disabled
        /// by a configurable patch or a missing module.
        /// </summary>
        /// <param name="research">
        /// The research project to inspect.
        /// </param>
        /// <returns>
        /// Whether the project is blocked by a research placeholder.
        /// </returns>
        private static bool IsResearchDisabled(
            ResearchProjectDef research)
        {
            string requiredBuilding =
                research?.requiredResearchBuilding?.defName;

            if (string.IsNullOrEmpty(requiredBuilding))
            {
                return false;
            }

            return requiredBuilding == "MPI_PatchDisabled" ||
                   requiredBuilding.StartsWith(
                       "MPI_ModMissing_",
                       System.StringComparison.Ordinal);
        }

        /// <summary>
        /// Determines whether the specified research project can be
        /// studied at this Cogitator.
        /// </summary>
        /// <param name="research">
        /// The research project to validate.
        /// </param>
        /// <returns>
        /// Whether the study can be started.
        /// </returns>
        public bool CanStartStudy(ResearchProjectDef research)
        {
            if (research == null ||
                research.IsFinished ||
                IsResearchDisabled(research) ||
                Working ||
                !Spawned ||
                !PowerOn)
            {
                return false;
            }

            WorldComponent_StudyManager manager = StudyManager;

            if (manager == null)
            {
                return false;
            }

            var extension =
                research.GetModExtension<
                    DefModExtension_ExtraPrerequisiteActions>();

            if (extension?.ItemStudyRequirements.NullOrEmpty() != false)
            {
                return false;
            }

            // Only display studies intended for this building type.
            if (extension.StudyLocation != def)
            {
                return false;
            }

            // Reject invalid study definitions.
            if (extension.ItemStudyRequirements.Any(
                requirement =>
                    requirement == null ||
                    requirement.StudyObject == null ||
                    requirement.NumberRequired <= 0))
            {
                return false;
            }

            // A null or empty prerequisite list is valid.
            if (research.prerequisites != null &&
                research.prerequisites.Any(
                    prerequisite =>
                        prerequisite == null ||
                        !prerequisite.IsFinished))
            {
                return false;
            }

            return !manager.CompletedAllRequirements(research);
        }

        /// <summary>
        /// Determines whether the active study still has a valid
        /// project and item requirement configuration.
        /// </summary>
        /// <returns>
        /// Whether the current study is valid.
        /// </returns>
        private bool HasValidStudy()
        {
            return project != null &&
                   !IsResearchDisabled(project) &&
                   project.HasModExtension<
                       DefModExtension_ExtraPrerequisiteActions>() &&
                   totalWorkRequired > 0f &&
                   !studyRequirements.NullOrEmpty() &&
                   studyRequirements.All(
                       requirement =>
                           requirement != null &&
                           requirement.StudyObject != null &&
                           requirement.NumberRequired > 0);
        }

        #endregion

        #region Study Requirements

        /// <summary>
        /// Gets the combined study requirements, grouped by item type.
        /// </summary>
        /// <returns>
        /// The total required quantity for each study object.
        /// </returns>
        private IEnumerable<StudyRequirement> CombinedRequirements()
        {
            if (studyRequirements.NullOrEmpty())
            {
                yield break;
            }

            var requirements = studyRequirements
                .Where(requirement =>
                    requirement != null &&
                    requirement.StudyObject != null &&
                    requirement.NumberRequired > 0)
                .GroupBy(requirement => requirement.StudyObject);

            foreach (var group in requirements)
            {
                yield return new StudyRequirement
                {
                    StudyObject = group.Key,
                    NumberRequired = group.Sum(
                        requirement => requirement.NumberRequired)
                };
            }
        }

        /// <summary>
        /// Gets the total stored quantity of a particular study object.
        /// </summary>
        /// <param name="studyObject">
        /// The item definition to count.
        /// </param>
        /// <returns>
        /// The combined quantity across all stored stacks.
        /// </returns>
        public int StoredStudyObjectCount(ThingDef studyObject)
        {
            if (studyObject == null || innerContainer == null)
            {
                return 0;
            }

            return innerContainer.TotalStackCountOfDef(studyObject);
        }

        /// <summary>
        /// Gets the remaining item requirements for the active study.
        /// </summary>
        /// <returns>
        /// Each missing study object and its remaining quantity.
        /// </returns>
        public IEnumerable<StudyRequirement> StudyRequirementsNotMet()
        {
            foreach (StudyRequirement requirement in CombinedRequirements())
            {
                int storedCount =
                    StoredStudyObjectCount(requirement.StudyObject);

                int missingCount =
                    requirement.NumberRequired - storedCount;

                if (missingCount > 0)
                {
                    yield return new StudyRequirement
                    {
                        StudyObject = requirement.StudyObject,
                        NumberRequired = missingCount
                    };
                }
            }
        }

        /// <summary>
        /// Consumes the exact quantities required to complete the study.
        /// </summary>
        /// <returns>
        /// Whether all required study objects were consumed.
        /// </returns>
        private bool ConsumeRequiredStudyObjects()
        {
            var requirements = CombinedRequirements().ToList();

            // Validate every requirement before consuming any items.
            foreach (StudyRequirement requirement in requirements)
            {
                if (StoredStudyObjectCount(requirement.StudyObject) <
                    requirement.NumberRequired)
                {
                    return false;
                }
            }

            foreach (StudyRequirement requirement in requirements)
            {
                int remaining = requirement.NumberRequired;

                // Iterate backwards because removing a complete stack
                // changes the contents of the container.
                for (int i = innerContainer.Count - 1;
                     i >= 0 && remaining > 0;
                     i--)
                {
                    Thing storedItem = innerContainer[i];

                    if (storedItem.def != requirement.StudyObject)
                    {
                        continue;
                    }

                    int quantity = Mathf.Min(
                        storedItem.stackCount,
                        remaining);

                    Thing consumedItem =
                        innerContainer.Take(storedItem, quantity);

                    if (consumedItem == null)
                    {
                        return false;
                    }

                    remaining -= consumedItem.stackCount;
                    consumedItem.Destroy();
                }

                if (remaining > 0)
                {
                    return false;
                }
            }

            return true;
        }

        #endregion

        #region Study Lifecycle

        /// <summary>
        /// Starts studying the specified research project.
        /// </summary>
        /// <param name="research">
        /// The research project to study.
        /// </param>
        public void Start(ResearchProjectDef research)
        {
            EnsureInitialized();

            if (!CanStartStudy(research))
            {
                return;
            }

            Reset();

            // Do not mix undropped items from a previous study with
            // the ingredients of a new study.
            if (innerContainer.Any)
            {
                return;
            }

            var extension =
                research.GetModExtension<
                    DefModExtension_ExtraPrerequisiteActions>();

            project = research;

            // Copy requirements so the original XML definitions
            // cannot be modified by the building's runtime state.
            studyRequirements = extension.ItemStudyRequirements
                .Select(requirement => new StudyRequirement
                {
                    StudyObject = requirement.StudyObject,
                    NumberRequired = requirement.NumberRequired
                })
                .ToList();

            totalWorkRequired = studyRequirements.Sum(
                requirement => requirement.NumberRequired)
                * WorkPerStudyObject;

            workingInt = true;
        }

        /// <summary>
        /// Adds research work to the current study.
        /// </summary>
        /// <param name="workAmount">
        /// The amount of work performed during the current tick.
        /// </param>
        public void DoWork(float workAmount)
        {
            if (!CanBeWorkedOnNow.Accepted ||
                workAmount <= 0f)
            {
                return;
            }

            workDone = Mathf.Min(
                workDone + workAmount,
                totalWorkRequired);

            lastWorkAmount = workAmount;
            lastWorkedTick = Find.TickManager.TicksGame;
        }

        /// <summary>
        /// Completes the study and unlocks its additional research
        /// prerequisites in the GrimWorld Framework.
        /// </summary>
        /// <param name="pawn">
        /// The pawn responsible for completing the study.
        /// </param>
        /// <param name="debugFinish">
        /// Whether developer-mode completion should bypass normal
        /// item and work requirements.
        /// </param>
        public void Finish(Pawn pawn = null, bool debugFinish = false)
        {
            if (!Working || !HasValidStudy() || !Spawned)
            {
                return;
            }

            WorldComponent_StudyManager manager = StudyManager;

            if (manager == null)
            {
                return;
            }

            // Another Cogitator may already have completed this study.
            // Return our stored objects instead of consuming duplicates.
            if (StudyAlreadyCompleted)
            {
                Reset();
                return;
            }

            if (!debugFinish)
            {
                if (!CanBeWorkedOnNow.Accepted ||
                    ProgressPercent < 1f)
                {
                    return;
                }

                if (!ConsumeRequiredStudyObjects())
                {
                    Log.Error(
                        "[GrimWorld Core Imperialis] Failed to consume " +
                        "the required Cogitator study objects.");

                    return;
                }
            }

            // The Framework tracks completion by item definition,
            // not by individual stack or item quantity.
            manager.CompleteAllRequirements(project);

            string researcherName =
                pawn?.Name?.ToString() ??
                "GW_UnknownResearcher".Translate().ToString();

            Find.LetterStack.ReceiveLetter(
                "GW_NewResearchDiscovered".Translate(),
                "GW_StudyCompleteMessage".Translate(
                    researcherName,
                    project.LabelCap),
                LetterDefOf.PositiveEvent);

            // Return any surplus or unrelated stored items.
            Reset();
        }

        /// <summary>
        /// Cancels the current study and returns its stored items.
        /// </summary>
        private void Reset()
        {
            workingInt = false;
            project = null;
            workDone = 0f;
            totalWorkRequired = 0f;
            lastWorkAmount = -1f;
            lastWorkedTick = DefaultLastWorkedTick;

            studyRequirements = new List<StudyRequirement>();

            ReturnStoredItems();
        }

        /// <summary>
        /// Attempts to return stored items to the surrounding map.
        /// Items remain in the container if placement is unavailable.
        /// </summary>
        private void ReturnStoredItems()
        {
            if (innerContainer == null ||
                !innerContainer.Any ||
                !Spawned ||
                Map == null)
            {
                return;
            }

            IntVec3 dropPosition = def.hasInteractionCell
                ? InteractionCell
                : Position;

            innerContainer.TryDropAll(
                dropPosition,
                Map,
                ThingPlaceMode.Near);
        }

        #endregion

        #region Building Lifecycle

        /// <inheritdoc />
        protected override void Tick()
        {
            base.Tick();

            innerContainer?.DoTick();

            if (this.IsHashIntervalTick(StudyValidationInterval))
            {
                if (Working)
                {
                    // Cancel invalid or redundant studies.
                    if (!HasValidStudy() || StudyAlreadyCompleted)
                    {
                        Reset();
                    }
                }
                else
                {
                    // Retry dropping unused items if their previous
                    // placement attempt was unsuccessful.
                    ReturnStoredItems();
                }
            }

            if (this.IsHashIntervalTick(PowerUpdateInterval))
            {
                UpdatePowerConsumption();
            }
        }

        /// <summary>
        /// Updates power consumption according to recent study activity.
        /// </summary>
        private void UpdatePowerConsumption()
        {
            CompPowerTrader powerComp = PowerTraderComp;

            if (powerComp == null)
            {
                return;
            }

            bool recentlyWorked =
                Working &&
                lastWorkedTick + PowerUpdateInterval + 2 >=
                Find.TickManager.TicksGame;

            powerComp.PowerOutput = recentlyWorked
                ? -powerComp.Props.PowerConsumption
                : -powerComp.Props.idlePowerDraw;
        }

        /// <inheritdoc />
        public override void Destroy(
            DestroyMode mode = DestroyMode.Vanish)
        {
            Map previousMap = Map;
            IntVec3 previousPosition = Position;

            base.Destroy(mode);

            if (innerContainer == null)
            {
                return;
            }

            // Follow the vanilla casket lifecycle: attempt to recover
            // stored items after deconstruction or combat destruction.
            if (previousMap != null &&
                (
                    mode == DestroyMode.Deconstruct ||
                    mode == DestroyMode.KillFinalize
                ))
            {
                innerContainer.TryDropAll(
                    previousPosition,
                    previousMap,
                    ThingPlaceMode.Near);
            }

            // Dispose of any contents remaining in a destroyed holder.
            innerContainer.ClearAndDestroyContents();
        }

        #endregion

        #region User Interface

        /// <inheritdoc />
        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
            {
                yield return gizmo;
            }

            if (!Working)
            {
                var studyCommand = new Command_Action
                {
                    defaultLabel =
                        "GW_StudySTCFragments".Translate() + "...",

                    defaultDesc =
                        "GW_StudySTCFragmentsDescription".Translate(),

                    icon = StudySTCFragmentsIcon,

                    action = () =>
                        Find.WindowStack.Add(
                            new Dialog_StudySTCFragments(this))
                };

                if (!PowerOn)
                {
                    studyCommand.Disable(
                        "CannotUseNoPower".Translate());
                }

                yield return studyCommand;
                yield break;
            }

            yield return new Command_Action
            {
                defaultLabel = "Cancel".Translate(),
                icon = CancelIcon,
                action = Reset
            };

            if (DebugSettings.ShowDevGizmos)
            {
                yield return new Command_Action
                {
                    defaultLabel = "DEV: Complete study STC",
                    action = () => Finish(debugFinish: true)
                };
            }
        }

        /// <inheritdoc />
        public override string GetInspectString()
        {
            string text = base.GetInspectString();

            if (!Working || project == null)
            {
                return text;
            }

            if (!text.NullOrEmpty())
            {
                text += "\n";
            }

            text +=
                "GW_DiscoveringProject".Translate() +
                project.LabelCap;

            text +=
                "\n" +
                "GW_Progress".Translate() +
                ": " +
                ProgressPercent.ToStringPercent();

            float estimatedWorkRate = lastWorkAmount > 0f
                ? lastWorkAmount
                : this.GetStatValue(StatDefOf.ResearchSpeedFactor);

            if (estimatedWorkRate > 0f && CanBeWorkedOnNow.Accepted)
            {
                int remainingTicks = Mathf.RoundToInt(
                    Mathf.Max(0f, totalWorkRequired - workDone) /
                    estimatedWorkRate);

                text +=
                    " (" +
                    "GW_DurationLeft"
                        .Translate(remainingTicks.ToStringTicksToPeriod())
                        .Resolve() +
                    ")";
            }

            AcceptanceReport report = CanBeWorkedOnNow;

            if (!report.Accepted && !report.Reason.NullOrEmpty())
            {
                text +=
                    "\n" +
                    (
                        "GW_StudyingPaused".Translate() +
                        ": " +
                        report.Reason
                    ).Colorize(ColorLibrary.RedReadable);
            }

            // Display the actual stored quantity against the total
            // required quantity, rather than the missing quantity.
            foreach (StudyRequirement requirement in CombinedRequirements())
            {
                int storedCount =
                    StoredStudyObjectCount(requirement.StudyObject);

                text +=
                    $"\n{requirement.StudyObject.LabelCap}: " +
                    $"{storedCount}/{requirement.NumberRequired}";
            }

            return text;
        }

        #endregion
    }
}