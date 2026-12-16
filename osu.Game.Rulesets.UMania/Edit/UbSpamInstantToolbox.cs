using System.Collections.Specialized;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.UMania.Edit.Blueprints;
using osu.Game.Rulesets.UMania.Objects;
using osu.Game.Screens.Edit;
using osuTK;

namespace osu.Game.Rulesets.UMania.Edit;

public partial class UbSpamInstantToolbox : EditorToolboxGroup
{
    private const float slider_spacing = 5;
        
    [Resolved]
    private OverlayColourProvider colourProvider { get; set; }
    
    [Resolved]
    private EditorBeatmap beatmap { get; set; }
    
    private readonly BindableBool active = new BindableBool(false);
    private UbNoteBuilder noteBuilder = new UbNoteBuilder(null);
    
    private bool writeLock = false;

    public UbSpamInstantToolbox() : base("Instant Spam")
    {
        RelativeSizeAxes = Axes.X;
        AutoSizeAxes = Axes.Y;
        
    }

    [BackgroundDependencyLoader]
    private void load(OverlayColourProvider colourProvider)
    {
        active.BindValueChanged(v => Alpha = v.NewValue ? 1 : 0, true);
        
        Children = new Drawable[]
        {
            new FillFlowContainer
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Direction = FillDirection.Vertical,
                Spacing = new Vector2(0, slider_spacing),
                Padding = new MarginPadding(5),
                Children = new Drawable[]
                {
                    new RoundedButton()
                    {
                        RelativeSizeAxes = Axes.X,
                        Height = 30,
                        Origin = Anchor.TopCentre,
                        Anchor = Anchor.TopCentre,
                        Scale = new Vector2(0.8f),
                        BackgroundColour = colourProvider.Background5,
                        HasTriangles = false,
                        Text = "Make instant",
                        Action = makeInstant
                    },
                    new OsuTextFlowContainer(t =>
                    {
                        t.Font = OsuFont.Default.With(size: 12, weight: FontWeight.Regular);
                    })
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Text = "Tip: 'Instant' means a negative hold. To un-instant a spam note, replace it. Selecting it might be slightly finicky.",
                        Colour = colourProvider.Content1.Opacity(0.8f),
                        Margin = new MarginPadding { Top = 4 },
                    }
                }
            }
        };
        
        beatmap.SelectedHitObjects.CollectionChanged += selectedCollectionChanged;
    }
    
    protected override void Dispose(bool isDisposing)
    {
        beatmap.SelectedHitObjects.CollectionChanged -= selectedCollectionChanged;
    }
    
    private void selectedCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        updateActiveState();
    }
    
    private void updateActiveState()
    {
        
        var selected = beatmap.SelectedHitObjects.OfType<ManiaHitObject>().ToList();

        if (selected.Count > 0)
        {
            foreach (var b in selected)
            {
                noteBuilder.ChangeHitObject(b);

                var icon = noteBuilder.InferObjectTypeIcon();
                if (icon != UbIconType.Spam)
                {
                    active.Value = false;
                
                    return;
                } 
            }
           
            active.Value = true;
            
        }
        else
        {
            active.Value = false;
            noteBuilder.ChangeHitObject(null);
        }
    }

    private void makeInstant()
    {
        foreach (var h in beatmap.SelectedHitObjects)
        {
            if (h is IHasDuration duration)
            {
                duration.Duration = -200;
                beatmap.Update(h);
            }
        }
    }

}