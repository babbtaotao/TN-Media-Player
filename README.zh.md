# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

开发者: SUNTICHAI HOMFUNG
联系方式: babbtaotao@gmail.com

关于程序 (ABOUT)
TN Media Player 是一款基于 C#、WPF 和 .NET 10 开发的 Windows 音视频播放器，
专为长时间稳定播放、多播放列表管理、定时任务、音乐幻灯片、实时音频频谱、
时间戳标记、字幕及丰富显示模式而设计。

快速上手 (GETTING STARTED)
1. 直接运行 TNMediaPlayer.exe（独立打包版本无需额外安装 .NET）。
2. 按 Ctrl+O 打开媒体文件，或按 Ctrl+Shift+O 添加整个文件夹。
3. 选中曲目按 Enter 播放，按 Space 播放/暂停。
4. 按 F2 打开设置，按 F1 查看帮助与快捷键。

## 支持格式
支持 MP3、WAV、FLAC、M4A、MP4、MKV、AVI、WMV、WEBM、TS、MTS、M2TS 等常见音视频格式
（实际播放能力也取决于 Windows 已安装的解码器）。

## 主要功能
- 长时间稳定播放，支持断点续播与音频输出设备断开自动重连恢复
- 多分组播放列表、跨列表 MIX 混音、顺序分组、星级评分、优先级、播放次数与 Smart Queue 智能队列
- Playlist Studio (F4)：支持自定义显示列、列头点击排序与定位当前播放曲目
- 音量标准化与可调 Crossfade 淡入淡出
- MP3 元数据与封面编辑器
- 闹钟定时、高级计划任务、睡眠定时、音量渐弱及系统托盘隐藏
- 播放位置记忆与断电/崩溃恢复
- 时间戳、书签 (+ / B)、跳转点 (J)、高精度时间轴缩放及自动字幕检测 (SRT/VTT)
- 音乐照片幻灯片、随机播放、交叉淡入淡出、透明度、设为桌面壁纸与 Slideshow Studio (F5：极速 Detail 列表与本地 Thumb 缩略图缓存)
- 真实 WASAPI / FFT 频谱可视化（预设、配色、透明度、高度、线宽、动画速度）与 EQ 看门狗自动恢复
- Animation Overlay 动画悬浮层：支持透明 PNG、GIF 动图和序列帧 PNG，内置“跳跃小猫”与“发光天灯”两款 GIF 动画
- 移动速度 (0.01x–25.0x) 与 GIF 帧播放速度独立可调，透明度与 EQ 互不干扰
- 窗口透视透明、始终置顶、全屏、迷你模式、极简模式、镜像翻转、屏幕弹跳、2x2 四分屏与 3x3 九分屏定位
- Song Parade 飘屏歌名横幅与队列完成烟花特效
- 60 款主题（30 深色 + 30 浅色）与 14 种语言界面
- 屏幕截图保存与最近播放历史

播放列表存储与恢复
主路径: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
备用路径: TNMediaPlayer.exe 同级目录\playlists_cache.json
程序关闭时自动保留最近 9 个备份文件，主文件异常时将自动恢复最新可用备份。

## 常用快捷键

```text
Space                 播放 / 暂停
Shift+Space           暂停 / 恢复幻灯片
Enter                 播放选中曲目
Ctrl+S / X            停止播放并回到开头
Left / Right          快退 / 快进 5 秒
Ctrl+Left / Right     快退 / 快进 15 秒
Up / Down             音量 +1% / -1%
M                     静音 / 取消静音
PageUp / PageDown     加快 / 减慢播放速度
Ctrl+O / Ctrl+Shift+O 打开媒体文件 / 添加文件夹
Alt+R                 最近播放菜单 (Shift+1..9)
PrintScreen           保存屏幕截图
Ctrl+P                打开 / 关闭播放列表抽屉
F4 / Ctrl+Shift+P     打开 Playlist Studio 窗口
F5                    打开 / 关闭 Slideshow Studio 窗口
P                     开启 / 关闭幻灯片
Shift+P               切换幻灯片透明度
[ / ]                 减少 / 增加幻灯片切换间隔
Ctrl+Shift+W          将当前幻灯片图片设为壁纸
Tab / Shift+Tab       跳转到下一 / 上一时间戳
+ / B                 添加起始书签
J                     添加跳转点 (Jump Point)
Ctrl+J                开启 / 关闭跳转模式 (Jump Mode)
Ctrl+K                切换跨列表 MIX 模式
Ctrl+B / Alt+T        打开 / 关闭时间戳抽屉
Ctrl++ / Ctrl+-       时间轴放大 / 缩小 (Ctrl+0 重置)
Ctrl+U / Alt+U        加载字幕 / 显示或隐藏字幕
E / C / Q             切换 EQ 样式 / 配色 / 音效预设
Ctrl+E                打开 / 关闭 EQ 面板
Shift+E / Shift+O     切换 EQ 透明度
F / F11               全屏切换
Ctrl+M / Shift+M      进入迷你模式并循环切换尺寸
T / S / O             极简界面 / 状态栏 / 窗口透明度
H / V                 水平镜像 / 垂直镜像
F6                    切换屏幕弹跳模式
Ctrl+H                隐藏到系统托盘
Ctrl+D                多开一个播放器窗口
Ctrl+Shift+C          窗口居中
Ctrl+Shift+4 / 9      循环切换 2x2 / 3x3 窗口位置
F1 / F2 / F3 / F12    帮助 / 设置 / 定时 / 关于与赞助
L                     切换语言 (Ctrl+1..0, Alt+1..4)

```

## 关于 WINDOWS SMARTSCREEN 警告（首次启动）
由于 TN Media Player 是未购买商业代码签名证书的免费开源软件，首次运行 .exe 时，
Windows Defender SmartScreen 可能会弹出“Windows 已保护你的电脑”提示。
- 请点击“详细信息 (More info)”，然后点击“仍要运行 (Run anyway)”。
- 本软件 100% 离线运行，无任何遥测或数据上传。详情请参阅 LICENSE、
  THIRD-PARTY-NOTICES.txt 与 PRIVACY.md。

## 支持开发 (DONATE)
TN Media Player 永久免费使用，您的赞助将帮助项目持续更新：
- 泰国地区: 按 F12 打开关于窗口，使用泰国银行 App 扫描 PromptPay 二维码。
- 全球支持: Ko-fi (支持银行卡与 PayPal): https://ko-fi.com/babbtaotao

感谢使用 TN Media Player！
