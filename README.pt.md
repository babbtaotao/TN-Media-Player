# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Desenvolvido por SUNTICHAI HOMFUNG
Contato: babbtaotao@gmail.com

## SOBRE
TN Media Player é um reprodutor de áudio e vídeo para Windows desenvolvido com C#, WPF e .NET 10.
Foi projetado para reprodução contínua confiável, múltiplas playlists, sessões agendadas,
apresentações de fotos, visualizador de áudio em tempo real, marcações de tempo e legendas.

## PRIMEIROS PASSOS
1. Execute TNMediaPlayer.exe (versão autônoma, não exige instalação separada do .NET).
2. Use Ctrl+O para abrir arquivos ou Ctrl+Shift+O para adicionar uma pasta.
3. Selecione uma faixa e pressione Enter, ou Space para reproduzir/pausar.
4. Pressione F2 para Configurações e F1 para Ajuda e atalhos.

## FORMATOS SUPORTADOS
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS e M2TS (conforme codecs do Windows).

## PRINCIPAIS RECURSOS
- Reprodução estável de longa duração com recuperação de falhas e reconexão de dispositivo de áudio.
- Múltiplas playlists, modo MIX, grupos sequenciais, estrelas, prioridade, contagem e Smart Queue.
- Playlist Studio (F4) com colunas configuráveis, ordenação por cabeçalho e localização da faixa atual.
- Normalização de volume e Crossfade ajustável.
- Editor de metadados MP3 e capa do álbum.
- Alarmes, sessões agendadas, timer de suspensão e bandeja do sistema.
- Marcações de tempo, favoritos (+ / B), pontos de salto (J), zoom da linha do tempo e legendas SRT/VTT.
- Apresentação de fotos com música, papel de parede e Slideshow Studio (F5: modo Detail rápido e cache Thumb).
- Equalizador de 10 bandas e visualizador WASAPI/FFT real com EQ Watchdog.
- Animation Overlay (PNG transparente, GIF animado e sequências PNG) com Gato Malhado e Lanterna Celeste integrados.
- Transparência real, Sempre no topo, tela cheia, modo mini, UI mínima, espelho, salto na tela e 2x2 / 3x3.
- Banner Song Parade, fogos ao fim da fila, 60 temas e 14 idiomas.

## ARMAZENAMENTO DE PLAYLISTS
Local principal: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Local de emergência: mesma pasta de TNMediaPlayer.exe\playlists_cache.json
Mantém automaticamente os últimos 9 backups ao fechar.

## ATALHOS DE TECLADO PRINCIPAIS

```text
Space                 Reproduzir / pausar
Shift+Space           Pausar / retomar apresentação
Enter                 Reproduzir item selecionado
Ctrl+S / X            Parar e voltar ao início
Left / Right          Voltar / avançar 5 s
Ctrl+Left / Right     Voltar / avançar 15 s
Up / Down             Aumentar / diminuir volume 1%
M                     Silenciar / ativar som
PageUp / PageDown     Aumentar / diminuir velocidade
Ctrl+O / Ctrl+Shift+O Abrir arquivo / pasta
Alt+R                 Mídias recentes (Shift+1..9)
PrintScreen           Capturar tela
Ctrl+P                Abrir / fechar painel Playlist
F4 / Ctrl+Shift+P     Abrir Playlist Studio
F5                    Abrir / fechar Slideshow Studio
P                     Iniciar / parar apresentação
Shift+P               Opacidade da apresentação
[ / ]                 Intervalo da apresentação
Ctrl+Shift+W          Definir imagem atual como papel de parede
Tab / Shift+Tab       Próxima marcação / anterior
+ / B                 Adicionar marcador inicial
J                     Adicionar ponto de salto
Ctrl+J                Alternar Jump Mode
Ctrl+K                Alternar modo MIX
Ctrl+B / Alt+T        Abrir / fechar painel de marcações
Ctrl++ / Ctrl+-       Zoom da linha do tempo (Ctrl+0 redefinir)
Ctrl+U / Alt+U        Carregar / alternar legendas
E / C / Q             Estilo / cor / predefinição de EQ
Ctrl+E                Abrir / fechar painel EQ
Shift+E / Shift+O     Opacidade do gráfico EQ
F / F11               Tela cheia
Ctrl+M / Shift+M      Modo mini e alternar tamanhos
T / S / O             UI mínima / barra de status / opacidade da janela
H / V                 Espelho horizontal / vertical
F6                    Modo salto na tela
Ctrl+H                Ocultar na bandeja do sistema
Ctrl+D                Abrir outra instância
Ctrl+Shift+C          Centralizar janela
Ctrl+Shift+4 / 9      Posições 2x2 / 3x3
F1 / F2 / F3 / F12    Ajuda / Configurações / Timer / Sobre
L                     Trocar idioma (Ctrl+1..0, Alt+1..4)

```

## AVISO DO WINDOWS SMARTSCREEN (PRIMEIRA EXECUÇÃO)
Como o TN Media Player é um software gratuito e de código aberto distribuído sem
certificado comercial pago de assinatura de código, o Windows Defender SmartScreen
pode exibir "O Windows protegeu o computador" na primeira execução.
- Clique em "Mais informações" ("More info") e depois em "Executar assim mesmo" ("Run anyway").
- O aplicativo funciona 100% offline e sem telemetria. Veja LICENSE, THIRD-PARTY-NOTICES.txt e PRIVACY.md.

## APOIAR O DESENVOLVIMENTO (DONATE)
TN Media Player continua gratuito. Doações ajudam a continuar o desenvolvimento:
- Tailândia: abra Sobre (F12) e escaneie o QR PromptPay.
- Mundial: Ko-fi (cartão ou PayPal): https://ko-fi.com/babbtaotao

Obrigado por usar o TN Media Player!
