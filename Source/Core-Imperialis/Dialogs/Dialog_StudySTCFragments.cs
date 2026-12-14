using GW_Frame;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace Core_Imp.Dialogs
{
    /// <summary>
    /// Provides an interface for selecting STC research projects
    /// and inspecting the technologies they unlock.
    /// </summary>
    [StaticConstructorOnStartup]
    public class Dialog_StudySTCFragments : Window
    {
        #region Constants

        /// <summary>
        /// The height reserved for the dialog header.
        /// </summary>
        protected const float HeaderHeight = 35f;

        /// <summary>
        /// The dimensions of the dialog's action buttons.
        /// </summary>
        protected static readonly Vector2 ButSize =
            new Vector2(150f, 38f);

        private const int YPerRequirement = 33;
        private const int YMarginPerRequirement = 5;
        private const int ItemSpacing = 10;

        #endregion

        #region Colors

        /// <summary>
        /// The border color used by the dialog's menu sections.
        /// </summary>
        private static readonly Color MenuSectionBGBorderColor =
            new ColorInt(135, 135, 135).ToColor;

        /// <summary>
        /// The color used to identify incomplete prerequisites.
        /// </summary>
        private static readonly Color MissingPrerequisiteColor =
            ColorLibrary.RedReadable;

        /// <summary>
        /// The background tint used for unmatched search results.
        /// </summary>
        private static readonly Color NoMatchTintColor =
            Widgets.MenuSectionBGFillColor;

        #endregion

        #region Fields

        /// <summary>
        /// The translated title displayed at the top of the dialog.
        /// </summary>
        protected string Header =
            "GW_StudyFragmentsDialogTitle".Translate();

        /// <summary>
        /// The inherited search infrastructure used to match
        /// unlockable definitions.
        /// </summary>
        protected QuickSearchWidget quickSearchWidget =
            new QuickSearchWidget();

        /// <summary>
        /// The horizontal offset reserved for the search widget.
        /// </summary>
        protected float searchWidgetOffsetX;

        /// <summary>
        /// The Cogitator associated with this dialog.
        /// </summary>
        private readonly Building_Cogitator cogitator;

        /// <summary>
        /// Cached unlockable definitions grouped by their additional
        /// research prerequisites.
        /// </summary>
        private Dictionary<
            ResearchProjectDef,
            List<Pair<
                ResearchPrerequisitesUtility.UnlockedHeader,
                List<Def>>>>
            cachedUnlockedDefsGroupedByPrerequisites;

        /// <summary>
        /// The calculated content height of the research details panel.
        /// </summary>
        private float rightScrollViewHeight;

        /// <summary>
        /// The scroll position of the available research projects.
        /// </summary>
        private Vector2 scrollPosition = Vector2.zero;

        /// <summary>
        /// The scroll position of the selected project's details.
        /// </summary>
        private Vector2 scrollPositionRight = Vector2.zero;

        /// <summary>
        /// The currently selected research project.
        /// </summary>
        private ResearchProjectDef selectedProject;

        /// <summary>
        /// Reusable storage for Ideology-related unlock labels.
        /// </summary>
        private readonly List<string> tmpSuffixesForUnlocked =
            new List<string>();

        #endregion

        #region Initialization

        /// <summary>
        /// Creates a research selection dialog for the specified
        /// Cogitator.
        /// </summary>
        /// <param name="cogitator">
        /// The building that will perform the selected study.
        /// </param>
        public Dialog_StudySTCFragments(
            Building_Cogitator cogitator)
        {
            this.cogitator = cogitator;

            forcePause = true;
            absorbInputAroundWindow = true;
        }

        /// <inheritdoc />
        public override Vector2 InitialSize =>
            new Vector2(1000f, 500f);

        #endregion

        #region Window Rendering

        /// <inheritdoc />
        public override void DoWindowContents(Rect rect)
        {
            // Reserve space for the main window title.
            Rect insideRect = new Rect(
                rect.x,
                rect.y + HeaderHeight,
                rect.width,
                rect.height - HeaderHeight);

            // Divide the dialog into project selection and
            // research details panels.
            Rect leftHalf = insideRect.LeftHalf();
            Rect rightHalf = insideRect.RightHalf();

            leftHalf.width -= 5f;

            rightHalf.x += 5f;
            rightHalf.width -= 5f;

            Rect rightOutRect = new Rect(
                rightHalf.x + 5f,
                rightHalf.y + HeaderHeight,
                rightHalf.width - 10f,
                rightHalf.height - 40f);

            Rect outRect = new Rect(
                leftHalf.x + 5f,
                leftHalf.y + HeaderHeight,
                leftHalf.width - 10f,
                leftHalf.height - HeaderHeight - 50f);

            DrawWindowHeader(rect, leftHalf, rightHalf);

            Text.Font = GameFont.Small;

            WorldComponent_StudyManager studyManager =
                Find.World?.GetComponent<
                    WorldComponent_StudyManager>();

            if (studyManager == null)
            {
                return;
            }

            // Only display projects that are currently eligible
            // for study at this Cogitator.
            List<ResearchProjectDef> visibleProjects =
                studyManager.ResearchProjects
                    .Where(project =>
                        cogitator.CanStartStudy(project))
                    .ToList();

            // Clear selections that are no longer available.
            if (selectedProject != null &&
                !visibleProjects.Contains(selectedProject))
            {
                selectedProject = null;
                rightScrollViewHeight = 0f;
                scrollPositionRight = Vector2.zero;
            }

            DrawProjectList(outRect, visibleProjects);

            DoBottomButtons(new Rect(
                rect.x + 5f,
                rect.yMax - ButSize.y - 5f,
                rect.width,
                ButSize.y));

            DrawResearchDetails(rightOutRect);
        }

        /// <summary>
        /// Draws the window title, panel backgrounds and section
        /// headings.
        /// </summary>
        /// <param name="rect">
        /// The full window content area.
        /// </param>
        /// <param name="leftHalf">
        /// The project selection panel.
        /// </param>
        /// <param name="rightHalf">
        /// The research details panel.
        /// </param>
        private void DrawWindowHeader(
            Rect rect,
            Rect leftHalf,
            Rect rightHalf)
        {
            Rect titleRect = new Rect(
                rect.x,
                rect.y,
                rect.width,
                30f);

            Text.Font = GameFont.Medium;

            Widgets.Label(titleRect, Header);

            Widgets.DrawMenuSection(leftHalf);
            Widgets.DrawMenuSection(rightHalf);

            // Draw the separator beneath each panel heading.
            GUI.color = MenuSectionBGBorderColor;

            Widgets.DrawBox(new Rect(
                leftHalf.x,
                leftHalf.y + 30f,
                200f,
                1f));

            Widgets.DrawBox(new Rect(
                rightHalf.x,
                rightHalf.y + 30f,
                200f,
                1f));

            GUI.color = Color.white;

            leftHalf.x += 5f;
            rightHalf.x += 5f;

            Widgets.Label(
                leftHalf,
                "GW_Projects".Translate());

            Widgets.Label(
                rightHalf,
                "GW_DiscoveredResearchDetails".Translate());
        }

        #endregion

        #region Research Project Selection

        /// <summary>
        /// Draws the scrollable list of available research projects.
        /// </summary>
        /// <param name="outRect">
        /// The visible project list area.
        /// </param>
        /// <param name="visibleProjects">
        /// The projects currently available for study.
        /// </param>
        private void DrawProjectList(
            Rect outRect,
            List<ResearchProjectDef> visibleProjects)
        {
            int requirementCount = visibleProjects
                .Select(project =>
                    project.GetModExtension<
                        DefModExtension_ExtraPrerequisiteActions>())
                .SelectMany(extension =>
                    extension.ItemStudyRequirements)
                .Count();

            int cumulativeHeight =
                requirementCount * YPerRequirement +
                visibleProjects.Count *
                (YMarginPerRequirement + ItemSpacing);

            Rect viewRect = new Rect(
                outRect.x,
                outRect.y,
                outRect.width - 16f,
                cumulativeHeight);

            Widgets.BeginScrollView(
                outRect,
                ref scrollPosition,
                viewRect);

            outRect.y += 3f;

            foreach (ResearchProjectDef project in visibleProjects)
            {
                var extension =
                    project.GetModExtension<
                        DefModExtension_ExtraPrerequisiteActions>();

                int itemHeight =
                    extension.ItemStudyRequirements.Count *
                    YPerRequirement +
                    YMarginPerRequirement;

                Rect backgroundRect = new Rect(
                    outRect.x + 3f,
                    outRect.y,
                    outRect.width - 25f,
                    itemHeight);

                Widgets.DrawOptionBackground(
                    backgroundRect,
                    project == selectedProject);

                Widgets.Label(
                    new Rect(
                        backgroundRect.x + 10f,
                        backgroundRect.y + 10f,
                        backgroundRect.width,
                        backgroundRect.height),
                    project.LabelCap);

                DrawStudyRequirements(
                    backgroundRect,
                    extension.ItemStudyRequirements);

                if (Widgets.ButtonInvisible(
                    backgroundRect,
                    false))
                {
                    if (selectedProject != project)
                    {
                        selectedProject = project;

                        // Reset the details panel when changing
                        // the selected research project.
                        scrollPositionRight = Vector2.zero;
                        rightScrollViewHeight = 0f;
                    }
                }

                outRect.y += itemHeight + ItemSpacing;
            }

            Widgets.EndScrollView();
        }

        /// <summary>
        /// Draws the required study objects and their quantities.
        /// </summary>
        /// <param name="backgroundRect">
        /// The research project's display area.
        /// </param>
        /// <param name="requirements">
        /// The study objects required by the project.
        /// </param>
        private void DrawStudyRequirements(
            Rect backgroundRect,
            List<StudyRequirement> requirements)
        {
            int yOffset = 0;

            foreach (StudyRequirement requirement in requirements)
            {
                string label =
                    $"{requirement.NumberRequired} x ";

                Vector2 labelSize = Text.CalcSize(label);

                Widgets.Label(
                    new Rect(
                        backgroundRect.xMax - 40f - labelSize.x,
                        backgroundRect.y + 10f + yOffset,
                        labelSize.x,
                        backgroundRect.height),
                    label);

                Widgets.DrawTextureFitted(
                    new Rect(
                        backgroundRect.xMax - 40f,
                        backgroundRect.y + yOffset,
                        40f,
                        40f),
                    requirement.StudyObject.uiIcon,
                    1f);

                yOffset += YPerRequirement;
            }
        }

        #endregion

        #region Dialog Actions

        /// <summary>
        /// Determines whether the selected project can currently
        /// be studied.
        /// </summary>
        /// <returns>
        /// Whether the selected study can be started.
        /// </returns>
        protected virtual bool CanAccept()
        {
            return selectedProject != null &&
                   cogitator.CanStartStudy(selectedProject);
        }

        /// <summary>
        /// Draws the dialog's close and start study buttons.
        /// </summary>
        /// <param name="rect">
        /// The area reserved for the action buttons.
        /// </param>
        protected virtual void DoBottomButtons(Rect rect)
        {
            Rect startButtonRect = new Rect(
                rect.x + ButSize.x + 10f,
                rect.y,
                ButSize.x,
                ButSize.y);

            if (Widgets.ButtonText(
                startButtonRect,
                "GW_StartStudy".Translate(),
                active: CanAccept()))
            {
                Accept();
            }

            Rect closeButtonRect = new Rect(
                rect.x,
                rect.y,
                ButSize.x,
                ButSize.y);

            if (Widgets.ButtonText(
                closeButtonRect,
                "Close".Translate()))
            {
                Close(true);
            }
        }

        /// <summary>
        /// Accepts the currently selected research project.
        /// </summary>
        private void Accept()
        {
            StartAssembly();
        }

        /// <summary>
        /// Starts the selected STC study after validating its
        /// availability.
        /// </summary>
        private void StartAssembly()
        {
            if (!CanAccept())
            {
                return;
            }

            cogitator.Start(selectedProject);

            // Do not close the window if the building rejected
            // the study request.
            if (cogitator.Working)
            {
                Close(true);
            }
        }

        #endregion

        #region Research Details

        /// <summary>
        /// Draws the scrollable details of the selected research
        /// project.
        /// </summary>
        /// <param name="rightOutRect">
        /// The visible research details area.
        /// </param>
        private void DrawResearchDetails(Rect rightOutRect)
        {
            Rect viewRect = new Rect(
                rightOutRect.x,
                rightOutRect.y,
                rightOutRect.width - 16f,
                rightScrollViewHeight);

            Widgets.BeginScrollView(
                rightOutRect,
                ref scrollPositionRight,
                viewRect);

            if (selectedProject != null)
            {
                rightScrollViewHeight =
                    DrawUnlockableHyperlinks(
                        rightOutRect,
                        selectedProject);
            }
            else
            {
                rightScrollViewHeight = 0f;
            }

            Widgets.EndScrollView();
        }

        /// <summary>
        /// Draws hyperlinks to the definitions unlocked by a
        /// research project.
        /// </summary>
        /// <param name="rect">
        /// The area available for the unlockable definitions.
        /// </param>
        /// <param name="project">
        /// The selected research project.
        /// </param>
        /// <returns>
        /// The total height occupied by the rendered content.
        /// </returns>
        private float DrawUnlockableHyperlinks(
            Rect rect,
            ResearchProjectDef project)
        {
            var unlockedGroups =
                UnlockedDefsGroupedByPrerequisites(project);

            if (unlockedGroups.NullOrEmpty())
            {
                return 0f;
            }

            float yMin = rect.yMin;
            float x = rect.x;

            foreach (var group in unlockedGroups)
            {
                ResearchPrerequisitesUtility.UnlockedHeader header =
                    group.First;

                rect.x = x;

                // Display additional prerequisites when the
                // unlocked definition requires multiple projects.
                if (!header.unlockedBy.Any())
                {
                    Widgets.LabelCacheHeight(
                        ref rect,
                        "Unlocks".Translate() + ":");
                }
                else
                {
                    Widgets.LabelCacheHeight(
                        ref rect,
                        string.Concat(
                            "UnlockedWith".Translate(),
                            " ",
                            HeaderLabel(header),
                            ":"));
                }

                rect.x += 6f;
                rect.yMin += rect.height;

                foreach (Def unlocked in group.Second)
                {
                    Rect itemRect = new Rect(
                        rect.x,
                        rect.yMin,
                        rect.width,
                        24f);

                    Color? color = null;

                    // Retain the existing search-filter rendering
                    // infrastructure for future UI improvements.
                    if (quickSearchWidget.filter.Active)
                    {
                        if (MatchesUnlockedDef(unlocked))
                        {
                            Widgets.DrawTextHighlight(itemRect);
                        }
                        else
                        {
                            color = NoMatchTint(
                                Widgets.NormalOptionColor);
                        }
                    }

                    var hyperlink =
                        new Dialog_InfoCard.Hyperlink(unlocked);

                    Widgets.HyperlinkWithIcon(
                        itemRect,
                        hyperlink,
                        null,
                        2f,
                        6f,
                        color,
                        truncateLabel: false,
                        LabelSuffixForUnlocked(unlocked));

                    rect.yMin += 24f;
                }
            }

            return rect.yMin - yMin;
        }

        /// <summary>
        /// Builds the display label for a group of research
        /// prerequisites.
        /// </summary>
        /// <param name="headerProject">
        /// The prerequisite group to display.
        /// </param>
        /// <returns>
        /// A comma-separated list of research prerequisite labels.
        /// </returns>
        private string HeaderLabel(
            ResearchPrerequisitesUtility.UnlockedHeader headerProject)
        {
            StringBuilder builder = new StringBuilder();

            for (int i = 0;
                 i < headerProject.unlockedBy.Count;
                 i++)
            {
                ResearchProjectDef prerequisite =
                    headerProject.unlockedBy[i];

                if (i > 0)
                {
                    builder.Append(", ");
                }

                string label = prerequisite.LabelCap;

                if (!prerequisite.IsFinished)
                {
                    label = label.Colorize(
                        MissingPrerequisiteColor);
                }

                builder.Append(label);
            }

            return builder.ToString();
        }

        #endregion

        #region Ideology Integration

        /// <summary>
        /// Builds an additional label identifying memes and
        /// cultures associated with an unlocked definition.
        /// </summary>
        /// <param name="unlocked">
        /// The unlocked definition to inspect.
        /// </param>
        /// <returns>
        /// A formatted suffix, or null when no relevant
        /// Ideology definitions are found.
        /// </returns>
        private string LabelSuffixForUnlocked(Def unlocked)
        {
            if (!ModLister.IdeologyInstalled)
            {
                return null;
            }

            tmpSuffixesForUnlocked.Clear();

            foreach (MemeDef meme in
                     DefDatabase<MemeDef>.AllDefs)
            {
                if (meme.AllDesignatorBuildables.Contains(unlocked))
                {
                    tmpSuffixesForUnlocked.AddDistinct(
                        meme.LabelCap);
                }

                if (meme.thingStyleCategories.NullOrEmpty())
                {
                    continue;
                }

                foreach (ThingStyleCategoryWithPriority styleCategory
                         in meme.thingStyleCategories)
                {
                    if (styleCategory.category
                        .AllDesignatorBuildables.Contains(unlocked))
                    {
                        tmpSuffixesForUnlocked.AddDistinct(
                            meme.LabelCap);
                    }
                }
            }

            foreach (CultureDef culture in
                     DefDatabase<CultureDef>.AllDefs)
            {
                if (culture.thingStyleCategories.NullOrEmpty())
                {
                    continue;
                }

                foreach (ThingStyleCategoryWithPriority styleCategory
                         in culture.thingStyleCategories)
                {
                    if (styleCategory.category
                        .AllDesignatorBuildables.Contains(unlocked))
                    {
                        tmpSuffixesForUnlocked.AddDistinct(
                            culture.LabelCap);
                    }
                }
            }

            if (!tmpSuffixesForUnlocked.Any())
            {
                return null;
            }

            return " (" +
                   tmpSuffixesForUnlocked.ToCommaList() +
                   ")";
        }

        #endregion

        #region Search Helpers

        /// <summary>
        /// Determines whether an unlocked definition matches the
        /// current search filter.
        /// </summary>
        /// <param name="unlocked">
        /// The definition to inspect.
        /// </param>
        /// <returns>
        /// Whether the definition matches the filter.
        /// </returns>
        private bool MatchesUnlockedDef(Def unlocked)
        {
            return quickSearchWidget.filter.Matches(
                unlocked.label);
        }

        /// <summary>
        /// Applies the tint used for unmatched search results.
        /// </summary>
        /// <param name="color">
        /// The original display color.
        /// </param>
        /// <returns>
        /// The tinted display color.
        /// </returns>
        private Color NoMatchTint(Color color)
        {
            return Color.Lerp(
                color,
                NoMatchTintColor,
                0.4f);
        }

        #endregion

        #region Research Cache

        /// <summary>
        /// Retrieves the unlockable definitions associated with a
        /// research project, grouped by additional prerequisites.
        /// </summary>
        /// <param name="project">
        /// The research project to inspect.
        /// </param>
        /// <returns>
        /// The cached groups of unlockable definitions.
        /// </returns>
        private List<Pair<
            ResearchPrerequisitesUtility.UnlockedHeader,
            List<Def>>>
            UnlockedDefsGroupedByPrerequisites(
                ResearchProjectDef project)
        {
            cachedUnlockedDefsGroupedByPrerequisites ??=
                new Dictionary<
                    ResearchProjectDef,
                    List<Pair<
                        ResearchPrerequisitesUtility.UnlockedHeader,
                        List<Def>>>>();

            if (!cachedUnlockedDefsGroupedByPrerequisites
                .TryGetValue(project, out var value))
            {
                value = ResearchPrerequisitesUtility
                    .UnlockedDefsGroupedByPrerequisites(project);

                cachedUnlockedDefsGroupedByPrerequisites.Add(
                    project,
                    value);
            }

            return value;
        }

        #endregion
    }
}