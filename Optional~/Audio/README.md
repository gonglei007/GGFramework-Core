# Core Audio Channels (preview)

`com.gonglei.ggframework.core.audio` is an optional UPM package for Unity 2021.3 or newer. In Unity's Package Manager, choose **Add package from disk** and open `Optional~/Audio/package.json` in a checkout of this repository.

## Play caller-owned clips

```csharp
using GGFramework.Core.Audio;
using UnityEngine;

public sealed class GameAudio : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip click;
    private AudioChannels channels;

    private void Awake()
    {
        channels = new AudioChannels(gameObject, effectVoiceCount: 12);
        channels.ReplaceMusicClip(music);
        channels.SetFocused(Application.isFocused);
        channels.SetEnabled(effectsOn: true, musicOn: true);
    }

    public void PlayClick() => channels.PlayEffect(click, 0.7f);
    private void OnApplicationFocus(bool focused) => channels?.SetFocused(focused);
    private void OnApplicationPause(bool paused) => channels?.SetApplicationPaused(paused);
    private void OnDestroy() => channels?.Dispose();
}
```

Use the APIs on the Unity main thread. An instance owns a fixed pool of round-robin effect sources, one looping music source and a lazily created auxiliary source. Turning effects off, losing focus or pausing the app stops effect and auxiliary playback. Music resumes from its paused position once music is enabled, the app is focused and the app is unpaused. After replacing music on an already active channel, call `SyncMusic()` to start the new clip. The caller retains ownership of all clips handed to `AudioChannels`.

## Play transient audio

- `OwnedClipPlayback` takes ownership of runtime-created clips accepted by `Play` during Play Mode. Replaying the same clip keeps it. Switching clips, calling `Release()` or disposing destroys the previous owned clip using Unity's deferred destruction. `Stop()` keeps the clip available for replay. Pass shared, imported or cached clips to `AudioChannels`.
- `Pcm16Wave` encodes and decodes little-endian 16-bit PCM WAVE. The count and limit are in interleaved samples across all channels. Encode requires whole frames. The default decoder accepts up to two channels, 8–96 kHz and 1,572,864 samples. A rejected input returns `false` and clears the outputs.

## Run tests

Install Unity Test Framework, add `com.gonglei.ggframework.core.audio` to the project's `Packages/manifest.json` top-level `testables` array and run the **Play Mode** tests from `GGFramework.Core.Audio.Tests`. The suite covers AudioSource playback, focus and pause, ownership and disposal, and WAV round trips and validation. Enable audio in the test project.

All 15 Play Mode tests passed on Windows in Unity 2021.3.45f1 and Unity 6000.3.13f1.

The November 2026 [Windows](../AudioValidation-20261120.md), [Android](../AudioAndroidValidation-20261120.md) and [release-configuration](../AudioReleaseValidation-20261120.md) records describe earlier game integration builds.
