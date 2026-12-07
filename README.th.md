# TN MEDIA PLAYER
เวอร์ชัน 0.5 Early Access - Windows x64

พัฒนาโดย SUNTICHAI HOMFUNG
ติดต่อ: babbtaotao@gmail.com

## เกี่ยวกับโปรแกรม
TN Media Player คือโปรแกรมเล่นเพลงและวิดีโอสำหรับ Windows พัฒนาด้วย C#, WPF และ .NET 10
ออกแบบมาสำหรับการเปิดเพลงต่อเนื่องเป็นเวลานาน รองรับหลาย Playlist การตั้งเวลา Slideshow ภาพเพลง
กราฟเสียงจากสัญญาณจริง จุดคั่นเวลา ซับไตเติล และการปรับหน้าตาได้หลากหลาย

## เริ่มต้นใช้งาน
1. เปิด TNMediaPlayer.exe รุ่น Self-contained ไม่ต้องติดตั้ง .NET แยก
2. กด Ctrl+O เพื่อเปิดไฟล์ หรือ Ctrl+Shift+O เพื่อเพิ่มทั้งโฟลเดอร์
3. เลือกเพลงแล้วกด Enter หรือกด Space เพื่อเล่น/หยุดชั่วคราว
4. เปิด Settings ด้วย F2 และเปิดหน้าช่วยเหลือด้วย F1

## ไฟล์ที่รองรับ
รองรับไฟล์ทั่วไป เช่น MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS และ M2TS
ไฟล์วิดีโอบางชนิดอาจขึ้นอยู่กับ Codec ที่ติดตั้งใน Windows

## ความสามารถหลัก
- เล่นเพลงต่อเนื่อง พร้อม Playback Watchdog และระบบกู้อุปกรณ์เสียง
- หลายกลุ่ม Playlist, โหมด MIX, เล่นเรียงกลุ่ม, Rating, Priority, จำนวนรอบ และ Smart Queue
- Playlist Studio ปรับคอลัมน์และเลื่อนไปยังเพลงที่กำลังเล่น
- Volume Normalization และ Crossfade ที่ปรับเวลาได้
- แก้ไข Metadata และรูปปกของไฟล์ MP3
- ตั้งปลุก ตารางเวลาเล่นเพลง Sleep Timer, Fade-out และซ่อนใน System Tray
- จำตำแหน่งที่เล่นและกู้คืน Session หลังโปรแกรมปิดผิดปกติ
- Timestamp, Bookmark, Jump Point, Timeline Zoom และค้นหาซับไตเติลอัตโนมัติ
- รองรับซับไตเติล SRT/VTT และเลือกไฟล์ซับเองได้
- Slideshow ภาพเพลง, สุ่มภาพ, Crossfade, ความโปร่งใส, Wallpaper และ Slideshow Studio (โหมด Detail เปิดไวและแคชภาพย่อ Thumb)
- กราฟ EQ จาก WASAPI/FFT จริง ปรับ Preset, สี, ความโปร่งใส, ความสูง, ความกว้างเส้น และความเร็ว
- EQ Watchdog กู้กราฟที่นิ่งโดยไม่ต้องเริ่มเพลงใหม่
- Animation Overlay รองรับ PNG โปร่งใส, GIF Animation และ PNG แบบเลขลำดับ พร้อมตัวการ์ตูนแมวลายเทากระโดดและโคมลอยส่องสว่างที่ฝังอยู่ในโปรแกรม
- ความเร็วตัว Animation ปรับได้ตั้งแต่ 0.01x ถึง 25.0x
- แยก Movement Speed ออกจาก GIF Playback Speed โดย 1.0x ใช้เวลาของแต่ละเฟรมตามไฟล์ GIF ต้นฉบับ และลดได้ถึง 0.01x สำหรับ Slow Animation
- ระบบ Animation Overlay แยกออกจาก Dropdown รูปแบบ EQ โดยสมบูรณ์ เลือก GIF/PNG เปิด–ปิด และปรับขนาด ความเร็ว ความโปร่งใสได้จากหมวดตัวเด้งโดยตรง (ค่าเริ่มต้น 100%)
- ตัว Animation เดินและเด้งเต็มขอบพื้นที่ภาพ ไม่ถูกจำกัดด้วยค่าความสูงของกราฟ EQ
- ความโปร่งใสของกราฟ EQ และ Animation แยกจากกันโดยสมบูรณ์ เช่น EQ 10% พร้อมมะพร้าว 100% ได้
  เช่น pic01.png, pic02.png, pic03.png ในโฟลเดอร์เดียวกัน จะเล่นเป็นเฟรม Animation
- ความโปร่งใสหน้าต่าง, Always on Top, Fullscreen, Mini Mode, Minimal UI, สะท้อนภาพ,
  เด้งรอบจอ, Quad View 2x2 และ Nine View 3x3
- Song Parade และเอฟเฟกต์ฉลองเมื่อเล่น Playlist ครบรอบ
- ธีมและหน้าตาหลายภาษา
- แคปภาพหน้าจอและประวัติไฟล์ที่เพิ่งเปิด

## การเก็บและกู้คืน PLAYLIST
ตำแหน่งหลัก:
%LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json

ตำแหน่งฉุกเฉิน:
โฟลเดอร์เดียวกับ TNMediaPlayer.exe\playlists_cache.json

ปกติโปรแกรมใช้ Local AppData หากเขียนไม่ได้ เช่น Drive C: เต็ม โปรแกรมจะพยายามบันทึกข้างไฟล์ .exe
เมื่อปิดโปรแกรมจะเก็บ Backup ล่าสุด 9 รุ่น ชื่อ playlists_cache_backup_YYYYMMDD_HHMMSS.json
ถ้าไฟล์หลักหายหรือเสีย โปรแกรมจะอ่าน Backup ล่าสุดที่ยังสมบูรณ์ และแจ้งเตือนบนหน้าจอว่าได้กู้คืนแล้ว

ที่ Settings > Playlist Storage & Recovery จะแสดงพาธที่กำลังใช้งาน มีปุ่มเปิดโฟลเดอร์ และปุ่ม Browse
เพื่อเลือกไฟล์ Playlist cache JSON ด้วยตัวเอง

ไฟล์ JSON เก็บเพียงพาธอ้างอิงไฟล์เพลง ไม่ได้บรรจุเพลงไว้ภายใน หากเพลงถูกย้ายหรือลบ โปรแกรมจะไม่สามารถ
เรียกเพลงนั้นกลับมาได้จนกว่าพาธไฟล์จะถูกต้อง

## ปุ่มลัดคีย์บอร์ด

```text

การเล่นเพลง
Space                 เล่น / หยุดชั่วคราว
Shift+Space           หยุด / เล่น Slideshow ต่อ
Enter                 เล่นเพลงที่เลือกใน Playlist
Ctrl+S หรือ X         หยุดเล่นและกลับไปต้นไฟล์
Left / Right          กรอถอยหลัง / เดินหน้า 5 วินาที
Ctrl+Left / Right     กรอถอยหลัง / เดินหน้า 15 วินาที
Up / Down             เพิ่ม / ลดเสียงครั้งละ 1%
M                     ปิด / เปิดเสียง
Page Up / Page Down   เพิ่ม / ลดความเร็วการเล่น

เปิดไฟล์และสื่อล่าสุด
Ctrl+O                เปิดไฟล์มีเดีย
Ctrl+Shift+O          เปิดโฟลเดอร์มีเดีย
Alt+R                 เปิดเมนูสื่อล่าสุด
Shift+1 ... Shift+9   เล่นสื่อล่าสุดลำดับ 1 ... 9
Ctrl+Delete           ล้างประวัติสื่อล่าสุด
PrintScreen           บันทึกภาพหน้าจอ

Playlist
Ctrl+P                เปิด / ปิดลิ้นชัก Playlist
F4 หรือ Ctrl+Shift+P เปิด Playlist Studio
F6                    เปิด / ปิดโหมดเด้งไปทั่วหน้าจอ
Ctrl+K                เปิด / ปิดโหมด MIX ข้าม Playlist
Ctrl+A                เลือกเพลงทั้งหมดเมื่อ Playlist ทำงานอยู่
Shift/Ctrl+Click       เลือกเพลงหลายรายการ
Delete                ลบเพลงที่เลือกออกจาก Playlist
I                     เปิดข้อมูลเพลงที่เลือก
R                     รีเซ็ตจำนวนรอบของเพลงที่เลือก

จุดคั่นเวลาและ Timeline
Tab                   ไป Timestamp ถัดไป
Shift+Tab             ย้อน Timestamp ก่อนหน้า
+ หรือ B              เพิ่ม Bookmark / จุดเริ่ม
J                     เพิ่ม Jump Point
Ctrl+J                เปิด / ปิด Jump Mode (ค่าเริ่มต้นเปิด)
                      เปิด: ถึง Jump Point แล้วข้ามไป Timestamp ถัดไปทันที
                      ปิด: Normal Playback เล่นผ่านทุกจุดตามเวลาปกติ
Ctrl+B หรือ Alt+B     เปิด / ปิดลิ้นชัก Times
Alt+T                 เปิด / ปิดลิ้นชัก Times
Alt++                 เปิด / ปิดลิ้นชัก Times
Ctrl++ / Ctrl+-       ขยาย / ย่อ Timeline
Ctrl+Z                คืนขนาด Timeline

ซับไตเติล
Ctrl+U                เลือกไฟล์ซับไตเติล
Alt+U                 เปิด / ปิดการแสดงซับไตเติล

EQ และกราฟเสียง
E                     วนรูปแบบกราฟ EQ
Ctrl+E                เปิด / ปิดแผง EQ
Shift+E หรือ Shift+O วนความโปร่งใสกราฟ EQ
C                     วนชุดสี EQ
Q                     วน Preset เสียง EQ

Slideshow
P                     เปิด / ปิด Slideshow
Alt+P หรือ Alt+S      เปิด / ปิดลิ้นชัก Slides
Shift+P               วนความโปร่งใส Slideshow
[ / ]                 ลด / เพิ่มช่วงเวลาเปลี่ยนภาพ
Ctrl+Shift+W          ตั้งภาพ Slideshow ปัจจุบันเป็น Wallpaper
F5                    เปิด / ปิด Slideshow Studio

หน้าต่างและการแสดงผล
F หรือ F11            Fullscreen
Escape                ปิดหน้าต่างย่อย ออกจาก Fullscreen หรือ Mini Mode
Ctrl+M                เข้า Mini Mode และวนขนาด Mini เมื่ออยู่ในโหมดแล้ว
Ctrl+Shift+M          เปิด / ปิด Mini Mode โดยตรง
Shift+M               เข้า Mini Mode หรือวนขนาด Mini
T                     เปิด / ปิด Minimal UI
S                     แสดง / ซ่อน Status Bar ด้านล่าง
Ctrl+T                อยู่หน้าสุดเสมอ
O                     วนความโปร่งใสหน้าต่าง
Ctrl+MouseWheel       ปรับความโปร่งใสหน้าต่างอย่างละเอียด
H                     สะท้อนภาพแนวนอน
V                     สะท้อนภาพแนวตั้ง
Ctrl+H                ซ่อนลง System Tray
Ctrl+D                เปิดโปรแกรมเพิ่มอีกหนึ่งหน้าต่าง
Ctrl+Shift+C          ย้ายหน้าต่างมาอยู่กลางจอปัจจุบัน
Ctrl+Shift+4          วนตำแหน่ง Quad View 2x2
Ctrl+Shift+9          วนตำแหน่ง Nine View 3x3

หน้าต่างคำสั่งและภาษา
F1                    หน้าช่วยเหลือและปุ่มลัด
F2                    Settings
F3                    ตั้งเวลาและ Sleep Timer
F12                   เกี่ยวกับโปรแกรมและ Donate
L                     วนภาษาของโปรแกรม
Ctrl+1 ... Ctrl+0     เลือก EN, TH, JA, ZH, ES, FR, DE, RU, PT, KO
Alt+1 ... Alt+4       เลือก IT, AR, HI, VI

```

## คำแนะนำกรณี WINDOWS SMARTSCREEN แจ้งเตือนตอนเปิดครั้งแรก
เนื่องจากโปรแกรมเป็น Freeware ที่เปิดเผยซอร์สโค้ด (ไม่ได้ซื้อใบรับรอง Code Signing เชิงพาณิชย์)
Windows Defender SmartScreen อาจแสดงหน้าต่างแจ้งเตือน "Windows protected your PC"
เมื่อเปิดใช้งานครั้งแรก:
- ให้คลิกคำว่า "More info" (ข้อมูลเพิ่มเติม) แล้วกดปุ่ม "Run anyway" (เรียกใช้งานต่อไป)
- โปรแกรมทำงานแบบออฟไลน์ 100% ไม่มีการเก็บข้อมูลหรือส่งข้อมูลออกเน็ต
  ดูรายละเอียดเพิ่มเติมได้ในไฟล์ LICENSE, THIRD-PARTY-NOTICES.txt และ PRIVACY.md

## ร่วมสนับสนุนผู้พัฒนา (DONATE)
TN Media Player ยังคงเปิดให้ใช้ฟรี เงินสนับสนุนช่วยเป็นกำลังใจในการพัฒนาต่อ
- ประเทศไทย: กด F12 แล้วสแกน QR PromptPay ด้วยแอปธนาคารไทย
- ทั่วโลก: Ko-fi รองรับบัตรและ PayPal: https://ko-fi.com/babbtaotao

ขอบคุณที่ใช้งาน TN Media Player ครับผม
