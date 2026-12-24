using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Framework.Platform;
using osu.Game.Configuration;
using osu.Game.Custom;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Dialog;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets;
using osu.Game.Rulesets.UMania;
using osu.Game.Rulesets.UMania.Configuration;
using osu.Game.Rulesets.UMania.UI;
using osuTK;
using UnbeatableStandaloneEditor.Import;

namespace UnbeatableStandaloneEditor.Settings;


public abstract partial class EditorSettingsSection : SettingsSection
{
    protected virtual float HorizontalPadding => 12;

    private Box? dimOverlay;

    [BackgroundDependencyLoader]
    private void load()
    {
        var contentContainer = (Container)FlowContent.Parent!;
        var outerContainer = (Container)contentContainer.Parent!;

        contentContainer.Padding = new MarginPadding
        {
            Top = contentContainer.Padding.Top,
            Bottom = contentContainer.Padding.Bottom,
            Left = contentContainer.Padding.Left + HorizontalPadding,
            Right = contentContainer.Padding.Right + HorizontalPadding,
        };

        foreach (var drawable in outerContainer.Children)
        {
            if (drawable is Box box && box.RelativeSizeAxes == Axes.Both)
                dimOverlay = box;
        }
    }

    protected override void Update()
    {
        base.Update();

        // fix odd dimming of unselected options
        if (dimOverlay is { } overlay && overlay.Alpha > 0)
        {
            overlay.ClearTransforms();
            overlay.Alpha = 0;
        }
    }

    protected override bool ShouldBeConsideredForInput(Drawable child) => true;
}

public partial class GeneralSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "General";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Cog };

    private TooltipCheckbox mouseCheckbox = null!;
    private TooltipCheckbox scrollDirectionCheckbox = null!;


    [BackgroundDependencyLoader]
    private void load(EditorConfigManager editorConfig, OsuConfigManager osuConfig, GameHost host, IRulesetConfigCache rulesetConfigCache)
    {
        Children = new Drawable[]
        {
            mouseCheckbox = new TooltipCheckbox()
            {
                LabelText = "Show system cursor",
                RelativeSizeAxes = Axes.X,
                Current = new Bindable<bool>(true),
                Margin = new MarginPadding { Bottom = 10, Top = 5  },
            },
            new TooltipCheckbox()
            {
                LabelText = "Reverse mouse scroll in editor",
                TooltipText = "Reverses scrolling with your mouse.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorReverseScroll),
                Margin = new MarginPadding { Bottom = 10 },
            },
            scrollDirectionCheckbox = new TooltipCheckbox
            {
                LabelText = "Up-scroll playfield",
                TooltipText = "When enabled, notes travel upwards instead of downwards.",
                RelativeSizeAxes = Axes.X,
                Current = new Bindable<bool>(),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox
            {
                LabelText = "Play hitsounds in camera lane",
                TooltipText =
                    "When off, hitting notes in the camera lane will not play their hit sound.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.PlaySamplesInCameraLane),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipTextInput()
            {
                LabelText = "Default charter name",
                TooltipText = "Pre-fills the \"Creator\" field in a newly created map.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<string>(OsuSetting.EditorDefaultUsername),
            }
        };

        mouseCheckbox.Current.Value = editorConfig.Get<bool>(EditorSetting.ShowSystemCursor);
        mouseCheckbox.Current.ValueChanged += e =>
        {
            if (e.NewValue)
                host.Window.CursorState &= ~CursorState.Hidden;
            else
                host.Window.CursorState |= CursorState.Hidden;

            editorConfig.SetValue(EditorSetting.ShowSystemCursor, e.NewValue);
        };

        var maniaConfig = (ManiaRulesetConfigManager)rulesetConfigCache.GetConfigFor(new UManiaRuleset())!;

        scrollDirectionCheckbox.Current.Value = maniaConfig.Get<ManiaScrollingDirection>(ManiaRulesetSetting.ScrollDirection) == ManiaScrollingDirection.Up;
        scrollDirectionCheckbox.Current.ValueChanged += e =>
            maniaConfig.SetValue(ManiaRulesetSetting.ScrollDirection, e.NewValue ? ManiaScrollingDirection.Up : ManiaScrollingDirection.Down);

    }
}

public partial class AdvancedSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Advanced";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Wrench };

    [BackgroundDependencyLoader]
    private void load(OsuConfigManager osuConfig)
    {
        var quickExportBindable = new Bindable<QuickExportAction>();

        Children = new Drawable[]
        {
            new TooltipCheckbox
            {
                LabelText = "4-Key mode in editor",
                TooltipText =
                    "Turns the first two columns into extra top/bottom lanes. Notes in these lanes are flipped automatically when zoomed out.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.Editor4KeyMode),
                Margin = new MarginPadding { Bottom = 10, Top = 5 },
            },
            new TooltipCheckbox
            {
                LabelText = "Key-based charting",
                TooltipText =
                    "Enable keybinds similar to the official editor.\nUse the keys 1-6 to place notes in a lane. Scroll while holding a key to add hold notes. Holding Shift places a Dodge, Double or Zoom instead.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorKeyBasedCharting),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox
            {
                LabelText = "UNANIMATED integration",
                TooltipText = "Enables new note types for Stefy's downloadable UNANIMATED mod. Adds new \"Animate\" note types for the 2nd lane, which can be edited in a new menu on the right when selected.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorUnanimated),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox
            {
                LabelText = "Note snippets",
                TooltipText = "Adds a new \"Snippets\" menu which allows you to save and re-use patterns of notes.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorNoteSnippets),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox
            {
                LabelText = "Nudge by 1ms (J/K)",
                TooltipText =
                    "When on, pressing J/K nudges notes 1ms up/down instead of a full beat.\n(This feature may be useful for placement ordering.)",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorNudgeByMilliseconds),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox
            {
                LabelText = "More hold transparency",
                TooltipText =
                    "Hold notes are slightly transparent so you can place notes behind them.\nThis setting makes them even more transparent, in case you have many hold notes at once.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorMoreTransparency),
                Margin = new MarginPadding { Bottom = 10 },
            },

            new TooltipCheckbox
            {
                LabelText = "Long export path fix",
                TooltipText = "Enable if UNBEATABLE can't load your exported map because the file name is too long. Makes exported file names shorter.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorShortNames),
                Margin = new MarginPadding { Bottom = 10 },
            },
            /*new TooltipNumberInput
            {
                LabelText = "Export note offset (ms)",
                TooltipText = TooltipNumberInput.OffsetTooltip,
                Current = osuConfig.GetBindable<int>(OsuSetting.EditorExportOffsetMs),
                MinimumValue = -1000,
                MaximumValue = 1000,
                Margin = new MarginPadding { Bottom = 6 },
            },*/
            new EnumDropdownSettingsInput<QuickExportAction>()
            {
                LabelText = "Quick-Export button",
                TooltipText = "Choose what the Quick Export button does, located in the bottom-right corner of the editor.",
                Current = quickExportBindable,
            }
        };

        quickExportBindable.Value = (QuickExportAction)osuConfig.Get<int>(OsuSetting.EditorQuickExportMode);
        quickExportBindable.BindValueChanged(e =>
        {
            osuConfig.SetValue(OsuSetting.EditorQuickExportMode, (int)e.NewValue);
        });
    }
}

public partial class VolumeSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Volume";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.VolumeUp };

    [BackgroundDependencyLoader]
    private void load(AudioManager audio, OverlayColourProvider colourProvider)
    {
        Children = new Drawable[]
        {
            new MenuLabel("Master Volume"),
            new VolumeSlider(audio.Volume),
            new MenuLabel("Music"),
            new VolumeSlider(audio.VolumeTrack),
            new MenuLabel("Effects"),
            new VolumeSlider(audio.VolumeSample),
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "Tip: Use Alt+Shift+Scroll to summon the volume controls anywhere in the editor.",
                Font = OsuFont.Default.With(size: 12, weight: FontWeight.Regular),
                Colour = colourProvider.Content1.Opacity(0.75f),
                Margin = new MarginPadding { Top = 8 },
            },
        };
    }
}

public partial class BackupSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Backups";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Save };

    [Resolved]
    private Storage storage { get; set; } = null!;

    [Resolved]
    private IDialogOverlay dialogOverlay { get; set; } = null!;

    [Resolved(canBeNull: true)]
    private OnScreenDisplay? onScreenDisplay { get; set; }


    [BackgroundDependencyLoader]
    private void load(OsuConfigManager osuConfig, OverlayColourProvider colourProvider, GameHost host, OsuColour colours)
    {
        var backupFileCount = storage.GetFiles("backups", "*" + backupSuffix).Count();

        Children = new Drawable[]
        {
            new TooltipCheckbox()
            {
                LabelText = "Automatically create backups",
                TooltipText = "Backups are created every time you save or leave the editor.",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.CreateBackups),
                Margin = new MarginPadding { Bottom = 10, Top = 5 },
            },
            new TooltipNumberInput
            {
                LabelText = "Backup interval (minutes)",
                TooltipText = "Additionally create a backup automatically this often while you are editing, even if you don't save. Set to 0 to disable.",
                Current = osuConfig.GetBindable<int>(OsuSetting.EditorBackupIntervalMinutes),
                MinimumValue = 0,
                MaximumValue = 240,
                Margin = new MarginPadding { Bottom = 10 },
            },
            new OsuTextFlowContainer(t => t.Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular))
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Text = "To use backups, you can import them through the import menu or with drag-and-drop.",
                Colour = colourProvider.Content1.Opacity(0.75f),
                Margin = new MarginPadding { Bottom = 8 },
            },
            new FillFlowContainer()
            {
                Direction = FillDirection.Horizontal,
                AutoSizeAxes = Axes.Y,
                RelativeSizeAxes = Axes.X,
                Spacing = new Vector2(10, 0),
                Children = new Drawable[]
                {
                    new RoundedButton()
                    {
                        Width = 180,
                        Height = 30,
                        Text = "Open backups folder",
                        Colour = colourProvider.Colour1,
                        BackgroundColour = colourProvider.Background2,
                        Scale = new Vector2(0.9f),
                        Action = () => host.OpenFileExternally(storage.GetFullPath("backups")),
                    },
                    new RoundedButton()
                    {
                        Width = 180,
                        Height = 30,
                        Text = "Clean up old backups",
                        Colour = colourProvider.Colour1,
                        BackgroundColour = backupFileCount > 1000 ? colours.DangerousButtonColour : colourProvider.Background2,
                        Scale = new Vector2(0.9f),
                        Action = cleanUpBackups,
                    },
                }
            },

        };
    }

    private string backupSuffix = ".backup.osu";

    private void cleanUpBackups()
    {
        var files = storage.GetFiles("backups", "*" + backupSuffix);

        var latestBackups = new Dictionary<string, (DateTime Date, string Path)>();
        var filesToDelete = new List<string>();

        foreach (var file in files)
        {
            var fileName = Path.GetFileName(file);

            if (!fileName.EndsWith(backupSuffix, StringComparison.OrdinalIgnoreCase))
                continue;

            var nameWithoutSuffix = fileName.TrimEnd(backupSuffix.ToCharArray());
            var parts = nameWithoutSuffix.Split('_');
            if (parts.Length < 7)
                continue;

            var dateString = string.Join("_", parts[^6..]);
            if (!DateTime.TryParseExact(dateString, "dd_MM_yy_HH_mm_ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var date))
                continue;

            var mapIdentifier = string.Join("_", parts[..^6]);
            if (latestBackups.TryGetValue(mapIdentifier, out var latestBackup))
            {
                if (date > latestBackup.Date)
                {
                    filesToDelete.Add(latestBackup.Path);
                    latestBackups[mapIdentifier] = (date, file);
                }
                else
                    filesToDelete.Add(file);
            }
            else
                latestBackups.Add(mapIdentifier, (date, file));
        }

        if (filesToDelete.Count == 0)
        {
            onScreenDisplay?.Display(new ImportPopover.BeatmapEditorToast($"No backups to clean up."));
            return;
        }

        dialogOverlay.Push(new ConfirmDialog(
            $"Clean up {filesToDelete.Count} backups?\nThis will delete all backups except the most recent one for each chart!",
            () =>
            {
                foreach (var file in filesToDelete)
                    storage.Delete(file);

                onScreenDisplay?.Display(new ImportPopover.BeatmapEditorToast($"Cleaned up {filesToDelete.Count} backups."));
            }));


    }
}

public partial class WebsocketSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Useful Mods";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Tools };

    [BackgroundDependencyLoader]
    private void load(OverlayColourProvider colourProvider)
    {
        Children = new Drawable[]
        {
            // WebSocket Mod
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "Websocket Mod",
                Font = OsuFont.Default.With(size: 20, weight: FontWeight.SemiBold),
                Colour = colourProvider.Content1,
                Margin = new MarginPadding { Top = 5 },
            },
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "by Erik",
                Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular),
                Colour = colourProvider.Content1,
                Margin = new MarginPadding { Bottom = 8 },
            },
            new OsuTextFlowContainer(t => t.Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular))
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Text = "Install the Websocket mod to quickly test your maps in UNBEATABLE through the editor.\nIf you have the mod installed, simply leave the game open while editing maps to get access to a new Websocket export option.",
                Colour = colourProvider.Content1.Opacity(0.85f),
                Margin = new MarginPadding { Bottom = 8 },
            },
            new RoundedButton
            {
                Width = 150,
                Height = 30,
                Text = "Download",
                Colour = colourProvider.Colour1,
                BackgroundColour = colourProvider.Background2,
                Scale = new Vector2(0.9f),
                Action = () => BrowserUtil.OpenUrl("https://github.com/ErikGXDev/UnbeatableWebsocket#readme-start"),
            },

            // Practice Mode
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "Practice Mode",
                Font = OsuFont.Default.With(size: 20, weight: FontWeight.SemiBold),
                Colour = colourProvider.Content1,
                Margin = new MarginPadding { Top = 25 },
            },
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "by Stefyfresh",
                Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular),
                Colour = colourProvider.Content1,
                Margin = new MarginPadding { Bottom = 5 },
            },
            new OsuTextFlowContainer(t => t.Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular))
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Text = "The practice mode mod allows you to test your maps at different timestamps, in combination with the Websocket mod.",
                Colour = colourProvider.Content1.Opacity(0.85f),
                Margin = new MarginPadding { Bottom = 8, Top = 5 },
            },
            new RoundedButton
            {
                Width = 150,
                Height = 30,
                Text = "Download",
                Colour = colourProvider.Colour1,
                BackgroundColour = colourProvider.Background2,
                Scale = new Vector2(0.9f),
                Action = () => BrowserUtil.OpenUrl("https://github.com/Stefyfresh/UNBEATABLE-practice-mode"),
            },
        };
    }
}

public partial class ExperimentalSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Experimental";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Flask };

    [BackgroundDependencyLoader]
    private void load(OsuConfigManager osuConfig, OverlayColourProvider colourProvider)
    {
        Children = new Drawable[]
        {
            new OsuSpriteText()
            {
                AllowMultiline = true,
                RelativeSizeAxes = Axes.X,
                Text = "Specific features for specific use cases.",
                Font = OsuFont.Default.With(size: 14, weight: FontWeight.Regular),
                Colour = colourProvider.Content1.Opacity(0.85f),
                Margin = new MarginPadding { Bottom = 8 },
            },
            /*new TooltipCheckbox()
            {
                LabelText = "Add inverse audio offset on imports",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorImportInverseOffsetOption),
                Margin = new MarginPadding { Bottom = 10 },
            },*/
            new TooltipCheckbox()
            {
                LabelText = "Enable Setpiece note tool",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorSetpieceNote),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Enable note spawn delay toolbox",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorSetpieceSillyShenanigans),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Enable blind sideswap toolbox",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorEvilInAKettle),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Enable instant spam toolbox",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorSlightlyLessEvil),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Invert Keycharting shift for UNANIMATED notes",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorInvertKeychartUnanimated),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Invert Placement Order list order",
                RelativeSizeAxes = Axes.X,
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorInvertPlacementOrder),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Rectangle-aware placement snap",
                TooltipText = "Makes the range for placing notes \"less far down\".",
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorFlooredSnap),
                Margin = new MarginPadding { Bottom = 10 },
            },
            new TooltipCheckbox()
            {
                LabelText = "Remove <tags> from exported file names",
                TooltipText = "Prevent filename bloat from <uppercase> tags.",
                Current = osuConfig.GetBindable<bool>(OsuSetting.EditorRemoveTagsForFilename),
            }
        };
    }
}

public partial class KeyBindingsSettingsSection : EditorSettingsSection
{
    public override LocalisableString Header => "Key Bindings";

    public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Keyboard };

    [BackgroundDependencyLoader]
    private void load()
    {
        Children = new Drawable[]
        {
            new EditorKeyBindingsSubsection(),
        };
    }
}
