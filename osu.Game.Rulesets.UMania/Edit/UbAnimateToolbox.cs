using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Numerics;
using System.Reflection;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.ObjectExtensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Logging;
using osu.Game.Audio;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Rulesets.Edit;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.UMania.Edit.Blueprints;
using osu.Game.Rulesets.UMania.Objects;
using osu.Game.Screens.Edit;
using osuTK;
using Vector2 = osuTK.Vector2;

namespace osu.Game.Rulesets.UMania.Edit;

public partial class UbAnimateToolbox : EditorToolboxGroup
{
    private const float slider_spacing = 5;
    

    private readonly OsuSpriteText markerHintText;

    private readonly Bindable<CategoryType> eventCategorySlider = new Bindable<CategoryType>(CategoryType.Camera);
    private readonly BindableInt eventTypeSlider = new BindableInt(0);
    
    private UbAnimateToolboxData.BaseOption<BindableInt> currentOption;
    
    // General list of all bindables from all options
    private readonly List<IBindable> bindables = new List<IBindable>();
    // list of "conditional groups" that contains a target, a target value it should have, and a list of options that should be shown if the target has the target value
    private readonly List<(IBindable Target, object TargetValue, (Drawable Drawable, IBindable Bindable)[] Options)> conditionalGroups = new();
        
    private FormEnumDropdown<CategoryType> categoryDropdown = null!;
    private Drawable typeDropdown = null!;
    
    private Container typeContainer = null!;
    private FillFlowContainer parameterContainer = null!;

    private readonly BindableBool active = new BindableBool(false);
    private UbNoteBuilder noteBuilder = new UbNoteBuilder(new HitObject());

    public UbAnimateToolbox()
        : base("UNANIMATED")
    {
        RelativeSizeAxes = Axes.X;
        AutoSizeAxes = Axes.Y;
        
        currentOption = createEnumIntOption("Type", typeof(CameraAction)) as UbAnimateToolboxData.BaseOption<BindableInt> ?? throw new InvalidOperationException("Failed to create current option.");

        var (currentOptionDrawable, currentOptionBindable) = currentOption.CreateDrawableAndBindable();
        currentOptionBindable.BindTo(eventTypeSlider);
        
        // Hide toolbox when not active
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
                    categoryDropdown = createDropdown<CategoryType>("Category", eventCategorySlider).With(d => d.Margin = new MarginPadding { Bottom = 4}),
                    
                    typeContainer = new Container
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Child = currentOptionDrawable
                    },
                    
                    parameterContainer = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, slider_spacing),
                        Children = new Drawable[]
                        {
                            
                        }
                    },
                    
                    // Only shown if current a NumberOption is present that has markers defined
                    markerHintText = new OsuSpriteText()
                    {
                        AllowMultiline = true,
                        RelativeSizeAxes = Axes.X,
                        Text = "Tip: Markers indicate values that are also used by the game.",
                        Font = OsuFont.Default.With(size: 12, weight: FontWeight.Regular),
                        Colour = Colour4.Yellow,
                        Margin = new MarginPadding { Top = 4 },

                    }
                }
            }
        };

        markerHintText.Alpha = 0;

        // Bind category/type changes to parameter refresh
        eventCategorySlider.BindValueChanged(_ => refreshCategory(), true);

        eventTypeSlider.BindValueChanged(_ => refreshParameters(), true);
    }

    private void writeEventData()
    {
        Logger.Log("Parameters: " + string.Join(", ", bindables.Select(b => $"{b.GetType().Name}: {b.GetType().GetProperty("Value")?.GetValue(b)}")));
        
        if (!noteBuilder.HasHitObject)
        {
            Logger.Log("[UNANIMATED] No hit object selected to write data to.");
            return;
        }
        
        // Convert eventTypeSlider to a string according to the enum type of the current category
        var category = eventCategorySlider.Value;
        if (!Enum.IsDefined(typeof(CategoryType), category))
            return;
        
        var targetEnum = UbAnimateToolboxData.CategoryTypeInfo[category].TypeEnum;
        Enum eventType = (Enum)Enum.ToObject(targetEnum, eventTypeSlider.Value);
        
        var eventTypeString = eventType.ToString();
        
        // Store category, type, and parameters as a string concatenated with |
        var encoded = $"{eventCategorySlider.Value}|{eventTypeString}";

        // Filter bindables if they belong to a conditional group and the condition is not emt
        var parameterValues = new List<string>();
        foreach (var bindable in bindables)
        {
            var includeBindable = true;
            foreach (var group in conditionalGroups)
            {
                var belongsToGroup = group.Options.Any(option => ReferenceEquals(option.Bindable, bindable));
                var conditionMet = Equals(getIBindableValue(group.Target), group.TargetValue);

                if (belongsToGroup && !conditionMet)
                {
                    includeBindable = false;
                    break;
                }
            }

            if (includeBindable)
                parameterValues.Add(getIBindableValue(bindable)?.ToString() ?? "");
        }

        if (parameterValues.Count > 0)
            encoded += $"|{string.Join("|", parameterValues)}";
        
        noteBuilder.SetFileHitSampleData(encoded);
    }


    [BackgroundDependencyLoader]
    private void load(EditorBeatmap beatmap, OsuColour colour, OsuConfigManager config)
    {
        markerHintText.Colour = colour.YellowLight;
        
        this.beatmap = beatmap;
        this.config = config;
        beatmap.SelectedHitObjects.CollectionChanged += selectedCollectionChanged;
        updateActiveState();
    }

    protected override void Dispose(bool isDisposing)
    {
        beatmap.SelectedHitObjects.CollectionChanged -= selectedCollectionChanged;
        
        base.Dispose(isDisposing);
    }

    private void selectedCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        updateActiveState();
    }

    private void refreshCategory()
    {
        var category = eventCategorySlider.Value;
        if (!Enum.IsDefined(typeof(CategoryType), category))
            return;
        
        typeContainer.Clear();
        
        // Get the enum type for the selected category
        var targetEnum = UbAnimateToolboxData.CategoryTypeInfo[category].TypeEnum;
        
        // Create a new option for the selected category
        var label = UbAnimateToolboxData.CategoryTypeInfo[category].TypeLabel;
        
        currentOption = createEnumIntOption(label, targetEnum) as UbAnimateToolboxData.BaseOption<BindableInt> ?? throw new InvalidOperationException("Failed to create current option.");
        
        var (currentOptionDrawable, currentOptionBindable) = currentOption.CreateDrawableAndBindable();
        currentOptionBindable.BindTo(eventTypeSlider);
        
        typeContainer.Add(currentOptionDrawable);

        eventTypeSlider.Value = 0; // Reset eventType, triggers refreshParameters as well
        
        refreshParameters();
    }
    
    // because things would have been too easy if we could just use bindable.Value directly
    private object? getIBindableValue(IBindable bindable)
    {
        var valueProperty = bindable.GetType().GetProperty("Value");
        return valueProperty?.GetValue(bindable);
    }

    private void refreshParameters(object[]? parameters = null)
    {
        parameterContainer.Clear();
        bindables.Clear();
        conditionalGroups.Clear();
        
        markerHintText.Alpha = 0;

        var category = eventCategorySlider.Value;
        if (!Enum.IsDefined(typeof(CategoryType), category))
            return;

        // Get the enum type for the selected category
        var targetEnum = UbAnimateToolboxData.CategoryTypeInfo[category].TypeEnum;
        
        Enum eventType = (Enum)Enum.ToObject(targetEnum, eventTypeSlider.Value);
        
        (Drawable Drawable, IBindable Bindable) addBaseOption(UbAnimateToolboxData.BaseOption option, object? parameterValue)
        {
            var (drawable, bindable) = option.CreateDrawableAndBindable(() =>
            {
                updateConditionalGroups();
                writeEventData();
            });

            parameterContainer.Add(drawable);
            bindables.Add(bindable);

            if (parameterValue != null)
            {
                var valueProperty = bindable.GetType().GetProperty("Value");
                if (valueProperty != null)
                {
                    // Check if the parameter is of the correct type before setting it
                    var parameterType = parameterValue.GetType();
                    if (valueProperty.PropertyType.IsAssignableFrom(parameterType))
                    {
                        valueProperty.SetValue(bindable, parameterValue);
                    }
                    else
                    {
                        Logger.Log(
                            $"[UNANIMATED] Parameter type mismatch for category {category} and event type {eventType}. Expected: {valueProperty.PropertyType.Name}, Got: {parameterType.Name}");
                    }
                }
            }

            return (drawable, bindable);
        }
        
        if (UbAnimateToolboxData.CategoryOptions.TryGetValue(category, out var typeOptions) && typeOptions.TryGetValue(eventType, out var options))
        {
            var hasIntOption = false;
            var parameterIndex = 0;
            
            // Options loop
            foreach (var option in options)
            {
                if (option is UbAnimateToolboxData.FloatOption intOption)
                {
                    if (intOption.Markers != null)
                    {
                        markerHintText.Alpha = 1;
                    }

                    hasIntOption = true;
                }
                
                if (option is UbAnimateToolboxData.BaseOption baseOption)
                {
                    var parameterValue = parameters != null && parameterIndex < parameters.Length ? parameters[parameterIndex] : null;
                    addBaseOption(baseOption, parameterValue);
                    parameterIndex++;
                } else if (option is UbAnimateToolboxData.ConditionalOption conditionalOption)
                {
                    var targetIndex = conditionalOption.TargetIndex;
                    
                    if (targetIndex < 0 || targetIndex >= bindables.Count)
                    {
                        Logger.Log($"[UNANIMATED] Invalid target index {targetIndex} for conditional option.");
                        continue;
                    }
                    
                    var targetBindable = bindables[targetIndex];
                    var conditionMet = Equals(getIBindableValue(targetBindable), conditionalOption.TargetValue);
                    var conditionalChildOptions = new List<(Drawable Drawable, IBindable Bindable)>();

                    foreach (var childOption in conditionalOption.Options)
                    {
                        // Basically reimplementing the outer if statement...
                        if (childOption is UbAnimateToolboxData.DecorativeOption decorativeChildOption)
                        {
                            var decorativeDrawable = decorativeChildOption.CreateDrawable();
                            parameterContainer.Add(decorativeDrawable);
                            conditionalChildOptions.Add((decorativeDrawable, new Bindable<object>())); // dummy bindable because me stupid
                            continue;
                        }
                        
                        if (childOption is not UbAnimateToolboxData.BaseOption baseChildOption)
                        {
                            Logger.Log($"[UNANIMATED] Invalid child option type {childOption.GetType().Name} for conditional option.");
                            continue;
                        }
                        
                        var parameterValue = conditionMet && parameters != null && parameterIndex < parameters.Length
                            ? parameters[parameterIndex]
                            : null;
                        var conditionalOptionPair = addBaseOption(baseChildOption, parameterValue);
                        conditionalChildOptions.Add(conditionalOptionPair);
                        // note: only increment parameterIndex if the condition is met, otherwise it skips this parameter
                        // (for example if there are other options after this conditional option)
                        if (conditionMet)
                            parameterIndex++;
                    }

                    conditionalGroups.Add((targetBindable, conditionalOption.TargetValue, conditionalChildOptions.ToArray()));

                } else if (option is UbAnimateToolboxData.DecorativeOption decorativeOption)
                {
                    parameterContainer.Add(decorativeOption.CreateDrawable());
                }
            }

            // Disable number limits option
            if (hasIntOption)
            {
                FormCheckBox checkbox;
                
                parameterContainer.Add(checkbox = new FormCheckBox()
                {
                    Margin = new MarginPadding() { Top = 3 },
                    Current = UbAnimateToolboxData.FloatOption.UseTextBox,
                    Caption = "Disable number limits"
                });
                
                if (config != null)
                {
                    var configBindable = config.GetBindable<bool>(OsuSetting.EditorUnanimatedNoLimit);
                    checkbox.Current = configBindable;
                    UbAnimateToolboxData.FloatOption.UseTextBox.Value = configBindable.Value;
                    
                    configBindable.BindValueChanged(v =>
                    {
                        UbAnimateToolboxData.FloatOption.UseTextBox.Value = v.NewValue;
                    });
                }
            }

            
            // Hold duration input field
            var hitObject = noteBuilder.GetHitObject();
            if (hitObject is IHasDuration durationNote)
            {
                var duration = durationNote.Duration;
                
                var boxBindable = new Bindable<string>(duration.ToString());
             
                var numberBox = new FormNumberBox(allowDecimals: true)
                {
                    Caption = "Hold Duration",
                    Current = boxBindable
                };
                
                parameterContainer.Add(numberBox);
                
                boxBindable.BindValueChanged(v =>
                {
                    if (double.TryParse(v.NewValue, out double newDuration))
                    {
                        durationNote.Duration = newDuration;
                        beatmap.Update(hitObject);
                    }
                }, true);
            }
        }
        
        updateConditionalGroups();
        writeEventData();
    }

    private void updateConditionalGroups()
    {
        foreach (var (target, value, options) in conditionalGroups)
        {
            var alpha = Equals(getIBindableValue(target), value) ? 1 : 0;
            foreach (var (drawable, _) in options)
                drawable.Alpha = alpha;
        }
    }

    private OsuConfigManager config = null!;
   

    private EditorBeatmap beatmap = null!;

    private void updateActiveState()
    {
        var selected = beatmap.SelectedHitObjects.OfType<ManiaHitObject>().ToList();
       
        if (active.Value)
        {
            GetContainingFocusManager()?.ChangeFocus(null);
            writeEventData();
        }

        if (selected.Count == 1 && (selected[0].Column == 1 || selected[0].Column == 0))
        {
            noteBuilder.ChangeHitObject(selected[0]);

            var icon = noteBuilder.InferObjectTypeIcon();
            if (icon == UbIconType.Animated || icon == UbIconType.AnimatedHold)
            {
                // Good, we can edit this sample
                active.Value = true;
                
                bindToSample(selected[0]);
                return;
            } 
            
            // Not a valid note
            active.Value = false;
            noteBuilder.ChangeHitObject(null);
        }
        else
        {
            active.Value = false;
            noteBuilder.ChangeHitObject(null);
        }
    }

    private void bindToSample(ManiaHitObject hitObject)
    {
        var existingData = noteBuilder.GetFileHitSampleData();
        if (!string.IsNullOrEmpty(existingData)) 
        {
            var parts = existingData.Split('|');
            if (parts.Length >= 2)
            {
                if (Enum.TryParse(parts[0], out CategoryType category))
                {
                    eventCategorySlider.Value = category;
                }
                
                // eventType is a string that needs to be parsed into the correct enum type based on the selected category
                Type enumType = UbAnimateToolboxData.CategoryTypeInfo[eventCategorySlider.Value].TypeEnum;

                if (Enum.TryParse(enumType, parts[1], out object? eventType) && eventType != null)
                {
                    eventTypeSlider.Value = Convert.ToInt32(eventType);
                }
                else
                {
                    eventTypeSlider.Value = 0;
                }

                // Pass the remaining parts as parameters to refreshParameters
                var parameters = parts.Skip(2).ToArray();
                
                // Parse some params as numbers if possible
                var parsedParameters = parameters.Select(p => float.TryParse(p, out float floatValue) ? (object)floatValue : p).ToArray();
                
                refreshParameters(parsedParameters);
            }
        }
        else
        {
            // No existing data, reset to defaults
            eventCategorySlider.Value = CategoryType.Camera;
            eventTypeSlider.Value = 0;
            refreshParameters();
        }
    }

    private static ExpandableSlider<int> createSlider(string label, BindableInt bindable)
    {
        return new ExpandableSlider<int>
        {
            Current = bindable,
            KeyboardStep = 1,
            ExpandedLabelText = label,
        };
    }
    
    private static FormEnumDropdown<T> createDropdown<T>(string label, Bindable<T> bindable) where T : struct, Enum
    {
        return new FormEnumDropdown<T>
        {
            Current = bindable,
            Caption = label,
        };
    }
    
    // yay, Reflection!
    private static object createEnumIntOption(string label, Type enumType)
    {
        Type optionType = typeof(UbAnimateToolboxData.EnumIntOption<>).MakeGenericType(enumType);

        ConstructorInfo? constructor = optionType.GetConstructor(new[] { typeof(string) });
        
        if (constructor == null)
            throw new InvalidOperationException($"No constructor found for {optionType.FullName} with a single string parameter.");

        return constructor.Invoke(new object[] { label });
    }
    
    private static object createEnumStringOption(string label, Type enumType)
    {
        Type optionType = typeof(UbAnimateToolboxData.EnumStringOption<>).MakeGenericType(enumType);

        ConstructorInfo? constructor = optionType.GetConstructor(new[] { typeof(string) });
        
        if (constructor == null)
            throw new InvalidOperationException($"No constructor found for {optionType.FullName} with a single string parameter.");

        return constructor.Invoke(new object[] { label });
    }
}