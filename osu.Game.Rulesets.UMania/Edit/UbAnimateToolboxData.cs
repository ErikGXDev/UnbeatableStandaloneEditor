using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Logging;
using osu.Game.Custom;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using Container = osu.Framework.Graphics.Containers.Container;

namespace osu.Game.Rulesets.UMania.Edit;

public enum CategoryType
{
    UNANIMATED,
    Camera,
    Character,
    Gameplay,
    [Description("Stage Switch")]
    StageScene,
    [Description("Weather Visuals")]
    Visuals,
    UI,
    Countdown,
    [Description("Background Video")]
    BackgroundVideo
}

public enum UnanimatedAction
{
    [Description("Set Default Stage")]
    DefaultStageScene,
    
    [Description("Show background video")]
    ShowBackgroundVideo,
    
    [Description("Disable Countdown")]
    DisableCountdown,
    
    [Description("Custom Countdown")]
    CustomCountdown,
    
    [Description("Disable mouse movement")]
    DisableMouseMovement,
    
    [Description("Use old units (pre-0.1.14)")]
    LegacyCameraUnits,
    
}

public enum CameraAction
{
    [Description("Reset")]
    Reset,

    [Description("Camera Target")]
    CameraTarget,

    [Description("Zoom Offset")]
    ZoomOffset,

    [Description("Zoom Target")]
    ZoomTarget,

    [Description("Rotation Offset")]
    RotOffset,

    [Description("Rotation Target")]
    RotTarget,

    [Description("Horizontal Offset")]
    HorizontalOffset,

    [Description("Horizontal Target")]
    HorizontalTarget,

    [Description("Custom Camera Target")]
    CustomCameraTarget,
    
    [Description("Custom Camera Offset")]
    CustomCameraOffset,
    
    [Description("Custom Rotation Target")]
    CustomRotTarget,
    
    [Description("Custom Rotation Offset")]
    CustomRotOffset,

    [Description("Ease Time")]
    EaseTime,

    [Description("Ease Mode")]
    EaseMode,

    [Description("FOV Target")]
    FOVTarget,

    [Description("FOV Offset")]
    FOVOffset
}

public enum CustomModifier
{
    [Description("None")]
    Normal,
    
    [Description("Instant")]
    Instant,
    
    [Description("Reversed")]
    Reversed,
}

public enum CharacterAction
{
    Reset,
    
    [Description("Set Character")]
    SetCharacter,
    
    [Description("Show Assist")]
    ShowAssist,
    
    [Description("Set Opacity")] 
    SetOpacity,
    
    [Description("Set BG Opacity")]
    SetBGOpacity,
}

public enum GameplayAction
{
    [Description("Screen Shake")]
    ScreenShake,
    
    [Description("Screen Rotation")]
    ScreenRot,
    
    [Description("Screen Zoom")]
    ScreenZoom,
    
    [Description("Shake Intensity")]
    ScreenShakeIntensity,
    
    [Description("Rotation Intensity")]
    ScreenRotIntensity,
    
    [Description("Zoom Intensity")]
    ScreenZoomIntensity,
    
    [Description("Note Debris")]
    NoteDebris,
    
    [Description("Note Colours")]
    NoteColours,
    
    [Description("Note In Range Colour")]
    NoteInRangeColour
}

public enum StageSceneAction
{
    TrainStationRhythm,
    StadiumPast,
    StadiumPresent,
    DreamReflection,
    PrisonYard,
    MovingTrain,
    LighthouseStage,
    LoadingDockInterior,
    RecordingStudio,
    CityStreet,
    CityCenter,
    TutorialRhythm,
    RichPeopleConcert,
    AlleywayStage,
    WarehouseStage,
    HARMLobby,
    HARMZeroMomentArray,
    HARMSforzandoArena,
    HARMGraveyard,
    NSR_Stage,
    GreenscreenRhythm,
    PlaybackStage,
    BirdBrainRhythm,
    WomenWrestlingRhythm,
    NOISZRhythm,
    TrainStationRhythmPixel,
}

public enum StageSceneActionWithReset
{
    Reset,
    TrainStationRhythm,
    StadiumPast,
    StadiumPresent,
    DreamReflection,
    PrisonYard,
    MovingTrain,
    LighthouseStage,
    LoadingDockInterior,
    RecordingStudio,
    CityStreet,
    CityCenter,
    TutorialRhythm,
    RichPeopleConcert,
    AlleywayStage,
    WarehouseStage,
    HARMLobby,
    HARMZeroMomentArray,
    HARMSforzandoArena,
    HARMGraveyard,
    NSR_Stage,
    GreenscreenRhythm,
    PlaybackStage,
    BirdBrainRhythm,
    WomenWrestlingRhythm,
    NOISZRhythm,
    TrainStationRhythmPixel,
}


public enum VisualsAction
{
    [Description("Time and Weather")]
    TimeAndWeather,
    
    [Description("Cloud Rotation")]
    CloudRotation
}

public enum WeatherOption
{
    Reset,
    
    [Description("Morning Clear")]
    Morning_Clear, 
    [Description("Morning Foggy")]
    Morning_Foggy, 
    [Description("Midday Clear")]
    Midday_Clear, 
    [Description("Afternoon Clear")]
    Afternoon_Clear, 
    [Description("Sunset Clear")]
    Sunset_Clear, 
    [Description("Evening Clear")]
    Evening_Clear, 
    [Description("Evening Foggy")]
    Evening_Foggy
}

public enum UIAction
{
    [Description("Force Locked UI")]
    ForceLockedUI,
    
    Show,
    
    Hide,
    
    [Description("Slide In")]
    SlideIn,
    
    [Description("Slide Out")]
    SlideOut,
    
    Pulse,
    
    [Description("Position Offset")]
    PositionOffset,
    
    [Description("Rotation Offset")]
    RotationOffset,
    
    [Description("BG Dimming")]
    BGDimming
}


public enum PulseMode
{
    Both,
    Even,
    Odd
}


public enum CameraPoint
{
    [Description("Left")]
    Left = 1,

    [Description("Left Wide")]
    LeftWide = 2,

    [Description("Wide")]
    Wide = 3,

    [Description("Right Wide")]
    RightWide = 4,

    [Description("Right")]
    Right = 5
}

public enum CameraEasing
{
    Linear = 1,
    BaseGame,
    CubicBezier,
    InSine,
    OutSine,
    InOutSine,
    InQuad,
    OutQuad,
    InOutQuad,
    InCubic,
    OutCubic,
    InOutCubic,
    InQuart,
    OutQuart,
    InOutQuart,
    InQuint,
    OutQuint,
    InOutQuint,
    InExpo,
    OutExpo,
    InOutExpo,
    InCirc,
    OutCirc,
    InOutCirc,
    InElastic,
    OutElastic,
    InOutElastic,
    InBack,
    OutBack,
    InOutBack,
    InBounce,
    OutBounce,
    InOutBounce,
    Flash,
    InFlash,
    OutFlash,
    InOutFlash,
}

public enum CountdownAction
{
    Count,
    Tick,
    Display,
    Text,
    Font,
    [Description("Rotation Offset")]
    RotationOffset,
    [Description("Rotation Target")]
    RotationTarget,
}

public enum CountdownFontSelection
{
    LiberationSans,
    Mostwasted,
    PermanentMarker,
    LondrinaSolid,
    NikkyouSans,
    RubikMonoOne,
    ZCOOLKuaiLe,
    MochiyPopOne,
    Jua
}

public enum BackgroundVideoAction
{
    Show,
    Hide,
    Lock,
    AspectRatioMode
}

public enum LockMode
{
    [Description("None (Reset)")]
    None,
    
    [Description("To Camera")]
    ToCamera,
    
    [Description("To World")]
    ToWorld
}

public enum AspectRatioMode
{
    [Description("No Scaling")]
    NoScaling,
    [Description("Fit Vertically")]
    FitVertically,
    [Description("Fit Horizontally")]
    FitHorizontally,
    [Description("Fit Inside (Default)")]
    FitInside,
    [Description("Fit Outside")]
    FitOutside,
    [Description("Stretch")]
    Stretch
}

/*
 Yeah
public enum GameAction
{
    [Description("Crash...")]
    Crash,
    Freeze
}*/


public partial class UbAnimateToolboxData
{

    public static string CharacterListText = """
                                             List of available characters:

                                             Beat, Beat (Hoodie), Beat (Guitar), Beat (Up), Beat (Nothing), Clef, Quaver, Quaver (Acoustic), Quaver (CQC), Treble, Rest, Rest (OMF), Eve, Grace, Crest, Crest (Maid), DC, Poco, Apoco, Penny, Sforzando, JamieP, Quaver (Shrimp)
                                             
                                             ---
                                             
                                             Type "Reset" to reset the character.
                                             """;

    public static string StageListText = """
                                         List of available stages:

                                         TrainStationRhythm, StadiumPast, StadiumPresent, DreamReflection, PrisonYard, MovingTrain, LighthouseStage, LoadingDockInterior, RecordingStudio, CityStreet, CityCenter, RichPeopleConcert, AlleywayStage, WarehouseStage, HARMLobby, HARMZeroMomentArray, HARMSforzandoArena, HARMGraveyard, NSR_Stage, GreenscreenRhythm, PlaybackStage, BirdBrainRhythm, WomenWrestlingRhythm, NOISZRhythm, NSR_Stage, TrainStationRhythmPixel
                                         
                                         ---
                                         
                                         Stage swapping only works if the "Default" stage is selected in UNBEATABLE.
                                         """;

    public static string ShowHideText = """
                                        Show or hide UI elements by entering them here, separated by semicolons (;). Leave empty to target all.
                                        
                                        List of available UI elements:
                                        Score, Accuracy, MaxCombo, VignetteBars, BlackBGBars, FourByThreeBars, Health, LeftJudgementLine, RightJudgementLine, MeasureBars, SpeedLines, UpNextIndicators, Reticle, Notes, HitEffects
                                        """;
    
    public static string SlideInOutText = """
                                        Show or hide UI elements with a transition by entering them here, separated by semicolons (;). Leave empty to target all.

                                        List of available UI elements:
                                        AllOverlayUI, LeftJudgementLine, RightJudgementLine, BackgroundGradient, HealthBar, SpeedLines, FourByThreeBars, BlackBGBars
                                        """;

    public static string CountdownBeatsText = """
                                              List of numbers the countdown should show, separated by semicolons (;). 
                                              0 does nothing and -1 will clear the countdown.

                                              Example: 1;0;2;0;1;2;3;4
                                              """;

    public static string BGOpacityHint = """
                                         Target specific background characters, separated by semicolons (;). Use 'All' to target all.
                                         
                                         List of available characters:
                                         Left, LeftMiddle, Middle, RightMiddle, Right
                                         """;

    public static string FontHint = """
                                    Enter the font name to use for the countdown text.

                                    List of available fonts:
                                    LiberationSans, Mostwasted, PermanentMarker, LondrinaSolid, NikkyouSans, RubikMonoOne, ZCOOLKuaiLe, MochiyPopOne, Jua

                                    (The default Countdown font is "Mostwasted")
                                    """;
    
    public static string[] ShowHideElements = new string[]
    {
        "Score", "Accuracy", "MaxCombo", "VignetteBars", "BlackBGBars", "FourByThreeBars", "Health", "LeftJudgementLine", "RightJudgementLine", "MeasureBars", "SpeedLines", "UpNextIndicators", "Reticle", "Notes", "Judgements", "HitEffects"
    };
    
    public static string[] SlideInOutElements = new string[]
    {
        "AllOverlayUI", "LeftJudgementLine", "RightJudgementLine", "BackgroundGradient", "HealthBar", "SpeedLines", "FourByThreeBars", "BlackBGBars"
    };
    
    public static string[] BGOpacityElements = new string[]
    {
        "Left", "LeftMiddle", "Middle", "RightMiddle", "Right"
    };

    public static string[] NoteColoursNoteTypes = new string[]
    {
        "Normal", "Double", "Spike", "Pink"
    };
    
    public static string[] NoteColoursLanes = new string[]
    {
        "LowLeft", "MidLeft", "TopLeft", "LowRight", "MidRight", "TopRight"
    };
    
    public interface IOption {}
    
    public abstract class BaseOption : IOption
    {
        public string Label { get; protected set; } = string.Empty;
        
        public abstract (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged = null);
        
    }

    public class ConditionalOption : IOption
    {
        public int TargetIndex { get; set; }
        public object TargetValue { get; set; }
        public List<IOption> Options { get; set; }
        
        public ConditionalOption(int targetIndex, object targetValue, List<IOption> options)
        {
            TargetIndex = targetIndex;
            TargetValue = targetValue;
            Options = options;
        }
    }
    
    public partial class DecorativeOption : IOption
    {
        public Func<Drawable> CreateDrawable { get; set; }
        
        public DecorativeOption(Func<Drawable> createDrawable)
        {
            CreateDrawable = createDrawable;
        }
        
        
    }

    public partial class LinkDecoration : Container
    {
        private string url;
        private string text;
        public LinkDecoration(string url, string text)
        {
            this.url = url;
            this.text = text;
            AutoSizeAxes = Axes.Y;
            RelativeSizeAxes = Axes.X;
        }

        [BackgroundDependencyLoader]
        private void load(OverlayColourProvider colourProvider)
        {
            Child = new RoundedButton()
            {
                HasTriangles = false,
                Text = text,
                Action = () => BrowserUtil.OpenUrl(url),
                BackgroundColour = colourProvider.Background5,
                Height = 30,
                Width = 160,
                Scale = new osuTK.Vector2(0.75f),
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            };
        }
    }

    public abstract class BaseOption<TBindable> : BaseOption where TBindable : IBindable
    {
    }

    public class FloatOption : BaseOption<BindableFloat>
    {
        
        public static Bindable<bool> UseTextBox = new Bindable<bool>(false);
        
        public float DefaultValue { get; set; }
        public float Min { get; set; }
        public float Max { get; set; }
        public float[]? Markers { get; set; }
        public float Precision { get; set; }

        public FloatOption(string label, float defaultValue, float min, float max, float precision = 0.01f, float[]? markers = null)
        {
            Label = label;
            DefaultValue = defaultValue;
            Min = min;
            Max = max;
            Precision = precision;
            Markers = markers;
        }

        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {
            var finalFloatBindable = new BindableFloat() { Default = DefaultValue, Precision = Precision };
            finalFloatBindable.BindValueChanged(v => { onValueChanged?.Invoke(); });
            
            var sliderBindable = new BindableFloat() { MinValue = Min, MaxValue = Max, Default = DefaultValue, Precision = Precision };
            var boxBindable = new Bindable<string>() { Default = DefaultValue.ToString(CultureInfo.InvariantCulture) };
            
            var boxMidBindable = new Bindable<string>() { Default = DefaultValue.ToString(CultureInfo.InvariantCulture) };
            boxBindable.CopyTo(boxMidBindable);
            
            var slider = new FormSliderBar<float>()
            {
                LabelFormat = i => i.ToString(CultureInfo.InvariantCulture),
                Caption = Label,
                Current = sliderBindable,
                KeyboardStep = 1,
                TransferValueOnCommit = true
            };
            
            boxBindable.BindValueChanged(v =>
            {
                var newFloat = float.TryParse(v.NewValue, CultureInfo.InvariantCulture, out var parsed) ? parsed : sliderBindable.Value;
                
                if (sliderBindable.Value != newFloat)
                    sliderBindable.Value = newFloat;
                
                if (finalFloatBindable.Value != newFloat)
                    finalFloatBindable.Value = newFloat;
                
                if (boxMidBindable.Value != v.NewValue)
                    boxMidBindable.Value = v.NewValue;
            }, true);
            
            sliderBindable.BindValueChanged(v =>
            {
                if (boxBindable.Value != v.NewValue.ToString(CultureInfo.InvariantCulture))
                    boxBindable.Value = v.NewValue.ToString(CultureInfo.InvariantCulture);
                
                if (finalFloatBindable.Value != v.NewValue)
                    finalFloatBindable.Value = v.NewValue;
            }, true);
            
            finalFloatBindable.BindValueChanged(v =>
            {
                if (sliderBindable.Value != v.NewValue)
                    sliderBindable.Value = v.NewValue;
                
                if (boxBindable.Value != v.NewValue.ToString(CultureInfo.InvariantCulture))
                    boxBindable.Value = v.NewValue.ToString(CultureInfo.InvariantCulture);
            });
            
            
            var numberBox = new FormNumberBox(allowDecimals: Precision < 1)
            {
                Alpha = 0,
                Caption = Label,
                Current = boxMidBindable,
            };
            
            numberBox.OnCommit += (_, _) =>
            {
                var newFloat = float.TryParse(boxMidBindable.Value, CultureInfo.InvariantCulture, out var parsed) ? parsed : sliderBindable.Value;
                
                if (sliderBindable.Value != newFloat)
                    sliderBindable.Value = newFloat;
                
                if (finalFloatBindable.Value != newFloat)
                    finalFloatBindable.Value = newFloat;
            };
            
            var container = new Container()
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Children = new Drawable[]
                {
                    slider,
                    numberBox
                }
            };
            
            UseTextBox.BindValueChanged(v =>
            {
                if (v.NewValue)
                {
                    slider.Alpha = 0;
                    numberBox.Alpha = 1;
                }
                else
                {
                    numberBox.Alpha = 0;
                    slider.Alpha = 1;
                    
                    // Clamp the slider value to the min/max if the textbox value is out of bounds
                    var numberBoxValue = float.TryParse(boxBindable.Value, CultureInfo.InvariantCulture, out var parsed) ? parsed : sliderBindable.Value;
                    
                    // Clamp the value to precision
                    numberBoxValue = (float)Math.Round(numberBoxValue / Precision) * Precision;
                    
                    if (numberBoxValue < Min || numberBoxValue > Max)
                    {
                        var clampedValue = Math.Clamp(numberBoxValue, Min, Max);
                        sliderBindable.Value = clampedValue;
                        boxBindable.Value = clampedValue.ToString(CultureInfo.InvariantCulture);
                    }
                    
                }
            }, true);
            
            
            if (Markers != null)
            {
                slider.SetMarkersScheduled(Markers.ToList());
                Logger.Log("Markers set for slider: " + string.Join(", ", Markers));
            }
            
            return (container, finalFloatBindable);
        }
    }
    
    public class StringOption : BaseOption<Bindable<string>>
    {
        public string DefaultValue { get; set; }
        
        public string HintText { get; set; }
        
        public StringOption(string label, string defaultValue, string hintText = "")
        {
            Label = label;
            DefaultValue = defaultValue;
            HintText = hintText;
        }
        
        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {
            var bindable = new Bindable<string>(DefaultValue);
            
            //bindable.BindValueChanged(v => onValueChanged?.Invoke());
            
            var textBox = new FormTextBox()
            {
                Caption = Label,
                Current = bindable,
                HintText = HintText,
            };
            
            textBox.OnCommit += (_,_) => onValueChanged?.Invoke();
            
            return (textBox, bindable);
        }
    }

    public class IntCheckboxOption : BaseOption<BindableFloat>
    {
        public float DefaultValue { get; set; }
        
        public IntCheckboxOption(string label, int defaultValue)
        {
            Label = label;
            DefaultValue = defaultValue;
        }
        
        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {
            var bindable = new BindableFloat(DefaultValue);
            
            var boolBindable = new BindableBool { Value = DefaultValue == 1 };
            
            boolBindable.BindValueChanged(v =>
            {
                var newInt = v.NewValue ? 1 : 0;
                if (bindable.Value != newInt)
                    bindable.Value = newInt;
                else
                    onValueChanged?.Invoke();
            });
            
            bindable.BindValueChanged(v =>
            {
                var newBool = v.NewValue == 1 ? true : false;
                if (boolBindable.Value != newBool)
                    boolBindable.Value = newBool;
                else
                    onValueChanged?.Invoke();
            });
            
            var checkbox = new FormCheckBox()
            {
                Caption = Label,
                Current = boolBindable
            };
            
            return (checkbox, bindable);
        }
    }
    
    
    // An option that represents an enum by having the dropdown items be the enum values as strings
    public class EnumStringOption<T> : BaseOption<Bindable<string>> where T : struct, Enum
    {
        public Type EnumType { get; set; }
        
        public EnumStringOption(string label)
        {
            Label = label;
            EnumType = typeof(T);
        }
        
        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {

            var firstEnumValue = Enum.GetValues<T>().First();
            
            var firstString = firstEnumValue.ToString();
            
            var stringBindable = new Bindable<string>(firstString);
            
            stringBindable.BindValueChanged(v => onValueChanged?.Invoke());
            
            // Find the first enum value of the enum for default value
            var enumBindable = new Bindable<T>(firstEnumValue);

            // Attempt to back-bind string changes if the string value is newer than the enum value
            stringBindable.BindValueChanged(v =>
            {
                if (enumBindable.Value.ToString() == v.NewValue)
                    return;
                
                if (Enum.TryParse<T>(v.NewValue, out var parsedEnum))
                {
                    enumBindable.Value = parsedEnum;
                }
            });
            
            enumBindable.BindValueChanged(v =>
            {
                stringBindable.Value = v.NewValue.ToString();
            });
            
            var dropdown = new FormEnumDropdown<T>()
            {
                Caption = Label,
                Current = enumBindable,
            };
            
            return (dropdown, stringBindable);
        }
    }
    
    // An option that represents an enum by having the items be the enum values as integers, but the dropdown items are the enum values as strings
    public class EnumIntOption<T> : BaseOption<BindableInt> where T : struct, Enum
    {
        public Type EnumType { get; set; }
        
        public EnumIntOption(string label)
        {
            Label = label;
            EnumType = typeof(T);
        }
        
        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {
            var intBindable = new BindableInt();
            
            intBindable.BindValueChanged(v => onValueChanged?.Invoke());
            
            var enumBindable = new Bindable<T>();

            // Attempt to back-bind int changes if the int value is newer than the enum value
            intBindable.BindValueChanged(v =>
            {
                if (Convert.ToInt32(enumBindable.Value) == v.NewValue)
                    return;
                
                if (Enum.IsDefined(typeof(T), v.NewValue))
                {
                    enumBindable.Value = (T)Enum.ToObject(typeof(T), v.NewValue);
                }
            });
            
            
            enumBindable.BindValueChanged(v =>
            {
                intBindable.Value = Convert.ToInt32(v.NewValue);
            });

            var dropdown = new FormEnumDropdown<T>()
            {
                Caption = Label,
                Current = enumBindable
            };
            
            return (dropdown, intBindable);
        }
    }
    
    private partial class StringListSelectButton : RoundedButton
    {
        public StringListSelectButton()
        {
            HasTriangles = false;
            Width = 35;
            Height = 16;
            CornerRadius = 5;
            HasTriangles = false;
        }

        [BackgroundDependencyLoader]
        private void load(OverlayColourProvider colourProvider)
        {
            BackgroundColour = colourProvider.Background3;
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            Content.CornerRadius = 3;
        }
        
        protected override SpriteText CreateText() => new OsuSpriteText
        {
            Depth = -1,
            Origin = Anchor.Centre,
            Anchor = Anchor.Centre,
            Font = OsuFont.GetFont(weight: FontWeight.Regular, size: 12),
        };
    }

    // An option that shows a list of checkboxes, which are encoded as a semicolon-separated string
    public class StringListOption : BaseOption<Bindable<string>>
    {
        
        public string[] Elements { get; set; }

        public bool ShowHeader = false;
        
        public StringListOption(string label, string[] elements, bool showHeader = true)
        {
            Label = label;
            Elements = elements;
            ShowHeader = showHeader;
        }
        
        record CheckboxInfo(string Element, BindableBool Bindable);

        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged = null)
        {
            var stringBindable = new Bindable<string>();
            
            var fillFlow = new FillFlowContainer()
            {
                Direction = FillDirection.Vertical,
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Spacing = new osuTK.Vector2(0, 0),
                Padding = new MarginPadding(8) { Right = 4 }
            };
            
            var container = new Container()
            {
                RelativeSizeAxes = Axes.X,
                AutoSizeAxes = Axes.Y,
                Children = new Drawable[]
                {
                    new FormControlBackground(),
                    fillFlow
                }
            };

            if (ShowHeader)
            {
                fillFlow.Add(new FormFieldCaption()
                {
                    Caption = Label,
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                    Margin = new MarginPadding() { Bottom = 4 }
                });
            }

            var smallButtonFlow = new FillFlowContainer()
            {
                Direction = FillDirection.Horizontal,
                AutoSizeAxes = Axes.Both,
                Spacing = new osuTK.Vector2(4, 0),
                Margin = new MarginPadding() { Bottom = 4 }
            };
            
            
            
            List<CheckboxInfo> checkboxInfos = new List<CheckboxInfo>();
            
            List<string> getSelectedElements()
            {
                var selectedElements = checkboxInfos.Where(c => c.Bindable.Value).Select(c => c.Element);
                return selectedElements.ToList();
            }
            
            void updateStringBindable()
            {
                stringBindable.Value = string.Join(";", getSelectedElements());
                onValueChanged?.Invoke();
            }
            
            void deselectAll()
            {
                foreach (var checkboxInfo in checkboxInfos)
                {
                    if (checkboxInfo.Bindable.Value)
                        checkboxInfo.Bindable.Value = false;
                }
            }
            
            void selectAll()
            {
                foreach (var checkboxInfo in checkboxInfos)
                {
                    if (!checkboxInfo.Bindable.Value)
                        checkboxInfo.Bindable.Value = true;
                }
            }
            
            stringBindable.BindValueChanged(v =>
            {
                if (v.NewValue == "All")
                {
                    selectAll();
                    return;
                }
                
                var newSelectedElements = v.NewValue.Split(';', StringSplitOptions.RemoveEmptyEntries);
                
                var currentSelectedElements = getSelectedElements();
                
                // if the new selected elements are the same as the current selected elements, do nothing
                if (newSelectedElements.SequenceEqual(currentSelectedElements))
                    return;

                foreach (var checkboxInfo in checkboxInfos)
                {
                    var shouldBeChecked = newSelectedElements.Contains(checkboxInfo.Element);
                    if (checkboxInfo.Bindable.Value != shouldBeChecked)
                        checkboxInfo.Bindable.Value = shouldBeChecked;
                }
            });
            
            smallButtonFlow.Add(new StringListSelectButton()
            {
         
                Text = "All",
                Action = () =>
                {
                    selectAll();
                }
            });
            
            smallButtonFlow.Add(new StringListSelectButton()
            {
               
                Text = "None",
                Action = () =>
                {
                    deselectAll();
                }
            });
            
            
            
            
            var elements = Elements.ToArray();
         
            foreach (var element in elements)
            {
                var checkboxBindable = new BindableBool();
                checkboxBindable.BindValueChanged(v =>
                {
                    updateStringBindable();
                });
                
                fillFlow.Add(new OsuCheckbox(true, 27)
                {
                    LabelText = element,
                    Current = new BindableBool()
                    {
                        BindTarget = checkboxBindable
                    },
                    Padding = new MarginPadding { Top = 2, Bottom = 2 }
                });
                
                checkboxInfos.Add(new CheckboxInfo(element, checkboxBindable));
            }
            
            fillFlow.Add(smallButtonFlow.With(d =>
            {
                d.Origin = Anchor.TopLeft;
                d.Anchor = Anchor.TopLeft;
                d.Margin = new MarginPadding() { Top = 4, Right = 4 };
            }));
            
            return (container, stringBindable);
        }
    }
    
    public class ColourOption : BaseOption<Bindable<string>>
    {
        public string DefaultValue { get; set; }
        
        public ColourOption(string label, string defaultValue)
        {
            Label = label;
            DefaultValue = defaultValue;
        }
        
        public override (Drawable, IBindable) CreateDrawableAndBindable(Action? onValueChanged)
        {
            var bindable = new Bindable<string>(DefaultValue);
            
            bindable.BindValueChanged(v => onValueChanged?.Invoke());

            var colorPicker = new FormColourInput()
            {
                Current = bindable,
                Caption = Label,
                HintText = "Click the coloured box to open a color picker.\nType 'Reset' to use the default color.",
            };
            
            return (colorPicker, bindable);
        }
    }
    
    
    
    public record CategoryInfo(Type TypeEnum, string TypeLabel);
    
    public static readonly Dictionary<CategoryType, Dictionary<Enum, List<IOption>>> CategoryOptions = new()
    {
        {
            CategoryType.UNANIMATED, new Dictionary<Enum, List<IOption>>
            {
                { UnanimatedAction.DefaultStageScene, [new EnumStringOption<StageSceneAction>("Stage")] },
                { UnanimatedAction.ShowBackgroundVideo, [] },
                { UnanimatedAction.DisableCountdown, [] },
                { UnanimatedAction.CustomCountdown, [new FloatOption("Lead In Time", 750, 0, 10000, 1), new FloatOption("Beat Length (60000/bpm)", 500, 0, 60000, 0.01f), new StringOption("Beats", "", CountdownBeatsText)]},
                { UnanimatedAction.DisableMouseMovement, [] },
                { UnanimatedAction.LegacyCameraUnits, [] },
            }
        },
        {
            CategoryType.Camera, new Dictionary<Enum, List<IOption>>
            {
                { CameraAction.Reset, [new IntCheckboxOption("Position Only?", 0)] },
                { CameraAction.CameraTarget, [new EnumStringOption<CameraPoint>("Camera Point")] },
                { CameraAction.ZoomOffset, [new FloatOption("Offset", 0, -10, 10), new IntCheckboxOption("Reversed?", 0)] },
                { CameraAction.ZoomTarget, [new FloatOption("Target", 0, -10, 10)] },
                { CameraAction.RotOffset, [new FloatOption("Degrees", 0, -720, 720), new IntCheckboxOption("Reversed?", 0)] },
                { CameraAction.RotTarget, [new FloatOption("Degrees", 0, -720, 720)] },
                { CameraAction.HorizontalOffset, [new FloatOption("Offset", 0, -10, 10), new IntCheckboxOption("Reversed?", 0)] },
                { CameraAction.HorizontalTarget, [new FloatOption("Target", 0, -10, 10)] },
                {
                    CameraAction.CustomCameraTarget,
                    [
                        new FloatOption("X", 0, -10, 10, 0.01f, new float[] { -5.5f, -3f, -1f, -1.0f, 0, 1.0f, 1f, 3f, 5.5f }),
                        new FloatOption("Y", 0, -10, 10, 0.01f, new float[] { 1f, 2f }),
                        new FloatOption("Z", 0, -10, 10, 0.01f, new float[] { -6f, -7f, -8.5f, -9f }),
                        new EnumStringOption<CustomModifier>("Modifier"),
                    ]
                },
                {
                  CameraAction.CustomCameraOffset,  
                    [
                        new FloatOption("X", 0, -10, 10),
                        new FloatOption("Y", 0, -10, 10),
                        new FloatOption("Z", 0, -10, 10),
                        new EnumStringOption<CustomModifier>("Modifier")
                    ]
                },
                {
                    CameraAction.CustomRotTarget,
                    [
                        new FloatOption("X", 0, -360, 360),
                        new FloatOption("Y", 0, -360, 360),
                        new FloatOption("Z", 0, -360, 360),
                        new EnumStringOption<CustomModifier>("Modifier")
                    ]
                },
                {
                    CameraAction.CustomRotOffset,
                    [
                        new FloatOption("X", 0, -360, 360),
                        new FloatOption("Y", 0, -360, 360),
                        new FloatOption("Z", 0, -360, 360),
                        new EnumStringOption<CustomModifier>("Modifier")
                    ]
                },
                { CameraAction.EaseTime, [new FloatOption("Time (ms)", 750, 0, 5000, 1f)] },
                {
                    CameraAction.EaseMode,
                    [
                        new EnumStringOption<CameraEasing>("Easing"),
                        new ConditionalOption(0, nameof(CameraEasing.CubicBezier),
                        [
                            new FloatOption("X1", 0.25f, 0, 2),
                            new FloatOption("Y1", 0.1f, 0, 2),
                            new FloatOption("X2", 0.25f, 0, 2),
                            new FloatOption("Y2", 1, 0, 2),
                            new DecorativeOption(() => new LinkDecoration("https://www.desmos.com/calculator/pqykqzqxp2", "Open desmos guide")),
                        ])
                    ]
                },
                { CameraAction.FOVTarget, [new FloatOption("Target (Degrees)", 60, 1, 180)] },
                { CameraAction.FOVOffset, [new FloatOption("Offset (Degrees)", 0, -180, 180), new IntCheckboxOption("Reversed?", 0)] }
            }
        },
        {
            CategoryType.Character, new Dictionary<Enum, List<IOption>>
            {
                { CharacterAction.Reset, [] },
                { CharacterAction.SetCharacter, [new StringOption("Character 1", "Beat", CharacterListText), new StringOption("Character 2", "Quaver", CharacterListText)] },
                { CharacterAction.ShowAssist, [new IntCheckboxOption("Enable?", 1)] },
                { CharacterAction.SetOpacity, [new FloatOption("Opacity", 1, 0, 1)] },
                { CharacterAction.SetBGOpacity, [new FloatOption("Opacity", 1, 0, 1), new StringListOption("Slots", BGOpacityElements)] }
            }
        },
        {
            CategoryType.Gameplay, new Dictionary<Enum, List<IOption>>
            {
                { GameplayAction.ScreenShake, [new IntCheckboxOption("Enable?", 1)] },
                { GameplayAction.ScreenRot, [new IntCheckboxOption("Enable?", 1)] },
                { GameplayAction.ScreenZoom, [new IntCheckboxOption("Enable?", 1)] },
                { GameplayAction.ScreenRotIntensity, [new FloatOption("Intensity", 1, -10, 10)] },
                { GameplayAction.ScreenShakeIntensity, [new FloatOption("Intensity", 1, -10, 10)] },
                { GameplayAction.ScreenZoomIntensity, [new FloatOption("Intensity", 1, -10, 10)] },
                { GameplayAction.NoteDebris, [new IntCheckboxOption("Fade Out?", 0), new FloatOption("Disappear Time (s)", 1f, 1, 5)] },
                { GameplayAction.NoteColours, [new StringListOption("Note Types", NoteColoursNoteTypes), new StringListOption("Lanes", NoteColoursLanes), new ColourOption("Hex Colour", "#ffffff")]},
                { GameplayAction.NoteInRangeColour, [new ColourOption("Hex Colour", "#ffffff")] }
            }
        },
        {
            CategoryType.UI, new Dictionary<Enum, List<IOption>>
            {
                { UIAction.ForceLockedUI, [new IntCheckboxOption("Enable?", 1)] },
                { UIAction.Show, [new StringListOption("Elements", ShowHideElements)] },
                { UIAction.Hide, [new StringListOption("Elements", ShowHideElements)] },
                { UIAction.SlideIn, [new StringListOption("Elements", SlideInOutElements)] },
                { UIAction.SlideOut, [new StringListOption("Elements", SlideInOutElements)] },
                { UIAction.Pulse, [new StringListOption("Elements", SlideInOutElements), new EnumStringOption<PulseMode>("Mode")] },
                { UIAction.PositionOffset, [
                    new FloatOption("X", 0, -10, 10), 
                    new FloatOption("Y", 0, -10, 10), 
                    new FloatOption("Z", 0, -10, 10)
                ] },
                { UIAction.RotationOffset, [
                    new FloatOption("X", 0, -360, 360),
                    new FloatOption("Y", 0, -360, 360),
                    new FloatOption("Z", 0, -360, 360),
                ] },
                { UIAction.BGDimming, [new FloatOption("Amount", 0, -1, 100, 1)] }
            }
        },
        {
            CategoryType.Visuals, new Dictionary<Enum, List<IOption>>
            {
                { VisualsAction.TimeAndWeather, [new EnumStringOption<WeatherOption>("Weather")] },
                { VisualsAction.CloudRotation, [new FloatOption("Degrees", 0, -720, 720)] }
            }
        },
        {
            CategoryType.Countdown, new Dictionary<Enum, List<IOption>>
            {
                { CountdownAction.Count, [new FloatOption("Number", 1, -1, 4, 1f )] },
                { CountdownAction.Tick, [] },
                { CountdownAction.Display, [new FloatOption("Number", 1, -1, 4, 1f )] },
                { CountdownAction.Text, [new StringOption("Message", "")] },
                { CountdownAction.Font, [new EnumStringOption<CountdownFontSelection>("Font")] },
                { CountdownAction.RotationOffset, [new FloatOption("Degrees", 0, -360, 360)] },
                { CountdownAction.RotationTarget, [new FloatOption("Degrees", 0, -360, 360)] }
            }
        },
        {
            CategoryType.BackgroundVideo, new Dictionary<Enum, List<IOption>>
            {
                { BackgroundVideoAction.Show, [] },
                { BackgroundVideoAction.Hide, [] },
                { BackgroundVideoAction.Lock, [new EnumStringOption<LockMode>("Lock Mode")] },
                { BackgroundVideoAction.AspectRatioMode, [new EnumStringOption<AspectRatioMode>("Aspect Ratio Mode")] }
            }
        }
        
    };

    public static readonly Dictionary<CategoryType, CategoryInfo> CategoryTypeInfo = new()
    {
        { CategoryType.Camera, new CategoryInfo(typeof(CameraAction), "Type") },
        { CategoryType.UNANIMATED, new CategoryInfo(typeof(UnanimatedAction), "Type") },
        { CategoryType.Character, new CategoryInfo(typeof(CharacterAction), "Type") },
        { CategoryType.Gameplay, new CategoryInfo(typeof(GameplayAction), "Type") },
        { CategoryType.StageScene, new CategoryInfo(typeof(StageSceneActionWithReset), "New Stage") },
        { CategoryType.UI, new CategoryInfo(typeof(UIAction), "Type") },
        { CategoryType.Visuals, new CategoryInfo(typeof(VisualsAction), "Type") },
        { CategoryType.Countdown, new CategoryInfo(typeof(CountdownAction), "Type") },
        { CategoryType.BackgroundVideo, new CategoryInfo(typeof(BackgroundVideoAction), "Type") }
    };
    
    
}