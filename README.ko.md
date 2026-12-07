# TN MEDIA PLAYER
Version 0.5 Early Access - Windows x64

개발자: SUNTICHAI HOMFUNG
연락처: babbtaotao@gmail.com

프로그램 소개 (ABOUT)
TN Media Player는 C#, WPF, .NET 10으로 개발된 Windows용 오디오·비디오 플레이어입니다.
장시간 안정적 재생, 다중 재생목록, 예약 재생, 음악 슬라이드쇼, 실시간 오디오 시각화,
타임스탬프, 자막 및 다양한 화면 모드를 지원합니다.

시작하기 (GETTING STARTED)
1. TNMediaPlayer.exe를 실행하세요 (자체 포함 빌드로 별도 .NET 설치 불필요).
2. Ctrl+O로 파일을 열거나 Ctrl+Shift+O로 폴더를 추가합니다.
3. 트랙 선택 후 Enter로 재생, Space로 재생/일시정지합니다.
4. F2는 설정, F1은 도움말 및 단축키입니다.

## 지원 형식
MP3, WAV, FLAC, M4A, MP4, MKV, AVI, WMV, WEBM, TS, MTS, M2TS 등 지원
(실제 재생은 Windows에 설치된 코덱에 따라 달라질 수 있습니다)

## 주요 기능
- 재생 복구 및 오디오 장치 자동 재연결을 통한 안정적인 장시간 재생
- 다중 재생목록, MIX 모드, 순차 재생, 별점, 우선순위, 재생 횟수 및 Smart Queue
- 열 표시/정렬/현재 곡 이동을 지원하는 Playlist Studio (F4)
- 볼륨 평준화 및 조절 가능한 크로스페이드
- MP3 메타데이터 및 앨범 아트 편집기
- 알람 예약, 스케줄 재생, 취침 타이머 및 시스템 트레이 지원
- 타임스탬프, 북마크 (+ / B), 점프 지점 (J), 타임라인 확대 및 SRT/VTT 자막
- 음악 사진 슬라이드쇼, 배경화면 설정, Slideshow Studio (F5: 빠른 Detail 보기 및 Thumb 캐시)
- 실제 WASAPI/FFT 10밴드 EQ 시각화 및 EQ Watchdog 자동 복구
- 투명 PNG, GIF, 연번 PNG를 지원하는 Animation Overlay (내장 점프 고양이 & 빛나는 풍등 GIF 포함)
- 창 투명도, 항상 위에 표시, 전체 화면, 미니 모드, Minimal UI, 반전, 화면 바운스 및 2x2 / 3x3 배치
- Song Parade 배너, 대기열 완료 불꽃놀이, 60개 테마 및 14개 언어 지원

재생목록 저장 및 복구
기본 위치: %LOCALAPPDATA%\TNMediaPlayer\playlists_cache.json
비상 위치: TNMediaPlayer.exe와 같은 폴더\playlists_cache.json
종료 시 최근 9개 백업을 자동 보관합니다.

## 주요 단축키

```text
Space                 재생 / 일시정지
Shift+Space           슬라이드쇼 일시정지 / 재개
Enter                 선택한 항목 재생
Ctrl+S / X            정지 및 처음으로 이동
Left / Right          5초 뒤로 / 앞으로
Ctrl+Left / Right     15초 뒤로 / 앞으로
Up / Down             볼륨 +1% / -1%
M                     음소거 / 해제
PageUp / PageDown     재생 속도 증가 / 감소
Ctrl+O / Ctrl+Shift+O 파일 열기 / 폴더 열기
Alt+R                 최근 미디어 (Shift+1..9)
PrintScreen           스크린샷 저장
Ctrl+P                재생목록 패널 열기 / 닫기
F4 / Ctrl+Shift+P     Playlist Studio 열기
F5                    Slideshow Studio 열기 / 닫기
P                     슬라이드쇼 시작 / 중지
Shift+P               슬라이드쇼 투명도 순환
[ / ]                 슬라이드쇼 간격 조절
Ctrl+Shift+W          현재 슬라이드쇼 이미지를 배경화면으로 설정
Tab / Shift+Tab       다음 / 이전 타임스탬프로 이동
+ / B                 시작 북마크 추가
J                     점프 지점 추가
Ctrl+J                Jump Mode 켜기 / 끄기
Ctrl+K                MIX 모드 전환
Ctrl+B / Alt+T        타임스탬프 패널 열기 / 닫기
Ctrl++ / Ctrl+-       타임라인 확대 / 축소 (Ctrl+0 초기화)
Ctrl+U / Alt+U        자막 불러오기 / 표시 전환
E / C / Q             EQ 스타일 / 색상 / 프리셋 전환
Ctrl+E                EQ 패널 열기 / 닫기
Shift+E / Shift+O     EQ 그래프 투명도 전환
F / F11               전체 화면
Ctrl+M / Shift+M      미니 모드 및 크기 순환
T / S / O             Minimal UI / 상태 표시줄 / 창 투명도
H / V                 좌우 반전 / 상하 반전
F6                    화면 바운스 모드
Ctrl+H                시스템 트레이로 숨기기
Ctrl+D                새 창 복제 실행
Ctrl+Shift+C          화면 중앙 정렬
Ctrl+Shift+4 / 9      2x2 / 3x3 위치 순환
F1 / F2 / F3 / F12    도움말 / 설정 / 타이머 / 정보 및 후원
L                     언어 전환 (Ctrl+1..0, Alt+1..4)

```

## WINDOWS SMARTSCREEN 경고 안내 (첫 실행 시)
TN Media Player는 유료 상용 코드 서명 인증서 없이 배포되는 무료 오픈소스 소프트웨어이므로,
처음 실행할 때 Windows Defender SmartScreen에 "Windows의 PC 보호" 창이 표시될 수 있습니다.
- "추가 정보(More info)"를 클릭한 다음 "실행(Run anyway)"을 클릭하세요.
- 본 앱은 원격 측정 없이 100% 오프라인으로 작동합니다. 자세한 내용은 LICENSE,
  THIRD-PARTY-NOTICES.txt, PRIVACY.md를 참고하세요.

## 개발 후원 (DONATE)
TN Media Player는 무료입니다. 후원은 지속적인 개발에 큰 힘이 됩니다:
- 태국: 정보(F12)를 열어 태국 은행 앱으로 PromptPay QR을 스캔하세요.
- 글로벌: Ko-fi (카드 / PayPal): https://ko-fi.com/babbtaotao

TN Media Player를 이용해 주셔서 감사합니다!
