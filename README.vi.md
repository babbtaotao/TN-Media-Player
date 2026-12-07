# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

Phát triển bởi SUNTICHAI HOMFUNG
Liên hệ: babbtaotao@gmail.com

## GIỚI THIỆU
TN Media Player là trình phát âm thanh và video cho Windows được xây dựng bằng C#, WPF và .NET 10.
Phần mềm được thiết kế cho việc phát nhạc liên tục ổn định, quản lý nhiều danh sách phát,
lịch phát tự động, trình chiếu ảnh, sóng nhạc thời gian thực, mốc thời gian và phụ đề.

## BẮT ĐẦU NHANH
1. Chạy TNMediaPlayer.exe (bản đóng gói độc lập, không cần cài đặt .NET riêng).
2. Nhấn Ctrl+O để mở tệp hoặc Ctrl+Shift+O để thêm thư mục.
3. Chọn bài và nhấn Enter để phát, hoặc Space để phát/tạm dừng.
4. Nhấn F2 để mở Cài đặt và F1 để xem Trợ giúp & Phím tắt.

## ĐỊNH DẠNG HỖ TRỢ
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS, M2TS (cũng phụ thuộc vào codec có trên Windows).

## TÍNH NĂNG CHÍNH
- Phát liên tục ổn định với tính năng khôi phục khi sự cố và tự kết nối lại thiết bị âm thanh.
- Nhiều nhóm danh sách phát, chế độ MIX, phát tuần tự, đánh giá sao, mức ưu tiên, lượt phát và Smart Queue.
- Playlist Studio (F4) với cột tùy chỉnh, bấm tiêu đề cột để sắp xếp và đi tới bài đang phát.
- Chuẩn hóa âm lượng và hiệu ứng chuyển bài Crossfade tùy chỉnh.
- Trình chỉnh sửa siêu dữ liệu MP3 và ảnh bìa.
- Hẹn giờ báo thức, lịch phát nâng cao, hẹn giờ ngủ và thu nhỏ xuống khay hệ thống.
- Mốc thời gian, dấu trang (+ / B), điểm nhảy (J), thu phóng dòng thời gian và phụ đề SRT/VTT.
- Trình chiếu ảnh cùng nhạc, đặt làm hình nền và Slideshow Studio (F5: chế độ Detail siêu nhanh & bộ nhớ đệm Thumb).
- Bộ cân bằng âm thanh 10 băng tần và sóng nhạc WASAPI/FFT thật kèm EQ Watchdog tự phục hồi.
- Animation Overlay hỗ trợ PNG trong suốt, GIF động và chuỗi PNG kèm 2 mẫu tích hợp sẵn: Mèo nhảy & Đèn trời phát sáng.
- Độ trong suốt cửa sổ thật, Luôn ở trên cùng, toàn màn hình, chế độ mini, Minimal UI, lật gương, nảy màn hình và 2x2 / 3x3.
- Băng rôn Song Parade, pháo hoa khi hoàn tất hàng đợi, 60 giao diện và 14 ngôn ngữ.

LƯU TRỮ DANH SÁCH PHÁT
Vị trí chính: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
Vị trí dự phòng: cùng thư mục với TNMediaPlayer.exe\playlists_cache.json
Tự động giữ 9 bản sao lưu gần nhất khi thoát.

## PHÍM TẮT CHÍNH

```text
Space                 Phát / Tạm dừng
Shift+Space           Tạm dừng / Tiếp tục trình chiếu ảnh
Enter                 Phát bài đang chọn
Ctrl+S / X            Dừng phát và về đầu
Left / Right          Tua lùi / tiến 5 giây
Ctrl+Left / Right     Tua lùi / tiến 15 giây
Up / Down             Tăng / giảm âm lượng 1%
M                     Tắt / bật tiếng
PageUp / PageDown     Tăng / giảm tốc độ phát
Ctrl+O / Ctrl+Shift+O Mở tệp / Mở thư mục
Alt+R                 Tệp gần đây (Shift+1..9)
PrintScreen           Chụp ảnh màn hình
Ctrl+P                Mở / đóng ngăn Danh sách phát
F4 / Ctrl+Shift+P     Mở Playlist Studio
F5                    Mở / đóng Slideshow Studio
P                     Bật / tắt trình chiếu ảnh
Shift+P               Đổi độ trong suốt trình chiếu
[ / ]                 Giảm / tăng thời gian chuyển ảnh
Ctrl+Shift+W          Đặt ảnh hiện tại làm hình nền
Tab / Shift+Tab       Nhảy tới mốc thời gian tiếp / trước
+ / B                 Thêm dấu trang bắt đầu
J                     Thêm điểm nhảy (Jump Point)
Ctrl+J                Bật / tắt Jump Mode
Ctrl+K                Bật / tắt chế độ MIX
Ctrl+B / Alt+T        Mở / đóng ngăn Mốc thời gian
Ctrl++ / Ctrl+-       Thu phóng dòng thời gian (Ctrl+0 đặt lại)
Ctrl+U / Alt+U        Tải / bật tắt phụ đề
E / C / Q             Đổi kiểu / màu / preset EQ
Ctrl+E                Mở / đóng ngăn EQ
Shift+E / Shift+O     Đổi độ trong suốt EQ
F / F11               Toàn màn hình
Ctrl+M / Shift+M      Chế độ mini và đổi kích thước
T / S / O             Minimal UI / thanh trạng thái / độ trong suốt cửa sổ
H / V                 Lật ngang / Lật dọc
F6                    Chế độ nảy màn hình
Ctrl+H                Ẩn xuống khay hệ thống
Ctrl+D                Mở thêm một cửa sổ mới
Ctrl+Shift+C          Căn giữa cửa sổ
Ctrl+Shift+4 / 9      Vị trí 2x2 / 3x3
F1 / F2 / F3 / F12    Trợ giúp / Cài đặt / Hẹn giờ / Giới thiệu
L                     Đổi ngôn ngữ (Ctrl+1..0, Alt+1..4)

```

## LƯU Ý VỀ WINDOWS SMARTSCREEN (LẦN CHẠY ĐẦU TIÊN)
Vì TN Media Player là phần mềm mã nguồn mở miễn phí, không dùng chứng chỉ ký số thương mại
trả phí, Windows Defender SmartScreen có thể hiển thị "Windows protected your PC"
trong lần mở đầu tiên.
- Hãy bấm "More info" (Thông tin thêm), sau đó bấm "Run anyway" (Vẫn chạy).
- Ứng dụng chạy hoàn toàn ngoại tuyến (offline), không thu thập dữ liệu. Xem thêm trong
  LICENSE, THIRD-PARTY-NOTICES.txt và PRIVACY.md.

## ỦNG HỘ PHÁT TRIỂN (DONATE)
TN Media Player hoàn toàn miễn phí. Sự ủng hộ của bạn giúp dự án tiếp tục phát triển:
- Thái Lan: mở Giới thiệu (F12) và quét mã QR PromptPay.
- Quốc tế: Ko-fi (thẻ hoặc PayPal): https://ko-fi.com/babbtaotao

Cảm ơn bạn đã sử dụng TN Media Player!
