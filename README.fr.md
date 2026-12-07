# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Développé par SUNTICHAI HOMFUNG
Contact : babbtaotao@gmail.com

## À PROPOS
TN Media Player est un lecteur audio et vidéo pour Windows développé en C#, WPF et .NET 10.
Il est conçu pour une lecture longue durée fiable, la gestion multi-listes, les sessions planifiées,
les diaporamas musicaux, la visualisation audio en temps réel, les repères temporels et les sous-titres.

## DÉMARRAGE RAPIDE
1. Lancez TNMediaPlayer.exe (version autonome, aucune installation .NET requise).
2. Utilisez Ctrl+O pour ouvrir des fichiers ou Ctrl+Shift+O pour ajouter un dossier.
3. Sélectionnez une piste et appuyez sur Entrée, ou sur Espace pour lire / mettre en pause.
4. Appuyez sur F2 pour les Paramètres et sur F1 pour l'Aide et les raccourcis.

## FORMATS PRIS EN CHARGE
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS et M2TS (selon les codecs Windows).

FONCTIONNALITÉS PRINCIPALES
- Lecture stable longue durée avec récupération après coupure et reconnexion audio automatique.
- Listes multiples, mode MIX, lecture séquentielle, notes, priorité, compteur et Smart Queue.
- Playlist Studio (F4) avec colonnes personnalisables, tri par en-tête et accès rapide au titre en cours.
- Normalisation du volume et fondu enchaîné (Crossfade) réglable.
- Éditeur de métadonnées MP3 et de pochettes.
- Réveil musical, sessions planifiées, minuterie de mise en veille et icône dans la zone de notification.
- Repères temporels, signets (+ / B), points de saut (J), zoom de chronologie et sous-titres SRT/VTT.
- Diaporama photo musical, fond d'écran et Slideshow Studio (F5 : vue Detail rapide et cache Thumb).
- Égaliseur 10 bandes et visualiseur WASAPI/FFT réel avec EQ Watchdog.
- Animation Overlay (PNG transparent, GIF animé, séquences PNG) avec Chat Tigré et Lanterne Céleste intégrés.
- Transparence réelle, Toujours au premier plan, plein écran, mode mini, UI minimale, miroir, rebond et vues 2x2 / 3x3.
- Bannière Song Parade, feux d'artifice de fin de file, 60 thèmes et 14 langues.

## STOCKAGE DES LISTES
Emplacement principal : %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Emplacement de secours : même dossier que TNMediaPlayer.exe\playlists_cache.json
Conserve automatiquement les 9 dernières sauvegardes à la fermeture.

## RACCOURCIS CLAVIER PRINCIPAUX

```text
Space                 Lecture / Pause
Shift+Space           Pause / reprise du diaporama
Enter                 Lire l'élément sélectionné
Ctrl+S / X            Arrêter et revenir au début
Left / Right          Reculer / avancer de 5 s
Ctrl+Left / Right     Reculer / avancer de 15 s
Up / Down             Volume +1% / -1%
M                     Muet / Rétablir le son
PageUp / PageDown     Augmenter / réduire la vitesse
Ctrl+O / Ctrl+Shift+O Ouvrir un fichier / un dossier
Alt+R                 Médias récents (Shift+1..9)
PrintScreen           Capture d'écran
Ctrl+P                Ouvrir / fermer le panneau Liste
F4 / Ctrl+Shift+P     Ouvrir Playlist Studio
F5                    Ouvrir / fermer Slideshow Studio
P                     Démarrer / arrêter le diaporama
Shift+P               Opacité du diaporama
[ / ]                 Régler l'intervalle du diaporama
Ctrl+Shift+W          Définir l'image actuelle comme fond d'écran
Tab / Shift+Tab       Aller au repère suivant / précédent
+ / B                 Ajouter un signet de départ
J                     Ajouter un point de saut
Ctrl+J                Activer / désactiver Jump Mode
Ctrl+K                Mode MIX inter-listes
Ctrl+B / Alt+T        Ouvrir / fermer le panneau Repères
Ctrl++ / Ctrl+-       Zoom de la chronologie (Ctrl+0 réinitialiser)
Ctrl+U / Alt+U        Charger / basculer les sous-titres
E / C / Q             Style / couleur / préréglage EQ
Ctrl+E                Ouvrir / fermer le panneau EQ
Shift+E / Shift+O     Opacité du graphique EQ
F / F11               Plein écran
Ctrl+M / Shift+M      Mode mini et changement de taille
T / S / O             UI minimale / barre d'état / opacité fenêtre
H / V                 Miroir horizontal / vertical
F6                    Mode rebond
Ctrl+H                Masquer dans la zone de notification
Ctrl+D                Ouvrir une nouvelle instance
Ctrl+Shift+C          Centrer la fenêtre
Ctrl+Shift+4 / 9      Positions 2x2 / 3x3
F1 / F2 / F3 / F12    Aide / Paramètres / Minuterie / À propos
L                     Changer de langue (Ctrl+1..0, Alt+1..4)

```

## AVERTISSEMENT WINDOWS SMARTSCREEN (PREMIER LANCEMENT)
TN Media Player étant un logiciel gratuit et open source distribué sans certificat de
signature commerciale payant, Windows Defender SmartScreen peut afficher « Windows a
protégé votre ordinateur » lors du premier lancement.
- Cliquez sur « Informations complémentaires » (« More info »), puis sur « Exécuter quand même » (« Run anyway »).
- L'application fonctionne 100 % hors ligne, sans télémétrie. Voir LICENSE, THIRD-PARTY-NOTICES.txt et PRIVACY.md.

## SOUTENIR LE DÉVELOPPEMENT (DON)
TN Media Player reste gratuit. Vos dons soutiennent son développement :
- Thaïlande : ouvrez À propos (F12) et scannez le QR code PromptPay.
- International : Ko-fi (carte ou PayPal) : https://ko-fi.com/babbtaotao

Merci d'utiliser TN Media Player !
