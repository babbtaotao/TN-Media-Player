# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

開発者: SUNTICHAI HOMFUNG
連絡先: babbtaotao@gmail.com

## 概要 (ABOUT)
TN Media Player は、C#、WPF、.NET 10 で構築された Windows 用のオーディオ・ビデオプレーヤーです。
長時間の連続再生、複数のプレイリスト、スケジュール再生、音楽スライドショー、
リアルタイム音声ビジュアライザー、タイムスタンプ、字幕、多彩な表示モードに対応しています。

## はじめに (GETTING STARTED)
1. TNMediaPlayer.exe を実行します。自己完結型リリースのため、別途 .NET のインストールは不要です。
2. Ctrl+O でメディアファイルを開くか、Ctrl+Shift+O でフォルダーを追加します。
3. 曲を選択して Enter で再生、Space で再生／一時停止します。
4. F2 で設定画面、F1 でヘルプとショートカット一覧を開けます。

## 対応メディア形式
MP3、WAV、FLAC、M4A、MP4、MKV、AVI、WMV、WEBM、TS、MTS、M2TS などの一般的な形式に対応。
（再生可否は Windows 上で利用可能なコーデックにも依存します）

## 主な機能
- 再生復旧・オーディオ出力デバイス自動復旧による安定した長時間再生
- マルチプレイリスト、MIX モード、順番再生、星評価、優先度、再生回数、Smart Queue
- 列表示・並べ替え・再生中トラック移動が可能な Playlist Studio (F4)
- 音量ノーマライズと調整可能なクロスフェード
- MP3 メタデータおよびカバー画像エディター
- アラーム予約、スケジュール再生、スリープタイマー、フェードアウト、システムトレイ対応
- 再生位置の復元とクラッシュ／セッション復旧
- タイムスタンプ、ブックマーク (+ / B)、ジャンプポイント (J)、タイムライン拡大、字幕自動検出
- SRT / VTT 字幕および手動読み込み対応
- 音楽フォトスライドショー、シャッフル、クロスフェード、透明度、壁紙設定、Slideshow Studio (F5: 高速 Detail 表示と Thumb キャッシュ対応)
- 本格的な WASAPI / FFT リアルタイム EQ ビジュアライザー（プリセット、色、透明度、高さ、線幅、速度）
- 停止したビジュアライザーを曲を止めずに復旧する EQ Watchdog
- 透過 PNG、アニメーション GIF、連番 PNG 対応の Animation Overlay（内蔵トラ猫ジャンプ & 光るスカイランタン GIF 搭載）
- 移動速度 (0.01x〜25.0x) と GIF フレーム再生速度 (0.01x〜) を個別に調整可能、透明度も EQ と独立設定
- ウィンドウ透過、常に最前面、全画面、ミニモード、Minimal UI、反転表示、スクリーンバウンス、2x2 / 3x3 分割配置
- Song Parade バナーおよびキュー完了時の花火エフェクト
- 60 種類のテーマ（ダーク 30 + ライト 30）と 14 言語の多言語 UI
- スクリーンショット保存および最近の再生履歴

## プレイリストの保存と復旧
通常保存先: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
緊急保存先: TNMediaPlayer.exe と同じフォルダー\playlists_cache.json
終了時に最新 9 世代のバックアップを自動保持し、破損時は最新の有効なバックアップから自動復旧します。

## 主なキーボードショートカット

```text
Space                 再生 / 一時停止
Shift+Space           スライドショー一時停止 / 再開
Enter                 選択中の曲を再生
Ctrl+S / X            停止して先頭に戻る
Left / Right          5秒戻る / 5秒進む
Ctrl+Left / Right     15秒戻る / 15秒進む
Up / Down             音量 +1% / -1%
M                     ミュート / 解除
PageUp / PageDown     再生速度を上げる / 下げる
Ctrl+O                メディアファイルを開く
Ctrl+Shift+O          フォルダーを開く
Alt+R                 最近のメディア (Shift+1..9)
PrintScreen           スクリーンショット保存
Ctrl+P                プレイリストドロワー開閉
F4 / Ctrl+Shift+P     Playlist Studio を開く
F5                    Slideshow Studio を開く / 閉じる
P                     スライドショー開始 / 停止
Shift+P               スライドショー透明度切替
[ / ]                 スライドショー間隔短縮 / 延長
Ctrl+Shift+W          現在のスライドショー画像を壁紙に設定
Tab / Shift+Tab       次 / 前のタイムスタンプへジャンプ
+ / B                 ブックマーク追加
J                     ジャンプポイント追加
Ctrl+J                Jump Mode オン / オフ
Ctrl+K                クロスプレイリスト MIX モード切替
Ctrl+B / Alt+T        タイムスタンプドロワー開閉
Ctrl++ / Ctrl+-       タイムライン拡大 / 縮小 (Ctrl+0 でリセット)
Ctrl+U / Alt+U        字幕読込 / 表示切替
E / C / Q             EQ スタイル / カラー / プリセット切替
Ctrl+E                EQ ドロワー開閉
Shift+E / Shift+O     EQ グラフ透明度切替
F / F11               全画面切替
Ctrl+M / Shift+M      ミニモード開始・サイズ循環切替
T / S / O             Minimal UI / ステータスバー / ウィンドウ透明度
H / V                 左右反転 / 上下反転
F6                    スクリーンバウンス切替
Ctrl+H                システムトレイに隠す
Ctrl+D                別ウィンドウで複製起動
Ctrl+Shift+C          モニター中央に配置
Ctrl+Shift+4 / 9      2x2 Quad / 3x3 Nine 配置切替
F1 / F2 / F3 / F12    ヘルプ / 設定 / タイマー / バージョン情報・寄付
L                     表示言語を切り替え (Ctrl+1..0, Alt+1..4)

```

## WINDOWS SMARTSCREEN の警告について（初回起動時）
TN Media Player は商用コード署名証明書を持たない無料のオープンソースソフトウェアのため、
初回起動時に Windows Defender SmartScreen が「Windows によって PC が保護されました」
と表示する場合があります。
- 「詳細情報 (More info)」をクリックし、「実行 (Run anyway)」をクリックしてください。
- 本アプリは 100% オフラインで動作し、データ収集や通信は行いません。
  詳細は LICENSE、THIRD-PARTY-NOTICES.txt、PRIVACY.md をご確認ください。

## 開発支援 (DONATE)
TN Media Player は無料です。ご支援は今後の開発継続に役立ちます。
- タイ国内: F12 (About) を開き、タイの銀行アプリで PromptPay QR をスキャンしてください。
- 海外・全世界: Ko-fi (カード / PayPal): https://ko-fi.com/babbtaotao

ご利用ありがとうございます！
