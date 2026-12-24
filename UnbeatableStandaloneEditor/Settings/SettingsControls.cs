using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;


namespace UnbeatableStandaloneEditor.Settings;

public partial class MenuLabel : OsuSpriteText
{
    public MenuLabel(string text)
    {
        Text = text;
        Font = OsuFont.Default.With(size: 14, weight: FontWeight.SemiBold);
        Margin = new MarginPadding { Bottom = 6, Top = 10 };
    }
}

public partial class VolumeSlider : RoundedSliderBar<double>
{
    public VolumeSlider(Bindable<double> volumeBindable)
    {
        RelativeSizeAxes = Axes.X;
        Current = volumeBindable;
        DisplayAsPercentage = true;
    }
}

public partial class TooltipCheckbox : OsuCheckbox, IHasTooltip, IFilterable
{
    public LocalisableString TooltipText { get; set; }

    private LocalisableString labelText;

    // Wrap in new because base doesn't have a getter
    public new LocalisableString LabelText
    {
        get => labelText;
        set
        {
            base.LabelText = value;
            labelText = value;
        }
    }

    public IEnumerable<LocalisableString> FilterTerms => new[] { LabelText };

    private bool matchingFilter = true;

    public bool MatchingFilter
    {
        get => matchingFilter;
        set
        {
            bool wasPresent = IsPresent;

            matchingFilter = value;

            if (IsPresent != wasPresent)
                Invalidate(Invalidation.Presence);
        }
    }

    public override bool IsPresent => base.IsPresent && MatchingFilter;

    public bool FilteringActive { get; set; }
}
