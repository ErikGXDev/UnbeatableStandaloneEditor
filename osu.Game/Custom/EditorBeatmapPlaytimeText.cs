using System;
using Humanizer;
using Humanizer.Localisation;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Screens.Edit;

namespace osu.Game.Custom;

public partial class EditorBeatmapPlaytimeText : OsuSpriteText
{
    
    [Resolved]
    private EditorBeatmap editorBeatmap { get; set; } = null!;
    
    [Resolved]
    private Editor editor { get; set; } = null!;
    
    public EditorBeatmapPlaytimeText()
    {
        Font = OsuFont.Default.With(size: 14);
        Text = "Charted the song for 0 seconds";
    }

    private int unsavedEditorTime()
    {
        return (int)(DateTime.Now - editor.LastPlaytimeTrackedDate).TotalSeconds;
    }
    
    protected override void Update()
    {
        base.Update();
        DateTimeOffset epoch = DateTimeOffset.UnixEpoch;
        DateTimeOffset? storedValue = editorBeatmap.BeatmapInfo.BeatmapSet?.DateRanked;
        TimeSpan storedTime = storedValue.HasValue ? storedValue.Value - epoch : TimeSpan.Zero;
        TimeSpan timeSpan = storedTime + TimeSpan.FromSeconds(unsavedEditorTime());
        
        var message = $"Charted the song for {timeSpan.Humanize(minUnit: TimeUnit.Second, maxUnit: TimeUnit.Hour, precision: 2)}";
    
        Text = message;
    }
}