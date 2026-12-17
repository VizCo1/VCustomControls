# VCustomControls
Collection of UI Toolkit custom controls.

## Contents

- [Requirements](#requirements)
- [Conventions](#conventions)
- [Custom controls](#customcontrols)
  - [Slider2D](#slider2d)
  - [AnimatedSprite](#animatedsprite)
  - [DropdownCustom & EnumDropdownCustom](#dropdowncustom--enumdropdowncustom)
  - [GridListView](#gridlistview)
  - [RadialMenu](#radialmenu)
  - [RadialSlider](#radialslider)
  - [Rotator](#rotator)
  - [ScrollableLabel](#scrollablelabel)
  - [ScrollViewAnimated](#scrollviewanimated)
  - [ScrollViewInfinite](#scrollviewinfinite)
  - [Spinner](#spinner)
  - [Tooltip](#tooltip)
  - [VRegion](#vregion)
- [Input and events](#input-and-events)
  - [CustomEventPanel](#customeventpanel)
  - [Custom events](#custom-events)
  - [Custom manipulators](#custom-manipulators)
- [UserInterfaceGenerator](#userinterfacegenerator)
- [Changelog](CHANGELOG.md)

## Requirements

- Unity 6000.7.0f1. Other versions aren't guaranteed to work with every custom control.
- [DOTween](https://dotween.demigiant.com/): only required by [ScrollViewAnimated](#scrollviewanimated).

## Conventions

In each custom control below:

- Attributes marked *bindable* support [runtime data binding](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-data-binding).
- **Mandatory styles** must be present in your stylesheet for the control to work correctly.
- Controls with a `value` property are compatible with [ChangeEvent](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-events/reference/uie-change-events).

---

## Custom controls

### Slider2D

A slider that moves in two dimensions.

![Slider2D](ReadmeImages~/Slider2D.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `MinValue` | `Vector2` | Minimum value for `value`. |
| `MaxValue` | `Vector2` | Maximum value for `value`. |
| `value` | `Vector2` | The slider's value (*bindable*). |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VSlider2DClass` | `slider2d` | The slider. |
| `VDraggerClass` | `slider2d-dragger-element` | The dragger element. |

**Public methods**

- `void SetValueWithoutNotify(Vector2 newValue)`: Sets the value without triggering events.

**Mandatory styles**

```css
.slider2d-dragger-element {
    position: absolute;
}
```

### AnimatedSprite

Plays a sprite animation. The assets in the sample come from the [Nuclear Leak character asset pack](https://dani-maccari.itch.io/nuclear-leak-character-asset-pack).

![AnimatedSprite](ReadmeImages~/AnimatedSprite.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `value` | `bool` | `true` while the animation is playing (*bindable*). |
| `FrameRate` | `int` | Frame rate of the animation. |
| `Loops` | `int` | Number of loops. Use `-1` for unlimited loops. |
| `SpriteAnimation` | `VSpriteAnimation` | Collection of sprites used for the animation. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VAnimatedSpriteClass` | `animated-sprite` | The animated sprite. |

**Public methods**

- `void ResetAnimationIndex(int newAnimationIndex = 0)`: Resets the animation to the given index.
- `void ResetLoops()`: Sets the completed loops to 0.
- `void SetValueWithoutNotify(bool newValue)`: Sets the value without triggering events.

### DropdownCustom & EnumDropdownCustom

Dropdowns whose list can be styled easily.

![DropdownCustom](ReadmeImages~/DropdownCustom.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `ClassToAdd` | `string` | Class added to the root of the dropdown's list. |
| `ScrollClassToAdd` | `string` | Class added to the ScrollView of the dropdown's list. |

### GridListView

A ListView with multiple columns.

![GridListView](ReadmeImages~/GridListView.webp)

**UXML attributes**

The attributes mirror those of [ListView](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/listview).

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VGridListViewClass` | `grid-list-view` | The grid list view. |
| `VGridRowClass` | `grid-row` | Each grid row. |
| `VLastGridRowClass` | `grid-row-last` | The last grid row. |

**Public methods**

- `void BindToGrid(int[,] grid)`: Binds the data to the grid.

**Mandatory styles**

```css
.grid-row {
    flex-direction: row;
    flex-grow: 1;
}
```

### RadialMenu

A radial menu, also compatible with keyboard and gamepad input.

![RadialMenu](ReadmeImages~/RadialMenu.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `value` | `int` | Index of the selected segment (*bindable*). |
| `Slots` | `int` | Number of segments. |
| `SlotImagePosition` | `float` | Distance from the center to the images. |
| `AngleOffset` | `float` | Offsets the angle to achieve a different look. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VRadialMenuClass` | `radial-menu` | The radial menu. |
| `VRadialMenuSubmittedClass` | `radial-menu-submitted` | The radial menu during the [NavigationSubmitEvent](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/navigationsubmitevent). |
| `VImageSlotClass` | `image-slot` | Every image slot. |
| `VImageSlotPosClass` | `image-slot-pos-` | Each image slot, with its index appended (for example `image-slot-pos-0`, `image-slot-pos-1`). |

**Custom styles**

| Variable | Description |
| --- | --- |
| `--radial-background-color` | Background color. |
| `--radial-border-color` | Border color. |
| `--radial-segment-color` | Selected segment color. |
| `--radial-border-width` | Border width. |

**Public methods**

- `void SetValueWithoutNotify(int newValue)`: Sets the value without triggering events.

**Mandatory styles**

```css
.image-slot {
    position: absolute;
}
```

### RadialSlider

A radial slider, also compatible with gamepad input.

![RadialSlider](ReadmeImages~/RadialSlider.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `IsLoopable` | `bool` | Whether the slider wraps around instead of clamping at min/max. |
| `IsInteractive` | `bool` | Whether the user can interact with the slider. |
| `MinValue` | `float` | Minimum value for `value`. |
| `MaxValue` | `float` | Maximum value for `value`. |
| `value` | `float` | The slider's value (*bindable*). |
| `StartingAngle` | `float` | Angle, in degrees, where the slider's range begins. |
| `EndingAngle` | `float` | Angle, in degrees, where the slider's range ends. |
| `CenterOffset` | `Vector2` | Offsets the position of the radial slider. |
| `BackgroundLineCap` | `LineCap` | Line cap used for the background. |
| `FillLineCap` | `LineCap` | Line cap used for the fill. |
| `DraggerLineCap` | `LineCap` | Line cap used for the dragger. |
| `DraggerOffset1` | `float` | Distance from one side of the dragger to the center of the background. |
| `DraggerOffset2` | `float` | Distance from the other side of the dragger to the center of the background. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VRadialSliderClass` | `radial-slider` | The radial slider. |

**Custom styles**

| Variable | Description |
| --- | --- |
| `--radial-background-color` | Background color. |
| `--radial-fill-color` | Fill color. |
| `--radial-dragger-color` | Dragger color. |
| `--radial-background-width` | Background width. |
| `--radial-fill-width` | Fill width. |
| `--radial-dragger-width` | Dragger width. |

**Public methods**

- `void SetValueWithoutNotify(float newValue)`: Sets the value without triggering events.

### Rotator

Changes a label's value from a set of options.

![Rotator](ReadmeImages~/Rotator.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `value` | `int` | Index of the chosen option (*bindable*). |
| `HasButtons` | `bool` | Whether the rotator has buttons. |
| `AreButtonsLoopable` | `bool` | Whether the options wrap around. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VRotatorClass` | `rotator` | The rotator. |

**Public methods**

- `string GetCurrentOption()`: Returns the chosen option's text.

### ScrollableLabel

Scrolls a label when it does not fit in its container.

![ScrollableLabel](ReadmeImages~/ScrollableLabel.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `Text` | `string` | The label's text. |
| `ScrollSpeed` | `float` | Distance the text moves every `ScrollRate` ms. |
| `ScrollRate` | `long` | Time, in ms, between text movements. |
| `IsLoopable` | `bool` | Whether the text moves continuously to the left. |
| `IsAutomatic` | `bool` | Whether the text moves automatically and the user can't interact with it. |
| `MsBetweenScrollsWhenAutomatic` | `long` | Waiting time, in ms, between the back and forward movements. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VScrollableLabelClass` | `scrollable-label` | The scrollable label. |
| `VScrollableLabelContainerClass` | `scrollable-label-container` | The label's container. |

**Mandatory styles**

```css
.scrollable-label-container {
    overflow: hidden;
}

.scrollable-label {
    position: absolute;
    margin: 0;
    padding: 0;
}
```

### ScrollViewAnimated

A ScrollView that scrolls smoothly to its children.

> [!IMPORTANT]
> This control requires [DOTween](https://dotween.demigiant.com/).

![ScrollViewAnimated](ReadmeImages~/ScrollViewAnimated.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `StopAnimationWhenScrolling` | `bool` | Whether the user can stop the animated scroll by scrolling. |
| `MinDistanceForMaxDuration` | `float` | Minimum distance needed for the max duration. Shorter distances get a proportionally shorter duration. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VScrollViewAnimatedClass` | `scroll-view-animated` | The scroll view. |
| `VScrollViewAnimatedTargetClass` | `scroll-view-animated-target` | The target element during the animated scroll. |

**Public methods**

```csharp
public void AnimatedScrollTo(
    VisualElement element,
    float maxDuration,
    VAnimatedScrollType animatedScrollType = VAnimatedScrollType.Default,
    Ease ease = Ease.Linear)
```

- `AnimatedScrollTo`: Smoothly scrolls to the given element.

### ScrollViewInfinite

A ScrollView that scrolls infinitely.

> [!NOTE]
> It does not behave properly with too few elements: the content must be larger than the viewport.

![ScrollViewInfinite](ReadmeImages~/ScrollViewInfinite.webp)

The mode must be set to `Vertical` or `Horizontal`.

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VScrollViewInfiniteClass` | `scroll-view-infinite` | The scroll view. |
| `VScrollViewInfiniteItemClass` | `scroll-view-infinite-item` | Each item in the scroll view. |

**Mandatory styles**

```css
.scroll-view-infinite-item {
    position: absolute;
}
```

### Spinner

An element that rotates itself.

![Spinner](ReadmeImages~/Spinner.webp)

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `value` | `bool` | Whether the spinner is rotating (*bindable*). |
| `Speed` | `float` | Degrees the spinner rotates every `RotationRate` ms. |
| `RotationRate` | `long` | Time, in ms, between rotation changes. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VSpinnerClass` | `spinner` | The spinner. |

**Public methods**

- `void SetValueWithoutNotify(bool newValue)`: Sets the value without triggering events.
- `void ResetRotation()`: Resets the rotation angle to 0.

### Tooltip

Adds runtime tooltips.

![Tooltip](ReadmeImages~/Tooltip.webp)

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VTooltipClass` | `tooltip` | The tooltip. |

**Custom styles**

| Variable | Description |
| --- | --- |
| `--fade-duration-ms` | Fade duration. |
| `--tooltip-delay-ms` | Delay before the fade starts. |
| `--offset` | Distance between the tooltip and its target. |

**Public methods**

- `void Show(VisualElement target, VTooltipPosition tooltipPosition, bool canHaveFadeDelay = true)`: Shows the tooltip.
- `void Hide()`: Hides the tooltip.
- `bool TryHide()`: Tries to hide the tooltip.

#### VTooltipManager

Handles the logic that makes tooltips global (one per panel and class).

```csharp
public static bool TryGetTooltip(this IPanel panel, string tooltipClass, out VTooltip tooltip);
public static bool TryRegisterTooltip(this IPanel panel, string tooltipClass, out VTooltip tooltip);
public static bool TryUnregisterTooltip(this IPanel panel, string tooltipClass);
```

- `TryGetTooltip`: Tries to get the tooltip with class `tooltipClass` in `panel`.
- `TryRegisterTooltip`: Tries to register a tooltip with class `tooltipClass` in `panel`.
- `TryUnregisterTooltip`: Tries to unregister the tooltip with class `tooltipClass` in `panel`.

### VRegion

Divides a menu into regions. Each region loads another view (a prefab with a `PanelRenderer`) at runtime and places its UI inside the region, so a menu can be built from independent views.

![VRegion](ReadmeImages~/Region.webp)

> [!NOTE]
> Regions only work in Play mode. In the Editor and in preview contexts the region stays empty.

**How it works**

1. When the `VRegion` attaches to a panel, it waits one frame and then asks `VRegionManager` to add the view.
2. `VRegionManager` instantiates the prefab as a child of the parent view's GameObject.
3. When the new view's UI loads, its root element is added to the region.
4. A [`VRegionInitializeEvent`](#vregioninitializeevent) is sent to the region so the parent view can pass data to the new view.
5. When the `VRegion` detaches from the panel, the instantiated view is destroyed.

**Requirements**

- The prefab must have a `PanelRenderer` component.
- Call `VRegionManager.Init` with the `PanelRenderer`s that are active at startup, so a region can find its parent view.
- Each view can be active only once. Two regions can't show the same view at the same time, because views are tracked by their `VisualTreeAsset`.

**UXML attributes**

| Attribute | Type | Description |
| --- | --- | --- |
| `VisualTreeAssetPrefab` | `GameObject` | Prefab of the view to show in the region. If it is not set, the region stays empty. |

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VRegionClass` | `region` | The region. |

**Mandatory styles**

```css
.region {
    flex-grow: 1;
}

.region > * {
    flex-grow: 1;
}
```

#### VRegionInitializeEvent

Sent to the `VRegion` once its view has loaded. `ViewGameObject` is the instantiated view's GameObject, so you can get a component from it and pass it data.

```csharp
Elements.VRegionVertical.RegisterCallbackOnce<VRegionInitializeEvent>(evt =>
{
    var vertical = evt.ViewGameObject.GetComponent<ScrollInfiniteVertical>();
    vertical.InitializeData(viewData);
});
```

| Property | Type | Description |
| --- | --- | --- |
| `ViewGameObject` | `GameObject` | The GameObject of the view created for the region. |

#### VRegionManager

Static class that tracks the active views and creates and destroys the views of the regions.

```csharp
public static void Init(PanelRenderer[] startingPanelRenderers);
public static void AddView(PanelRenderer panelRenderer);
public static void RemoveView(PanelRenderer panelRenderer);
public static void AddRegionView(GameObject viewPrefab, VisualElement uxmlContainer);
public static void RemoveRegionView(GameObject prefab);
```

- `Init`: Clears the manager and registers the views that are active at startup. Call it once, before any region attaches.
- `AddView` / `RemoveView`: Registers or unregisters a view that wasn't created by a region (for example a view you instantiated yourself). Throws if the view is already registered or not found.
- `AddRegionView` / `RemoveRegionView`: Used internally by `VRegion` to create and destroy a region's view. You normally don't call them directly.

---

## Input and events

### CustomEventPanel

Sends custom events after an input.

**USS classes**

| Constant | Class | Applied to |
| --- | --- | --- |
| `VCustomEventPanelClass` | `custom-event-panel` | The custom event panel. |

#### VCustomEventManager

Handles the logic that makes the `VInputActionUI` global (one per panel).

```csharp
public static bool TryGetInputActionUI(this IPanel panel, out VInputActionUI inputAction);
public static bool TryRegisterInputActionUI(this IPanel panel, out VInputActionUI inputAction);
public static bool TryUnregisterInputActionUI(this IPanel panel);
```

- `TryGetInputActionUI`: Tries to get the `VInputActionUI` in `panel`.
- `TryRegisterInputActionUI`: Tries to register a `VInputActionUI` in `panel`.
- `TryUnregisterInputActionUI`: Tries to unregister the `VInputActionUI` in `panel`.

### Custom events

Input-related events. See the `VInputActionUI` Input Action Asset.

| Event | Description |
| --- | --- |
| `VAimEvent` | Gets the direction of the right joystick. |
| `VNavigationPostCancelEvent` | Fires on release of the Cancel button. |
| `VNavigationPostSubmitEvent` | Fires on release of the Submit button. |

### Custom manipulators

| Manipulator | Description |
| --- | --- |
| `VExtendedClickable` | Gives access to [PointerDownEvent](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/uielements/pointerdownevent) while maintaining the `:active` pseudo-state. |
| `VTooltipManipulator` | Associates a tooltip with a UI element. |

---

## UserInterfaceGenerator

A source generator that creates a **data bag** class for each UXML file. A data bag gives you typed properties for every element marked with a `_` prefix, so you don't need to call `Q<T>("name")` or keep element-name strings in your code. It works for both Editor and runtime UI.

### How it works

1. In your UXML, prefix the `name` of every element you want to access with `_`.
2. The generator reads copies of your UXML files (see [Regenerating the data bags](#regenerating-the-data-bags)) and generates a `<UxmlName>Elements` class for each one.
3. Create the class with the UXML's root element and its `VisualTreeAsset`. Each marked element is exposed as a property named after the element, without the `_`.

For example, given this UXML:

```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements">
    <ui:Button name="_PlayButton" text="Play" />
    <ui:Instance template="Header" name="_Header" />
</ui:UXML>
```

For a UXML file called `MainMenu`, the generator produces roughly:

```csharp
namespace UserInterfaceGenerator.Runtime
{
    public class MainMenuElements
    {
        public Button PlayButton { get; private set; }
        public HeaderElements Header { get; private set; }

        public MainMenuElements(VisualElement rootElement, VisualTreeAsset visualTreeAssetSource) { ... }
    }
}
```

Then use it like this:

```csharp
var elements = new MainMenuElements(rootElement, visualTreeAsset);
elements.PlayButton.clicked += OnPlay;
elements.Header.BackButton.clicked += OnBack;   // nested data bag
```

In the samples, `BaseView<TElements>` creates the data bag for you and exposes it as `Elements`.

### Setup

Data bags are generated only inside two assemblies, `UserInterfaceGenerator.Runtime` and `UserInterfaceGenerator.Editor`:

- Empty the SourceGenerationFiles folder from the package, it's used for the sample
- Create these assemblies in your project.
- Both assemblies must reference the assemblies that define the controls your UXML uses (for example, this package's controls). Otherwise the generated code won't compile.

### Regenerating the data bags

The generator doesn't read your `.uxml` files directly. It reads copies named `<UxmlName>.UserInterfaceGenerator.additionalfile`. Each time you change a UXML, regenerate them with the editor window, which you open from **Tools > UI Generator**.

| Setting | Description |
| --- | --- |
| **Generated files folder** | Folder where the `.additionalfile` copies are written. Required. |
| **Generation type** | **Multiple files** copies every UXML under `Assets`. **One file** copies only the UXML chosen below. |
| **File to generate** | The UXML to copy. Only shown for **One file**. |

Click **Generate files** (or **Generate file**). The window copies the UXML files and imports them. Unity then recompiles, which regenerates the `<UxmlName>Elements` classes, and the Console logs `Elements classes have been generated.`

- Files whose content hasn't changed are skipped.
- The window remembers its settings per project, in `UserInterfaceGenerator/UserInterfaceGeneratorEditorWindow.foo` in the project folder.

> [!WARNING]
> **Multiple files** mode deletes every `.additionalfile` in the generated files folder that doesn't match a UXML under `Assets`. Use a folder dedicated to generated files.

> [!NOTE]
> The copy is named after the UXML's file name only. Two UXML files with the same name in different folders overwrite each other's copy, so keep UXML file names unique.

### Rules

- **Editor or runtime:** a UXML file containing `editor-extension-mode="True"` generates its class in the `UserInterfaceGenerator.Editor` namespace. Any other UXML generates it in `UserInterfaceGenerator.Runtime`.
- **Class name:** the UXML file's name plus `Elements`.
- **Nested templates:** if the element is a template instance (`<ui:Instance template="Header" ... />`), the property has the type `HeaderElements` and the data bag generated for that template's UXML.
- **Scope:** elements are looked up only in this UXML, not in nested templates, so the same `_name` can be reused in different UXML files without conflicts.
