// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Utils;
using osu.Game.Graphics.UserInterface;
using osu.Game.Rulesets.UMania.Objects;
using osu.Game.Screens.Edit.Compose;

namespace osu.Game.Rulesets.UMania.Edit.Blueprints
{
    public partial class UbHoldNotePlacementBlueprint : HoldNotePlacementBlueprint
    {
        private readonly List<string> hitSampleInfos;
        private readonly List<int> columns;
        private readonly string mainBank;
        private readonly List<string>? singleHitSampleInfos;

        public UbHoldNotePlacementBlueprint(List<int> columns, List<string> hitSampleInfos, string mainBank, List<string>? singleHitSampleInfos = null)
        {
            this.hitSampleInfos = hitSampleInfos;
            this.columns = columns;
            this.mainBank = mainBank;
            this.singleHitSampleInfos = singleHitSampleInfos;
        }
        
        [BackgroundDependencyLoader]
        private void load()
        {
            if (composer.Is4Key && columns.Contains(2) && columns.Contains(3))
            {
                columns.Add(0);
                columns.Add(1);
            }
        }

        [Resolved]
        private UnbeatableHitObjectComposer composer { get; set; } = null!;

        protected override bool IsValidForPlacement => base.IsValidForPlacement &&
                                                       (composer.SettingShowAllowedColumns.Value ==
                                                           TernaryState.False || columns.Contains(HitObject.Column));

        [Resolved]
        private IPlacementHandler placementHandler { get; set; } = null!;
        
        public override void EndPlacement(bool commit)
        {
            

            if (composer == null)
                return;
            
            // Single note placement on 0 duration
            if (commit && IsValidForPlacement && Precision.AlmostEquals(HitObject.Duration, 0) && singleHitSampleInfos != null)
            {
                var newNote = new Note()
                {
                    StartTime = HitObject.StartTime,
                    Samples = HitObject.Samples,
                    HitWindows = HitObject.HitWindows,
                    Column = HitObject.Column,
                };
                
                var noteHelper2 = new UbNoteBuilderHelper(composer, newNote);
                noteHelper2.ApplyEverything(singleHitSampleInfos, mainBank);
                
                placementHandler.CommitPlacement(newNote);

                return;
            }
            
            base.EndPlacement(commit);

            var noteHelper = new UbNoteBuilderHelper(composer, HitObject);
            noteHelper.ApplyEverything(hitSampleInfos, mainBank);
        }
    }
}
