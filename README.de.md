# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Entwickelt von SUNTICHAI HOMFUNG
Kontakt: babbtaotao@gmail.com

## ÜBER DAS PROGRAMM
TN Media Player ist ein Audio- und Videoplayer für Windows auf Basis von C#, WPF und .NET 10.
Er bietet stabile Langzeitwiedergabe, mehrere Playlists, geplante Wiedergaben, Musik-Diashows,
echte Audio-Visualisierung, Zeitmarken, Untertitel und flexible Fenstermodi.

## ERSTE SCHRITTE
1. Starten Sie TNMediaPlayer.exe (eigenständiges Paket ohne separate .NET-Installation).
2. Öffnen Sie mit Ctrl+O Dateien oder mit Ctrl+Shift+O einen Ordner.
3. Titel mit Enter abspielen oder mit Leertaste pausieren/fortsetzen.
4. F2 öffnet die Einstellungen, F1 die Hilfe mit Tastenkürzeln.

## UNTERSTÜTZTE FORMATE
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS und M2TS (abhängig von installierten Windows-Codecs).

## HAUPTFUNKTIONEN
- Stabile Langzeitwiedergabe mit Absturz- und Audiogeräte-Wiederherstellung.
- Mehrere Playlists, MIX-Modus, Gruppen-Reihenfolge, Bewertung, Priorität, Zähler und Smart Queue.
- Playlist Studio (F4) mit konfigurierbaren Spalten, Spaltensortierung und Sprung zum aktuellen Titel.
- Lautstärke-Normalisierung und einstellbares Crossfade.
- MP3-Metadaten- und Cover-Editor.
- Wecker, Zeitpläne, Sleep-Timer, Ausblenden und System-Tray.
- Zeitmarken, Lesezeichen (+ / B), Sprungpunkte (J), Timeline-Zoom und SRT/VTT-Untertitel.
- Musik-Foto-Diashow, Hintergrundbild und Slideshow Studio (F5: schnelle Detail-Ansicht & Thumb-Cache).
- Echter 10-Band-EQ und WASAPI/FFT-Visualizer mit EQ Watchdog.
- Animation Overlay für PNG, GIF und PNG-Sequenzen mit integrierter Katze und leuchtender Himmelslaterne.
- Echte Fenstertransparenz, Immer im Vordergrund, Vollbild, Mini-Modus, Minimal-UI, Spiegelung, Bounce und 2x2 / 3x3 Raster.
- Song Parade Banner, Feuerwerk bei Rundenende, 60 Themes und 14 Sprachen.

## PLAYLIST-SPEICHERUNG
Primär: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Notfall: Programmordner\playlists_cache.json
Beim Beenden werden automatisch die letzten 9 Backups gesichert.

## WICHTIGE TASTENKÜRZEL

```text
Space                 Wiedergabe / Pause
Shift+Space           Diashow pausieren / fortsetzen
Enter                 Ausgewählten Titel abspielen
Ctrl+S / X            Stopp und zum Anfang
Left / Right          5 s zurück / vor
Ctrl+Left / Right     15 s zurück / vor
Up / Down             Lautstärke +1% / -1%
M                     Stumm ein / aus
PageUp / PageDown     Geschwindigkeit erhöhen / verringern
Ctrl+O / Ctrl+Shift+O Datei / Ordner öffnen
Alt+R                 Zuletzt geöffnet (Shift+1..9)
PrintScreen           Screenshot speichern
Ctrl+P                Playlist-Bereich ein / aus
F4 / Ctrl+Shift+P     Playlist Studio öffnen
F5                    Slideshow Studio öffnen / schließen
P                     Diashow starten / stoppen
Shift+P               Diashow-Transparenz
[ / ]                 Diashow-Intervall anpassen
Ctrl+Shift+W          Aktuelles Diashow-Bild als Hintergrundbild
Tab / Shift+Tab       Nächste / vorherige Zeitmarke
+ / B                 Start-Lesezeichen hinzufügen
J                     Sprungpunkt hinzufügen
Ctrl+J                Jump Mode ein / aus
Ctrl+K                MIX-Modus umschalten
Ctrl+B / Alt+T        Zeitmarken-Bereich ein / aus
Ctrl++ / Ctrl+-       Timeline-Zoom (Ctrl+0 zurücksetzen)
Ctrl+U / Alt+U        Untertitel laden / umschalten
E / C / Q             EQ-Stil / Farbe / Preset wechseln
Ctrl+E                EQ-Bereich ein / aus
Shift+E / Shift+O     EQ-Transparenz
F / F11               Vollbild
Ctrl+M / Shift+M      Mini-Modus und Größenwechsel
T / S / O             Minimal-UI / Statusleiste / Transparenz
H / V                 Horizontal / vertikal spiegeln
F6                    Screen-Bounce-Modus
Ctrl+H                In Infobereich minimieren
Ctrl+D                Weitere Instanz öffnen
Ctrl+Shift+C          Fenster zentrieren
Ctrl+Shift+4 / 9      2x2 / 3x3 Positionen
F1 / F2 / F3 / F12    Hilfe / Einstellungen / Timer / Über & Spenden
L                     Sprache wechseln (Ctrl+1..0, Alt+1..4)

```

## HINWEIS ZU WINDOWS SMARTSCREEN (ERSTER START)
Da TN Media Player kostenlose Open-Source-Software ohne kostenpflichtiges kommerzielles
Code-Signing-Zertifikat ist, zeigt Windows Defender SmartScreen beim ersten Start
möglicherweise „Der Computer wurde durch Windows geschützt“ an.
- Klicken Sie auf „Weitere Informationen“ („More info“) und dann auf „Trotzdem ausführen“ („Run anyway“).
- Die App läuft 100 % offline ohne Telemetrie. Details siehe LICENSE, THIRD-PARTY-NOTICES.txt und PRIVACY.md.

## ENTWICKLUNG UNTERSTÜTZEN (DONATE)
TN Media Player bleibt kostenlos. Spenden helfen bei der Weiterentwicklung:
- Thailand: Über (F12) öffnen und PromptPay-QR scannen.
- Weltweit: Ko-fi (Karte oder PayPal): https://ko-fi.com/babbtaotao

Vielen Dank für die Nutzung von TN Media Player!
