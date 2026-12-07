<div align="center">

<img src="app_icon.png" alt="TN Media Player Icon" width="84" />

# TN Media Player

**A fast, offline, customizable Windows Audio & Video Player built with C#, WPF, and .NET 10.**

![Version](https://img.shields.io/badge/version-0.5%20Early%20Access-007ACC)
![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-blue)
![Framework](https://img.shields.io/badge/.NET-10.0%20WPF-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)
![Languages](https://img.shields.io/badge/languages-14-orange)

[Features](#-features) • [Getting Started](#-getting-started) • [Windows SmartScreen](#-windows-smartscreen-notice) • [Shortcuts](#-keyboard-shortcuts) • [Build from Source](#-build-from-source) • [License](#-license--legal) • [Donate](#-support--donate)

</div>

---

## 📖 Overview

**TN Media Player** is a free, open-source Windows desktop media player engineered for long-running playback, multi-playlist organization, smart audio queues, music slideshows, real-time WASAPI/FFT audio visualization, precision timeline bookmarks, subtitles, and highly customizable translucent window modes.

It runs **100% offline** with **zero telemetry, zero ads, and zero tracking**.

### Supported Media Formats
- **Audio & Video:** `MP3`, `WAV`, `FLAC`, `M4A`, `MP4`, `MKV`, `AVI`, `WMV`, `WEBM`, `TS`, `MTS`, `M2TS` *(actual codec support also depends on codecs installed on Windows)*.

---

## ✨ Features

### 🎵 Playback, Audio Engine & Recovery
- **Long-running playback stability** with automatic audio-device recovery when Bluetooth/HDMI/USB DAC outputs disconnect or change.
- **Volume normalization** and adjustable **crossfade** between tracks.
- **MP3 Metadata & Cover-Art Editor** with automatic cover-art fallback.
- **Periodic session & crash recovery** plus resume-position memory.

### 📋 Playlists, Playlist Studio (`F4`) & Smart Queue
- **Multiple playlist groups**, cross-playlist **MIX** mode, sequential group playback, ratings (`0–5★`), priority (`0–9`), and play counts.
- **Playlist Studio (`F4` / `Ctrl+Shift+P`):** Dual-pane library window with clickable column sorting, search, configurable columns, and active-track navigation.
- **Smart Queue:** Multi-rule queue sorting (Priority, BPM, Rating, Duration, Play Count, Newest, Name).
- **Automatic Playlist Backups:** Saves playlists in `%LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json` and rotates up to 9 timestamped backups on exit.

### 🌈 Real-Time Mirror EQ & Animation Overlay
- **Real WASAPI Loopback + FFT Spectrum Visualizer** (default: **Mirror Spectrum** centered reflection), with customizable height, opacity, bar width, animation speed, 10-band EQ presets, and color schemes.
- **EQ Watchdog:** Automatically detects and recovers a frozen visualizer without restarting audio playback.
- **Independent Animation Overlay:** Runs separately from EQ opacity and bounces across the stage immediately on startup. Supports animated GIFs, transparent PNGs, and numbered PNG frame sequences (`pic01.png`, `pic02.png`, ...), with built-in **Jumping Tabby Cat** (default) and **Glowing Sky Lantern** animations, plus independent movement speed (`0.01x–25x`) and GIF frame speed (`0.01x–25x`).

### ⏱️ Precision Timeline, Bookmarks & Subtitles
- **Bookmarks (`B` / `+`) & Jump Points (`J`):** Save timestamp pins into `.json` sidecars or app data, toggle **Jump Mode (`Ctrl+J`)**, and jump seamlessly via **`Tab` / `Shift+Tab`**.
- **Timeline Zoom (`Ctrl++` / `Ctrl+-` / `Ctrl+Z`)** for frame/beat-accurate seeking.
- **Subtitles:** Automatic detection and manual loading for `.srt` and `.vtt` subtitles.

### 🖼️ Slideshow & Slideshow Studio (`F5`)
- **Music Photo Slideshow (`P`):** Loop or shuffle folders of photos during music playback with adjustable interval (`[` / `]`), fade crossfade, filename overlay toggle, **Tiled Side Fill** for portrait photos, opacity toggle, and one-key desktop wallpaper (`Ctrl+Shift+W`).
- **Slideshow Studio (`F5`):** Fast Detail view and disk-cached virtualized Thumbnail grid; double-clicking any photo temporarily brings it up on the main stage even during active slideshows.

### 🎨 Display Modes, Scheduling & Localization
- **60 Built-in Themes** (30 Dark + 30 Light) with **true layered-window opacity (`O` / `Ctrl+MouseWheel`)**.
- **Flexible Layouts:** Fullscreen (`F` / `F11`), Mini Mode tiers (`Ctrl+M` centered on monitor), Minimal UI (`T`), Horizontal/Vertical Mirror (`H` / `V`), Screen Bounce (`F6`), Quad View (`Ctrl+Shift+4`), Nine View (`Ctrl+Shift+9`), and Duplicate Instance (`Ctrl+D`).
- **Song Parade & Celebration:** Floating animated track banner on song change and optional queue-completion celebration effects.
- **Alarm & Sleep Scheduler (`F3`):** Scheduled playlist sessions, sleep timer with volume fade-out, and System Tray hide/restore (`Ctrl+H`).
- **14 Interface Languages:** English (`EN`), ไทย (`TH`), 日本語 (`JA`), 中文 (`ZH`), Español (`ES`), Français (`FR`), Deutsch (`DE`), Русский (`RU`), Português (`PT`), 한국어 (`KO`), Italiano (`IT`), العربية (`AR`), हिन्दी (`HI`), Tiếng Việt (`VI`).

---

## 🚀 Getting Started

1. Download the latest release package (or [build from source](#-build-from-source)).
2. Run **`TNMediaPlayer.exe`** *(the self-contained release does not require installing .NET separately)*.
3. Drag & drop media files onto the window, or press **`Ctrl+O`** (open file) / **`Ctrl+Shift+O`** (open folder).
4. Press **`F1`** for shortcuts, **`F2`** for Settings & Themes, **`F4`** for Playlist Studio, **`F5`** for Slideshow Studio, and **`F12`** for About.

### Localized User Guides
Offline user manuals are included in 14 languages:
[English](README.en.md) • [ไทย (Thai)](README.th.md) • [日本語](README.ja.md) • [中文](README.zh.md) • [Español](README.es.md) • [Français](README.fr.md) • [Deutsch](README.de.md) • [Русский](README.ru.md) • [Português](README.pt.md) • [한국어](README.ko.md) • [Italiano](README.it.md) • [العربية](README.ar.md) • [हिन्दी](README.hi.md) • [Tiếng Việt](README.vi.md)

---

## ⚠️ Windows SmartScreen Notice

Because **TN Media Player** is free, open-source software distributed without a paid commercial code-signing certificate, Windows Defender SmartScreen may display **"Windows protected your PC"** the first time you run `TNMediaPlayer.exe`:

1. Click **`More info`**.
2. Click **`Run anyway`**.

The application runs **100% offline** with no telemetry. You can inspect the entire source code in this repository and review [PRIVACY.md](PRIVACY.md), [LICENSE](LICENSE), and [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

## ⌨️ Keyboard Shortcuts

<details>
<summary><strong>Click to expand full keyboard shortcuts</strong></summary>

### Playback & Media
| Shortcut | Action |
| :--- | :--- |
| `Space` | Play / Pause |
| `Ctrl+S` / `X` | Stop playback and return to start |
| `←` / `→` | Seek backward / forward 5 seconds (`Ctrl` for 15s) |
| `↑` / `↓` | Volume up / down |
| `M` | Mute / Unmute |
| `PageUp` / `PageDown` | Increase / decrease playback speed |
| `Ctrl+O` / `Ctrl+Shift+O` | Open media file / media folder |
| `Alt+R` / `Shift+1..9` | Open Recent Media / play recent track 1–9 |
| `PrintScreen` | Save screenshot to `screenshots/` |

### Playlist, Timestamps & Subtitles
| Shortcut | Action |
| :--- | :--- |
| `F4` / `Ctrl+Shift+P` | Open Playlist Studio |
| `Ctrl+P` | Toggle Playlist drawer |
| `Ctrl+K` | Toggle cross-playlist MIX mode |
| `Tab` / `Shift+Tab` | Jump to next / previous timestamp |
| `+` / `B` | Add Bookmark |
| `J` / `Ctrl+J` | Add Jump Point / toggle Jump Mode |
| `Ctrl+B` / `Alt+T` | Toggle Times drawer |
| `Ctrl++` / `Ctrl+-` / `Ctrl+Z` | Timeline zoom in / out / reset |
| `Ctrl+U` / `Alt+U` | Load subtitle file / show-hide subtitles |

### EQ, Slideshow, Window & Dialogs
| Shortcut | Action |
| :--- | :--- |
| `E` / `C` / `Q` | Cycle EQ style / color scheme / audio preset |
| `Ctrl+E` / `Shift+E` | Toggle EQ drawer / cycle EQ opacity |
| `F5` / `P` | Open Slideshow Studio / start-stop slideshow |
| `[` / `]` / `Shift+P` | Decrease-increase slide interval / cycle slideshow opacity |
| `Ctrl+Shift+W` | Set current slideshow photo as desktop wallpaper |
| `F` / `F11` | Fullscreen |
| `Ctrl+M` / `Shift+M` | Enter Mini Mode / cycle Mini sizes (`Ctrl+Shift+M` toggles directly) |
| `T` / `S` | Toggle Minimal UI / toggle bottom status bar |
| `O` / `Ctrl+MouseWheel` | Cycle / fine-tune window transparency |
| `H` / `V` | Horizontal / Vertical mirror flip |
| `Ctrl+T` / `F6` | Toggle Always on Top / Screen Bounce |
| `Ctrl+H` / `Ctrl+D` | Hide to System Tray / duplicate window instance |
| `Ctrl+Shift+C` / `4` / `9` | Center window / cycle 2x2 Quad / cycle 3x3 Nine View |
| `F1` / `F2` / `F3` / `F12` | Help / Settings & 60 Themes / Timer & Sleep / About & Donate |
| `L` | Cycle UI language (`Ctrl+1..0`, `Alt+1..4` direct select) |

</details>

---

## 🛠️ Build from Source

### Prerequisites
- Windows 10 / 11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/) (Windows Desktop / WPF)

### Commands
```powershell
# Restore & build
dotnet restore TNMediaPlayer.csproj
dotnet build TNMediaPlayer.csproj

# Run directly
dotnet run --project TNMediaPlayer.csproj

# Publish standalone self-contained single-file executable (win-x64)
dotnet publish TNMediaPlayer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish\release
```

---

## 📄 License & Legal

- **Source License:** Released under the [MIT License](LICENSE).
- **Third-Party Libraries:** Uses [NAudio](https://github.com/naudio/NAudio) v2.2.1 (MIT) and Microsoft .NET 10 / WPF (MIT). Full attribution notices are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
- **Privacy Policy:** Runs completely offline — see [PRIVACY.md](PRIVACY.md).
- **Contributing:** See [CONTRIBUTING.md](CONTRIBUTING.md).

---

## ☕ Support & Donate

**TN Media Player** is completely free and open source. If it makes listening or watching media more enjoyable, you can support future development:

- **Global (Card / PayPal):** [https://ko-fi.com/babbtaotao](https://ko-fi.com/babbtaotao)
- **Thailand (PromptPay):** Open **About (`F12`)** inside the app and scan the PromptPay QR code.

**Developer:** SUNTICHAI HOMFUNG (`babbtaotao@gmail.com`)
