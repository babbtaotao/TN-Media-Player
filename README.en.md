# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Developed by SUNTICHAI HOMFUNG
Contact: babbtaotao@gmail.com

## ABOUT
TN Media Player is a Windows audio and video player built with C#, WPF, and .NET 10.
It is designed for long-running playback, multiple playlists, scheduled sessions, music slideshows,
real audio visualization, timestamps, subtitles, and highly customizable display modes.

## GETTING STARTED
1. Run TNMediaPlayer.exe. The self-contained release does not require a separate .NET installation.
2. Use Ctrl+O to open media files or Ctrl+Shift+O to add a folder.
3. Select a track and press Enter, or press Space to play/pause.
4. Open Settings with F2. Open Help with F1.

## SUPPORTED MEDIA
Common audio/video formats include MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS, and M2TS.
Actual playback support can also depend on codecs available in Windows.

## MAIN FEATURES
- Stable long-running audio playback with playback and audio-device recovery.
- Multiple playlist groups, MIX mode, sequential groups, ratings, priority, play count, and Smart Queue.
- Playlist Studio with configurable columns and current-track navigation.
- Volume normalization and adjustable crossfade.
- MP3 metadata and cover-art editor.
- Alarm schedules, scheduled playback sessions, sleep timer, fade-out, and System Tray support.
- Resume positions and crash/session recovery.
- Timestamps, bookmarks, jump points, timeline zoom, and automatic subtitle detection.
- SRT/VTT subtitles and manual subtitle loading.
- Music photo slideshow, shuffle, crossfade, opacity, wallpaper, and Slideshow Studio (fast Detail view & cached Thumb view).
- Real WASAPI/FFT EQ visualizer with presets, colors, opacity, height, line width, and speed.
- EQ Watchdog that can recover a frozen visualizer without restarting the song.
- Animation Overlay supports transparent PNG, animated GIF, and numbered PNG sequences, with built-in Jumping Tabby Cat and Glowing Sky Lantern animations.
- Animation movement speed is adjustable from 0.01x to 25.0x.
- Movement Speed and GIF Playback Speed are independent. At 1.0x, playback honors each GIF frame's original timing; it can be slowed down to 0.01x.
- Animation Overlay is fully separate from the EQ-style dropdown. Choose a GIF/PNG and adjust its enabled state, size, speed, and opacity directly; default opacity is 100%.
- The animation bounces against the full image-stage edges and is no longer limited by the EQ graph height.
- EQ opacity and Animation opacity are fully independent; for example, EQ can be 10% while the animated cat remains at 100%.
  Example: pic01.png, pic02.png, pic03.png in one folder are played as animation frames.
- Window transparency, Always on Top, fullscreen, mini mode, minimal UI, mirror modes, screen bounce,
  2x2 Quad View, and 3x3 Nine View placement.
- Song Parade and optional queue-completion celebration effects.
- Themes and a multilingual interface.
- Screenshot capture and recent-media history.

## PLAYLIST STORAGE AND RECOVERY
Primary location:
%LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json

Emergency location:
The same folder as TNMediaPlayer.exe\playlists_cache.json

The program normally uses Local AppData. If that location cannot be written (for example, drive C: is
full), it attempts to save beside the executable. When the program closes, it keeps the latest nine
visible backups named playlists_cache_backup_YYYYMMDD_HHMMSS.json. If the main cache is missing or
invalid, the newest readable backup is loaded automatically and a recovery message is shown.

Settings > Playlist Storage & Recovery displays the active path. It also provides buttons to open the
storage folder or browse for a playlist-cache JSON file manually.

Playlist JSON files contain references to media paths; they do not contain copies of the music files.
If a referenced media file was moved or deleted, that track cannot be restored until the path is valid.

## KEYBOARD SHORTCUTS

```text

Playback
Space                 Play / pause
Shift+Space           Pause / resume slideshow
Enter                 Play selected playlist item
Ctrl+S or X           Stop playback and return to the beginning
Left / Right          Seek backward / forward 5 seconds
Ctrl+Left / Right     Seek backward / forward 15 seconds
Up / Down             Volume up / down 1%
M                     Mute / unmute
Page Up / Page Down   Increase / decrease playback speed

Open, files, and recent media
Ctrl+O                Open media file
Ctrl+Shift+O          Open media folder
Alt+R                 Open Recent Media menu
Shift+1 ... Shift+9   Play recent media item 1 ... 9
Ctrl+Delete           Clear Recent Media history
PrintScreen           Save a screenshot

Playlist
Ctrl+P                Open / close Playlist drawer
F4 or Ctrl+Shift+P    Open Playlist Studio
F6                    Toggle screen bounce mode
Ctrl+K                Toggle cross-playlist MIX mode
Ctrl+A                Select all items when Playlist is active
Shift/Ctrl+Click       Select multiple playlist items
Delete                Remove selected playlist items
I                     Open information for selected item
R                     Reset selected item's play count

Timestamps and timeline
Tab                   Jump to next timestamp
Shift+Tab             Jump to previous timestamp
+ or B                Add bookmark/start point
J                     Add jump point
Ctrl+J                Toggle Jump Mode (enabled by default)
                      ON: reaching a Jump Point skips to the next Timestamp
                      OFF: Normal Playback passes every point normally
Ctrl+B or Alt+B       Open / close Times drawer
Alt+T                 Open / close Times drawer
Alt++                 Open / close Times drawer
Ctrl++ / Ctrl+-       Timeline zoom in / out
Ctrl+Z                Reset timeline zoom

Subtitles
Ctrl+U                Load subtitle file
Alt+U                 Show / hide subtitles

EQ and visualizer
E                     Cycle EQ visualizer style
Ctrl+E                Open / close EQ drawer
Shift+E or Shift+O    Cycle EQ graph opacity
C                     Cycle EQ color scheme
Q                     Cycle EQ audio preset

Slideshow
P                     Start / stop slideshow
Alt+P or Alt+S        Open / close Slides drawer
Shift+P               Cycle slideshow opacity
[ / ]                 Decrease / increase slideshow interval
Ctrl+Shift+W          Set current slideshow image as wallpaper
F5                    Open / close Slideshow Studio

Window and display
F or F11              Fullscreen
Escape                Close dialog, leave fullscreen, or leave mini mode
Ctrl+M                Enter mini mode; while active, cycle mini sizes
Ctrl+Shift+M          Toggle mini mode directly
Shift+M               Enter mini mode or cycle mini sizes
T                     Toggle Minimal UI
S                     Show / hide bottom status bar
Ctrl+T                Always on Top
O                     Cycle window opacity
Ctrl+MouseWheel       Fine window-opacity adjustment
H                     Horizontal mirror
V                     Vertical mirror
Ctrl+H                Hide to System Tray
Ctrl+D                Open another program instance
Ctrl+Shift+C          Center window on current monitor
Ctrl+Shift+4          Cycle 2x2 Quad View positions
Ctrl+Shift+9          Cycle 3x3 Nine View positions

Dialogs and language
F1                    Help and shortcuts
F2                    Settings
F3                    Timer and sleep controls
F12                   About and Donate
L                     Cycle interface language
Ctrl+1 ... Ctrl+0     Select EN, TH, JA, ZH, ES, FR, DE, RU, PT, KO
Alt+1 ... Alt+4       Select IT, AR, HI, VI

```

## WINDOWS SMARTSCREEN NOTICE (FIRST LAUNCH)
Because TN Media Player is free open-source software distributed without a paid
commercial code-signing certificate, Windows Defender SmartScreen may display
"Windows protected your PC" the first time you run the executable.
- Click "More info", then click "Run anyway".
- The app runs 100% offline with no telemetry. See LICENSE, THIRD-PARTY-NOTICES.txt,
  and PRIVACY.md for details.

## DONATE / SUPPORT DEVELOPMENT
TN Media Player remains free. Donations help support continued development.
- Thailand: open About (F12) and scan the PromptPay QR code with a Thai banking app.
- Worldwide: Ko-fi (card or PayPal): https://ko-fi.com/babbtaotao

Thank you for using TN Media Player.
