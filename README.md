# Simple Unity Audio System

A flexible audio system for Unity with pooling, variations, and advanced playback controls.

## Features

- **AudioEvent ScriptableObjects** - Configure audio playback
- **Audio Source Pooling** - Optimized performance
- **Random Variations** - Pitch and volume modulation
- **Fade Effects** - Smooth fade in/out
- **3D Audio Support** - Play at world positions
- **Cooldown System** - Prevent rapid repeated playback
- **Loop Support** - For music and ambient sounds

## Installation

Copy the folders from `Assets/Scripts/` to your project:
- `Audio/` - Core audio system
- `Pool/` - Object pooling
- `Utilities/` - Helper utilities

## Quick Start

### Create AudioEvent

Right-click in Project → `Create → Audio → Create AudioEvent`

Configure in Inspector:
- Add audio clips to Playlist
- Set `One Shot = true` for short sounds
- Enable `Modulate Pitch/Volume` for variations

### Setup AudioPlayer

Add `AudioPlayer` component to GameObject:
- `Default Audio Source Prefab` - (optional) custom prefab
- `Pool Start Count` - initial pool size (default: 10)

## Components

**AudioEvent** - Audio configuration:
- Cooldown - minimum time between plays
- One Shot - fire-and-forget sound
- Modulate Pitch/Volume - random variations
- Fade In/Out - smooth transitions

**AudioPlayer** - Playback control:
- `Play()` - play sound
- `PlayAtPosition()` - play at world position
- `Stop()` - stop long sound
- `Pause()`/`UnPause()` - pause/resume

**SimpleAudioEventPlayer** - Quick setup component:
- Add AudioEvents to list

**PeriodicAudioEventPlayer** - Periodic playback:
- Set period range (min/max seconds)
- Good for ambient sounds

## License

MIT License