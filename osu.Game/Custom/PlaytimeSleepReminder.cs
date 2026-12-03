using System;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;

namespace osu.Game.Custom;

public partial class PlaytimeSleepReminder : OsuSpriteText
{
    public PlaytimeSleepReminder()
    {
        Font = OsuFont.Default.With(size: 14);
        Text = "Charted the song for 0 seconds";
    }

    protected override void Update()
    {
        base.Update();
        var userTimeZone = TimeZoneInfo.Local;
        var userTime = TimeZoneInfo.ConvertTime(DateTime.Now, userTimeZone);
        if (userTime.Hour >= 24 || userTime.Hour < 6)
        {
            Text = "(Perhaps you should get some sleep?)";
            Alpha = 1f;
        }
        else
        {
            Text = "";
            Alpha = 0f;
        }
    }
}