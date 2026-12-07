# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Desarrollado por SUNTICHAI HOMFUNG
Contacto: babbtaotao@gmail.com

## ACERCA DE
TN Media Player es un reproductor de audio y video para Windows desarrollado con C#, WPF y .NET 10.
Está diseñado para reproducción continua, múltiples listas, sesiones programadas, presentaciones de fotos,
visualizador de audio en tiempo real, marcas de tiempo, subtítulos y modos de ventana flexibles.

## PRIMEROS PASOS
1. Ejecuta TNMediaPlayer.exe. La versión autónoma no requiere instalar .NET por separado.
2. Usa Ctrl+O para abrir archivos o Ctrl+Shift+O para añadir una carpeta.
3. Selecciona una pista y pulsa Enter, o Space para reproducir/pausar.
4. Pulsa F2 para Configuración y F1 para Ayuda y atajos.

## FORMATOS COMPATIBLES
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS y M2TS (según los códecs disponibles en Windows).

## FUNCIONES PRINCIPALES
- Reproducción estable de larga duración con recuperación tras fallos y reconexión automática de audio.
- Múltiples listas de reproducción, modo MIX, grupos secuenciales, estrellas, prioridad, conteo y Smart Queue.
- Playlist Studio (F4) con columnas configurables, ordenación al hacer clic y salto a la pista actual.
- Normalización de volumen y Crossfade ajustable.
- Editor de metadatos MP3 y carátulas.
- Alarmas, sesiones programadas, temporizador de apagado y bandeja del sistema.
- Marcas de tiempo, favoritos (+ / B), puntos de salto (J), zoom de línea temporal y subtítulos SRT/VTT.
- Presentación de fotos con música, mezcla, fundido, fondo de pantalla y Slideshow Studio (F5: vista Detail rápida y caché Thumb).
- Ecualizador real de 10 bandas y visualizador WASAPI/FFT con EQ Watchdog.
- Animation Overlay para PNG transparentes, GIF animados y secuencias PNG, con Gato Atigrado y Farolillo Celeste integrados.
- Transparencia real, Siempre visible, pantalla completa, modo mini, UI mínima, espejo, rebote y vistas 2x2 / 3x3.
- Banner Song Parade, fuegos artificiales al completar la cola, 60 temas y 14 idiomas.

## ALMACENAMIENTO DE LISTAS
Ubicación principal: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Ubicación de respaldo: misma carpeta que TNMediaPlayer.exe\playlists_cache.json
Conserva automáticamente hasta 9 copias de seguridad recientes al cerrar.

## ATAJOS DE TECLADO PRINCIPALES

```text
Space                 Reproducir / pausar
Shift+Space           Pausar / reanudar presentación
Enter                 Reproducir pista seleccionada
Ctrl+S / X            Detener y volver al inicio
Left / Right          Retroceder / avanzar 5 s
Ctrl+Left / Right     Retroceder / avanzar 15 s
Up / Down             Subir / bajar volumen 1%
M                     Silenciar
PageUp / PageDown     Aumentar / reducir velocidad
Ctrl+O / Ctrl+Shift+O Abrir archivo / carpeta
Alt+R                 Medios recientes (Shift+1..9)
PrintScreen           Captura de pantalla
Ctrl+P                Abrir / cerrar panel de lista
F4 / Ctrl+Shift+P     Abrir Playlist Studio
F5                    Abrir / cerrar Slideshow Studio
P                     Iniciar / detener presentación
Shift+P               Cambiar opacidad de presentación
[ / ]                 Ajustar intervalo de presentación
Ctrl+Shift+W          Usar imagen actual como fondo de pantalla
Tab / Shift+Tab       Ir a la marca siguiente / anterior
+ / B                 Añadir marcador inicial
J                     Añadir punto de salto
Ctrl+J                Activar / desactivar Jump Mode
Ctrl+K                Activar / desactivar modo MIX
Ctrl+B / Alt+T        Abrir / cerrar panel de marcas
Ctrl++ / Ctrl+-       Zoom de línea temporal (Ctrl+0 restablecer)
Ctrl+U / Alt+U        Cargar / alternar subtítulos
E / C / Q             Cambiar estilo / color / preset de EQ
Ctrl+E                Abrir / cerrar panel EQ
Shift+E / Shift+O     Opacidad del gráfico EQ
F / F11               Pantalla completa
Ctrl+M / Shift+M      Modo mini y cambio de tamaño
T / S / O             UI mínima / barra de estado / opacidad de ventana
H / V                 Espejo horizontal / vertical
F6                    Modo rebote en pantalla
Ctrl+H                Ocultar en bandeja del sistema
Ctrl+D                Abrir otra instancia
Ctrl+Shift+C          Centrar ventana
Ctrl+Shift+4 / 9      Posiciones 2x2 / 3x3
F1 / F2 / F3 / F12    Ayuda / Configuración / Temporizador / Acerca de
L                     Cambiar idioma (Ctrl+1..0, Alt+1..4)

```

## AVISO DE WINDOWS SMARTSCREEN (PRIMER INICIO)
Como TN Media Player es software gratuito y de código abierto sin certificado de firma
comercial de pago, Windows Defender SmartScreen puede mostrar "Windows protegió su PC"
al ejecutarlo por primera vez.
- Haz clic en "Más información" ("More info") y luego en "Ejecutar de todas formas" ("Run anyway").
- Funciona 100 % sin conexión y sin telemetría. Consulta LICENSE, THIRD-PARTY-NOTICES.txt y PRIVACY.md.

## DONAR / APOYAR EL DESARROLLO
TN Media Player es gratuito. Tus donaciones ayudan a continuar el desarrollo:
- Tailandia: abre Acerca de (F12) y escanea el código QR PromptPay.
- Internacional: Ko-fi (tarjeta o PayPal): https://ko-fi.com/babbtaotao

¡Gracias por usar TN Media Player!
