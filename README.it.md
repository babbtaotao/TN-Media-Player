# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Sviluppato da SUNTICHAI HOMFUNG
Contatto: babbtaotao@gmail.com

## INFORMAZIONI
TN Media Player è un lettore audio e video per Windows sviluppato in C#, WPF e .NET 10.
È progettato per una riproduzione prolungata affidabile, playlist multiple, sessioni programmate,
presentazioni fotografiche musicali, visualizzazione audio reale, marcatori temporali e sottotitoli.

## PER INIZIARE
1. Avvia TNMediaPlayer.exe (versione autonoma, nessuna installazione separata di .NET richiesta).
2. Usa Ctrl+O per aprire file o Ctrl+Shift+O per aggiungere una cartella.
3. Seleziona un brano e premi Invio, oppure Spazio per riprodurre/mettere in pausa.
4. Premi F2 per Impostazioni e F1 per Guida e scorciatoie.

## FORMATI SUPPORTATI
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS e M2TS (in base ai codec disponibili su Windows).

FUNZIONALITÀ PRINCIPALI
- Riproduzione stabile di lunga durata con ripristino dopo arresti anomali e riconnessione audio automatica.
- Playlist multiple, modalità MIX, gruppi sequenziali, stelle, priorità, conteggio e Smart Queue.
- Playlist Studio (F4) con colonne personalizzabili, ordinamento cliccando le intestazioni e vai al brano corrente.
- Normalizzazione del volume e Crossfade regolabile.
- Editor di metadati MP3 e copertine.
- Sveglia, sessioni programmate, timer di spegnimento e icona nell'area di notifica.
- Marcatori temporali, segnalibri (+ / B), punti di salto (J), zoom timeline e sottotitoli SRT/VTT.
- Presentazione foto musicale, sfondo desktop e Slideshow Studio (F5: vista Detail rapida e cache Thumb).
- Equalizzatore reale a 10 bande e visualizzatore WASAPI/FFT con EQ Watchdog.
- Animation Overlay (PNG trasparenti, GIF animate, sequenze PNG) con Gatto Soriano e Lanterna Celeste integrati.
- Trasparenza reale, Sempre in primo piano, schermo intero, modalità mini, UI minima, specchio, rimbalzo e viste 2x2 / 3x3.
- Banner Song Parade, fuochi d'artificio di fine coda, 60 temi e 14 lingue.

## ARCHIVIAZIONE PLAYLIST
Percorso principale: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Percorso di emergenza: stessa cartella di TNMediaPlayer.exe\playlists_cache.json
Conserva automaticamente gli ultimi 9 backup alla chiusura.

## SCORCIATOIE PRINCIPALI

```text
Space                 Riproduci / Pausa
Shift+Space           Pausa / riprendi presentazione
Enter                 Riproduci elemento selezionato
Ctrl+S / X            Ferma e torna all'inizio
Left / Right          Indietro / avanti di 5 s
Ctrl+Left / Right     Indietro / avanti di 15 s
Up / Down             Volume +1% / -1%
M                     Muto / riattiva audio
PageUp / PageDown     Aumenta / riduci velocità
Ctrl+O / Ctrl+Shift+O Apri file / cartella
Alt+R                 Elementi recenti (Shift+1..9)
PrintScreen           Cattura schermata
Ctrl+P                Apri / chiudi pannello Playlist
F4 / Ctrl+Shift+P     Apri Playlist Studio
F5                    Apri / chiudi Slideshow Studio
P                     Avvia / ferma presentazione
Shift+P               Opacità presentazione
[ / ]                 Intervallo presentazione
Ctrl+Shift+W          Imposta immagine corrente come sfondo
Tab / Shift+Tab       Vai al marcatore successivo / precedente
+ / B                 Aggiungi segnalibro iniziale
J                     Aggiungi punto di salto
Ctrl+J                Attiva / disattiva Jump Mode
Ctrl+K                Modalità MIX
Ctrl+B / Alt+T        Apri / chiudi pannello Marcatori
Ctrl++ / Ctrl+-       Zoom timeline (Ctrl+0 ripristina)
Ctrl+U / Alt+U        Carica / attiva sottotitoli
E / C / Q             Stile / colore / preset EQ
Ctrl+E                Apri / chiudi pannello EQ
Shift+E / Shift+O     Opacità grafico EQ
F / F11               Schermo intero
Ctrl+M / Shift+M      Modalità mini e cambio dimensioni
T / S / O             UI minima / barra di stato / opacità finestra
H / V                 Specchio orizzontale / verticale
F6                    Modalità rimbalzo sullo schermo
Ctrl+H                Nascondi nell'area di notifica
Ctrl+D                Apri un'altra istanza
Ctrl+Shift+C          Centra finestra
Ctrl+Shift+4 / 9      Posizioni 2x2 / 3x3
F1 / F2 / F3 / F12    Guida / Impostazioni / Timer / Informazioni
L                     Cambia lingua (Ctrl+1..0, Alt+1..4)

```

## AVVISO WINDOWS SMARTSCREEN (PRIMO AVVIO)
Poiché TN Media Player è un software gratuito e open source distribuito senza un
certificato commerciale di firma del codice a pagamento, Windows Defender SmartScreen
potrebbe mostrare "PC protetto da Windows" al primo avvio.
- Fai clic su "Ulteriori informazioni" ("More info"), quindi su "Esegui comunque" ("Run anyway").
- L'app funziona al 100% offline e senza telemetria. Vedi LICENSE, THIRD-PARTY-NOTICES.txt e PRIVACY.md.

## SUPPORTO E DONAZIONI (DONATE)
TN Media Player resta gratuito. Le donazioni aiutano a continuare lo sviluppo:
- Thailandia: apri Informazioni (F12) e scansiona il codice QR PromptPay.
- Internazionale: Ko-fi (carta o PayPal): https://ko-fi.com/babbtaotao

Grazie per aver scelto TN Media Player!
