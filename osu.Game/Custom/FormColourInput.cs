using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.UserInterfaceV2;

namespace osu.Game.Custom;

// Colour input similar to a FormTextInput (but uneditable), that shows a ColourPickerPopover when clicked. 
public partial class FormColourInput : FormTextBox, IHasPopover
{
    private partial class PaletteButton : OsuClickableContainer
    {
        private Box box = null!;
        public PaletteButton()
        {
            Child = new Container()
            {
                Masking = true,
                CornerRadius = 3,
                RelativeSizeAxes = Axes.Both,
                Child = box = new Box()
                {
                    RelativeSizeAxes = Axes.Both,
                }
            };
        }
        
        public void SetColour(Colour4 colour)
        {
            box.Colour = colour;
        }
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        PaletteButton paletteButton;
        
        AddInternal(paletteButton = new PaletteButton()
        {
            Width = 38,
            Height = 38,
            Anchor = Anchor.CentreRight,
            Origin = Anchor.CentreRight,
            Margin = new MarginPadding() { Right = 7 },
            Action = this.ShowPopover
        });
        
        CurrentColour.BindValueChanged(color =>
        {
            if (writeLock)
                return;
            
            writeLock = true;
            Current.Value = color.NewValue.ToHex();
            writeLock = false;
            paletteButton.SetColour(CurrentColour.Value);
        });
        
        Current.BindValueChanged(color =>
        {
            if (color.NewValue.Length > 9)
                return;
            
            if (writeLock || !Colour4.TryParseHex(color.NewValue, out var parsed))
                return;
            
            writeLock = true;
            CurrentColour.Value = Colour4.FromHex(color.NewValue);
            writeLock = false;
            paletteButton.SetColour(CurrentColour.Value);
        }, true);
    }

    private bool writeLock = false;
    
    public Bindable<Colour4> CurrentColour { get; } = new Bindable<Colour4>(Colour4.White);

    public Popover? GetPopover() => new FormColourPalette.ColourPickerPopover()
    {
        Current = { BindTarget = CurrentColour }
    };
}