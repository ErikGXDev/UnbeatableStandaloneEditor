using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Framework.Utils;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Legacy;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.UMania.Edit.Blueprints;
using osu.Game.Rulesets.UMania.Objects;

namespace osu.Game.Rulesets.UMania.Beatmaps;

public class PassBeatmapConverter : BeatmapConverter<HitObject>
{
    public PassBeatmapConverter(IBeatmap beatmap, Ruleset ruleset, bool is4key, int msOffset, bool createSetpieces = false)
        : base(beatmap, ruleset)
    {
        this.is4Key = is4key;
        this.msOffset = msOffset;
        this.createSetpieces = createSetpieces;
    }
    
    private bool is4Key;
    private int msOffset = 0;
    private bool createSetpieces = false;

    public override bool CanConvert() => true;

    protected override IEnumerable<HitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
    {
        return [original];
    }
    
    private UbNoteBuilder noteBuilder = new UbNoteBuilder(null);

    public new Beatmap<HitObject> ConvertBeatmap(IBeatmap beatmap, CancellationToken token)
    {
        var convertBeatmap = base.ConvertBeatmap(beatmap, token);

        // Clone hitobjects to avoid mutating the original beatmap
        var clonedHitObjects = new List<HitObject>(convertBeatmap.HitObjects.Count);
        
        var zoomedOut4Key = false;
        
        foreach (var hitObject in convertBeatmap.HitObjects)
        {
            HitObject cloned;
            
            // Clone based on concrete type
            if (hitObject is Note note)
            {
                cloned = new Note
                {
                    StartTime = note.StartTime + msOffset,
                    Samples = cloneSamples(note.Samples),
                    Column = note.Column
                };
            }
            else if (hitObject is HoldNote holdNote)
            {
                cloned = new HoldNote
                {
                    StartTime = holdNote.StartTime + msOffset,
                    Duration = holdNote.Duration,
                    Column = holdNote.Column,
                    Samples = cloneSamples(holdNote.Samples),
                    NodeSamples = holdNote.NodeSamples
                };
            }
            else if (hitObject is ManiaHitObject maniaHitObject)
            {
                cloned = new ManiaHitObject
                {
                    StartTime = maniaHitObject.StartTime + msOffset,
                    Column = maniaHitObject.Column,
                    Samples = cloneSamples(maniaHitObject.Samples)
                };
            }
            else
            {
                // Fallback for unknown types - just use original
                cloned = hitObject;
                
                // Could this affect the editor beatmap?
                cloned.StartTime += msOffset;
            }
            
            // Convert X position if needed
            if (cloned is IHasXPosition xPosition && xPosition.X > 6)
            {
                xPosition.X = GetColumn(xPosition.X);
            }

            if (createSetpieces && cloned is IHasXPosition xPos2)
            {
                noteBuilder.ChangeHitObject(cloned);

                // Turn 0 duration spams into -200ms
                if (cloned is IHasDuration duration && Precision.AlmostEquals(duration.Duration, 0) && Precision.AlmostEquals(xPos2.X, 5))
                {
                    duration.Duration = -200;
                }
                
                if (noteBuilder.HasFileHitSample())
                {
                    var data = noteBuilder.GetFileHitSampleData();
                    

                    if (data.StartsWith("setpiece_") && (int)xPos2.X != 4) // setpiece_100_100, (scroll speed, distance), no cam notes
                    {
                        var parts = data.Split('_');
                        if (parts.Length == 3 && float.TryParse(parts[1], out float scrollSpeed) && int.TryParse(parts[2], out int distance))
                        {
                            // Setpiece notes have both a Whistle and Clap sample
                            var time = cloned.StartTime + (1000f / scrollSpeed + 15) - distance;
                            var setpiece = new Note
                            {
                                StartTime = time,
                                Samples = new List<HitSampleInfo>
                                {
                                    new HitSampleInfo(HitSampleInfo.HIT_WHISTLE, HitSampleInfo.BANK_NORMAL, string.Empty, 100),
                                    new HitSampleInfo(HitSampleInfo.HIT_CLAP, HitSampleInfo.BANK_NORMAL, string.Empty, 100)
                                },
                                Column = cloned is IHasXPosition xPos ? (int)xPos.X : 0
                            };

                            clonedHitObjects.Add(setpiece);
                        }
                    }
                    

                    if (data.StartsWith("blind") && (int)xPos2.X == 4)
                    {
                        cloned.StartTime = -10000;
                    }
                }
            }

            if (is4Key && cloned is IHasXPosition xPosition3)
            {
                // Manual check here because UbNoteBuilder wasnt working
                if ((int)(xPosition3.X) == 4)
                {
                    if (cloned.Samples.Any(s => s.Name == HitSampleInfo.HIT_WHISTLE))
                    {
                        zoomedOut4Key = !zoomedOut4Key;
                    }
                
                }
            }

            // 4-key correction
            if (cloned is IHasXPosition xPosition2 && xPosition2.X < 2 && is4Key)
            {
                // Notes with a Finish samples should be ignored in this logic
                var hasFinishSample = cloned.Samples.Any(s => s.Name == HitSampleInfo.HIT_FINISH);
                if (hasFinishSample)
                {
                    clonedHitObjects.Add(cloned);
                    continue;
                }
                
                
                xPosition2.X += 2;

                if (zoomedOut4Key)
                {
                    var flip1 = new Note() { StartTime = cloned.StartTime - 0.3, Column = 4 };
                    clonedHitObjects.Add(flip1);
                }

                clonedHitObjects.Add(cloned);
                
                if (zoomedOut4Key)
                {
                    var flip2 = new Note() { StartTime = cloned.StartTime + 0.3, Column = 4 };
                    clonedHitObjects.Add(flip2);
                }
            }
            else
            {
                clonedHitObjects.Add(cloned);
            }
            
        }
        
        var controlPointInfo = new ControlPointInfo();

        foreach (var timingPoint in convertBeatmap.ControlPointInfo.AllControlPoints)
        {
            
            if (timingPoint is TimingControlPoint or EffectControlPoint)
            {
                var clonedTimingPoint = timingPoint.DeepClone();

                clonedTimingPoint.Time += msOffset;

                controlPointInfo.Add(clonedTimingPoint.Time, clonedTimingPoint);
            }
        }
        
        convertBeatmap.HitObjects = clonedHitObjects;
        convertBeatmap.ControlPointInfo = controlPointInfo;
        
        return convertBeatmap;
    }

    private List<HitSampleInfo> cloneSamples(IList<HitSampleInfo> samples)
    {
        var cloned = new List<HitSampleInfo>(samples.Count);
        foreach (var sample in samples)
        {
            if (sample is ConvertHitObjectParser.FileHitSampleInfo fileSample)
            {
                cloned.Add(new ConvertHitObjectParser.FileHitSampleInfo(fileSample.Filename, fileSample.Volume));
                continue;
            }
            
            cloned.Add(new HitSampleInfo(sample.Name, sample.Bank, sample.Suffix, sample.Volume));
        }
        return cloned;
    }

    protected int GetColumn(float position)
    {

        float localXDivisor = 512f / 6;
        return Math.Clamp((int)MathF.Floor(position / localXDivisor), 0, 6 - 1);
    }
}
