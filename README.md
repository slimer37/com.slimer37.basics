# Slimer37's Game Basics

This package provides some essential menus and systems I reuse across my games.

| Namespace | Description |
| --- | --- |
| Slimer37.Pausing | Displays a pause screen. Includes API to automatically add custom buttons. |
| Slimer37.LoadingScreen | Displays a loading screen for custom loading operations. Comes with shortcuts for scene loading (including for Addressable scenes). |
| Slimer37.Settings | Written on top of PlayerPrefs to make a simple in-game settings menu |
| Slimer37.UI | Utility UI classes (PanelConsumer, PersistentMenuUtility) |

These menus come with default looks that can be replaced in configuration ScriptableObjects stored at `Resources/Slimer37/` by default.
If deleted, they can be regenerated using `Assets > Slimer37 > Recreate Settings Objects`. They are also regenerated on compile if not found with `InitializeOnLoadMethod`.

You can move the settings objects around as long as they remain in a `Resources` folder under the `Slimer37` subdirectory.

This package also comes with a bunch of functions and scripts to interact with these systems.

### Loading a scene

Use any of these convenient methods:

```c#
LoadingScreen.LoadScenesByNames("Core", "Level 1")
LoadingScreen.LoadScenesByIndices(1)
LoadingScreen.LoadAddressableScenes("Assets/Scenes/Level 1.unity") // If Addressables is installed
```

These functions all take 1 or more arguments and load the scenes in order, using additive loading for argument #2 and onward.

You can customize how scenes (or anything you want) are loaded by implementing `Slimer37.LoadingScreen.ILoadOperation` and using `LoadWithLoadingScreen(ILoadOperation[])`.

For example:

```c#
class FakeLoadOperation : ILoadOperation
{
    public bool IsDone => Time.time > startTime + duration;
    public float PercentComplete => Mathf.Clamp01((Time.time - startTime) / duration);

    float duration;
    float startTime;

    public FakeLoadOperation(float duration)
    {
        startTime = Time.time;
        duration = duration;
    }
}
```

```c#
LoadingScreen.LoadWithLoadingScreen(_currentLoad);
```

### Pause

```c#
// Forcefully unpause
Pause.IsPaused = false;

// Disable pausing
Pause.SetEnabled(false);
```

The input for pausing can be configured at `Resources/Slimer37/Pause Menu Config`.

If using the Input System, there is also an option to override the control in the editor. I usually use this to replace `Esc` with backtick `` ` ``.

### Settings Menu

Specify a list of settings (separable into two columns as shown)

![Settings Config Inspector](Documentation~/Assets/settings-config.png)

And watch them auto-populate into the default UI:

![Settings Screenshot](Documentation~/Assets/settings-screenshot.png)

#### AI Disclosure

This repo contains 0 lines of AI-written code or text.