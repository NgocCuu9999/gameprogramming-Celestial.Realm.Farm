# Linh Dược Cốc · Celestial Realm Farm

Game nông trại tu tiên 2D trên Windows, viết bằng C# và Unity 6000.0.85f2. Trồng ba loại linh dược, giao dịch ở Dược Các, tu luyện và bảo vệ vườn trước yêu linh.

![Vườn linh dược trong bản chạy Windows](Docs/Images/Garden.png)

## Mở và chạy

- **Chơi bản Windows** · Giải nén cả thư mục, mở `CelestialRealmFarm.exe` và giữ thư mục `CelestialRealmFarm_Data` cùng các DLL cạnh tệp chạy. Lần mở đầu có thể mất vài giây mới hiện cửa sổ vì Windows quét các tệp mới giải nén, những lần sau mở ngay.
- **Mở mã nguồn** · Trong Unity Hub, chọn **Add project from disk**, trỏ đến thư mục chứa `Assets`, `Packages`, `ProjectSettings`. Mở [MainMenu](Assets/Scenes/MainMenu.unity) rồi nhấn Play. Phiên bản khớp trong [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- **Vào vườn** · Chọn Chơi khách hoặc Đăng ký. Tên có 3–20 ký tự, dùng chữ Latin không dấu, số và dấu gạch dưới. Mật khẩu dài 8–64 ký tự. Chỉ dùng mật khẩu dành riêng cho game thử nghiệm này.
- **Mục tiêu** · Bán ít nhất 12 cây, trong đó có cả 3 loại, và mở thêm ít nhất một luống 3 ô. Mất 5 tim sẽ kết thúc vụ. Chơi lại giữ điểm cao nhất.
- **Giao dịch** · Phím M mở Dược Các. Có thể mua hạt, bán hạt dư với nửa giá mua, mua đan và mở đất. Nút Bán hết cây chỉ bán dược liệu đã hái. Hạt bán lại không tính vào đơn hàng.

## Điều khiển

| Phím | Thao tác |
|---|---|
| WASD, mũi tên hoặc nhấp vào bãi cỏ | Di chuyển |
| Nhấp vào ô đất, hoặc E khi đứng gần | Gieo, tưới, xem tiến độ hoặc thu hoạch |
| 1 / 2 / 3 | Chọn hạt Bạch Linh Thảo, Hỏa Linh Chi hoặc Bích Tâm Liên |
| Q · Phong Thuật | Thu tất cả cây chín từ cấp 2 |
| R · Vũ Thuật | Tưới tất cả cây khô từ cấp 3 |
| Space · Trấn Yêu | Xua yêu linh ở gần |
| B / M / H | Giỏ đồ, chợ, hướng dẫn |
| F | Dùng đan hồi hai tim |
| Esc | Đóng bảng hoặc mở tạm dừng, lưu, âm thanh và rời vườn |

## Nguồn tài nguyên và quyền sử dụng

**Nhân vật là ảnh tạo bằng AI riêng cho dự án.** Tệp gốc [Hero.png](Assets/Resources/Art/Hero.png) chứa 9 khung trên nền trong suốt. Không có họa sĩ vẽ tay, bản phác thảo, PSD hay tệp Aseprite cho bộ hình này. Bốn hướng di chuyển dùng ba hàng khung hình và lật hướng ngang trong Unity. Không lấy sprite từ trò chơi khác, ảnh tìm kiếm hay gói asset của tác giả bên ngoài.

| Tài nguyên gốc | Nguồn / người tạo | Căn cứ sử dụng và cách đưa vào game |
|---|---|---|
| [Tu sĩ](Assets/Resources/Art/Hero.png) | OpenAI Image Generation, tạo theo mô tả riêng của dự án | Đầu ra AI. Khung nhân vật được xác định trong [Art.cs](Assets/Scripts/Visuals/Art.cs). |
| [Vườn](Assets/Resources/Art/Garden.png), [bình minh](Assets/Resources/Art/Dawn.png), [logo](Assets/Resources/Art/Logo.png) | OpenAI Image Generation | Đầu ra AI. Bộ ảnh nền và chữ được tạo riêng, giữ nguyên PNG gốc. Lớp sương mờ quanh logo được cắt khi nhập vào Unity bằng [ArtImporter.cs](Assets/Editor/ArtImporter.cs). |
| [Bảng 16 hình](Assets/Resources/Art/Items.png) | OpenAI Image Generation | Đầu ra AI. Bao gồm cây, túi hạt, yêu linh, hồ ly và vật phẩm. |
| [Nhạc Thanh Âm](Assets/Resources/Audio/ThanhAm.wav) | OpenAI Sound, tạo nhạc không lời từ mô tả | Đầu ra AI. Không dùng bản thu mẫu. Có [tệp dữ liệu đi kèm](ArtSource/ThanhAm.dat). |
| Hiệu ứng gieo, tưới, giao dịch, kỹ năng và kết quả | Mã nguồn riêng của dự án | Tạo sóng âm bằng C# trong [SoundBus.cs](Assets/Scripts/Visuals/SoundBus.cs), không dùng mẫu âm thanh tải ngoài. |
| Ô đất, thanh tiến độ, khung, tim và hạt sáng | Mã nguồn riêng của dự án | Tạo hình bằng thuật toán C# trong [Art.cs](Assets/Scripts/Visuals/Art.cs) và [SoilArt.cs](Assets/Editor/SoilArt.cs). |
| [Biểu tượng hoa sen của bản Windows](Assets/Prefabs/LotusIcon.png) | Mã nguồn riêng của dự án | Vẽ bằng hàm hình học, xem [AppIcon.cs](Assets/Editor/AppIcon.cs). |
| Be Vietnam Pro Medium, Bold | © 2021 [The Be Vietnam Pro Project Authors](https://github.com/bettergui/BeVietnamPro), lấy từ [Google Fonts](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/bevietnampro) | [SIL Open Font License 1.1](Docs/Licenses/BeVietnamPro-OFL.txt), giữ nguyên tệp và kèm bản quyền. |
| Lora | © 2011 [The Lora Project Authors](https://github.com/cyrealtype/Lora-Cyrillic), lấy từ [Google Fonts](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/lora) | [SIL Open Font License 1.1](Docs/Licenses/Lora-OFL.txt), tên dành riêng Lora. Tệp gốc được đổi tên trên đĩa để nạp trong Unity, dữ liệu phông giữ nguyên. |
| Unity 6, Tilemap, uGUI, Physics 2D, Test Framework | Unity Technologies, [gói cài kèm Editor](Packages/manifest.json) | [Điều khoản Unity Editor và Runtime](https://unity.com/legal/editor-terms-of-service/software) và giấy phép từng gói cài kèm. |

### Minh chứng nguồn

- [Toàn bộ mô tả tạo hình và nhạc](ArtSource/Prompts.md) ghi công cụ tích hợp và yêu cầu đầu vào từng tệp. [Danh sách SHA-256](ArtSource/SHA256SUMS.txt) dùng để đối chiếu các bản gốc. Ba tệp phông cùng hai giấy phép được đối chiếu trực tiếp với bản ở commit Google Fonts nêu trên.
- Theo mục **Content** trong [điều khoản OpenAI](https://openai.com/policies/terms-of-use/), giữa người dùng và OpenAI, người dùng sở hữu đầu ra trong phạm vi pháp luật cho phép. Với tài khoản tổ chức, xem [Services Agreement, mục 4](https://openai.com/policies/services-agreement/). Đây là căn cứ dùng đầu ra tạo cho dự án, không phải tuyên bố ảnh độc quyền, được vẽ tay hay có giấy phép CC0. Đầu ra có thể tương tự nội dung của người khác.
- Giấy phép SIL OFL 1.1 cho phép đóng gói phông cùng phần mềm kèm thông báo bản quyền và giấy phép. Thư mục [Docs/Licenses](Docs/Licenses) giữ cả hai bản gốc. Bản Windows có bản sao bên cạnh tệp chạy.
- Dự án có sử dụng AI trong lập trình, tạo ảnh, nhạc và tài liệu. Khi nộp bài cần tuân theo quy định công bố của môn học.

## Tài khoản và dữ liệu

Dữ liệu nằm ở `%USERPROFILE%\AppData\LocalLow\CelestialRealm\Celestial Realm Farm\Profiles` trên Windows. Mỗi tài khoản có hồ sơ và vườn JSON riêng, kèm bản sao `.bak` của lần lưu hợp lệ trước. Khách dùng `guest.json` chung trên máy. Tùy chọn âm thanh lưu trong PlayerPrefs. Không dùng SQLite, máy chủ, dịch vụ tài khoản trực tuyến hay đồng bộ giữa máy.

[LocalStore.cs](Assets/Scripts/Data/LocalStore.cs) dùng PBKDF2-HMAC-SHA256, salt ngẫu nhiên 16 byte và 600.000 vòng theo [hướng dẫn lưu mật khẩu OWASP](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html#pbkdf2). Trên Windows, [PasswordHash.cs](Assets/Scripts/Data/PasswordHash.cs) gọi thư viện mật mã có sẵn của hệ điều hành nên mỗi lần đăng nhập mất khoảng 0,3 giây. Nếu không gọi được thì dùng bản .NET, cho kết quả giống hệt nhưng chậm hơn. Không lưu mật khẩu rõ. Ai có quyền sửa tệp trên máy vẫn có thể sửa tiến độ. Sao lưu cả thư mục Profiles khi chuyển máy.

## Hồ sơ và công cụ

- [GDD ngắn](Docs/GDD.md) · [Kế hoạch 4 tuần](Docs/Ke-hoach-4-tuan.md)
- [30 tình huống thử](Docs/TestCases.md) · [Kiểm thử luật và dữ liệu](Assets/Tests/EditMode) · [Kiểm thử cảnh và vật lý](Assets/Tests/PlayMode)
- [Màn hình chợ](Docs/Images/Market.png) · [Tệp hướng dẫn đi kèm bản Windows](Docs/Choi-game.txt)

Đóng cửa sổ Editor đang mở dự án này và để Unity Hub chạy với giấy phép hợp lệ. Dùng PowerShell từ thư mục dự án để chạy kiểm thử và build Windows.

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Test
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action PlayTest
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Build
```

Có thể thêm `-Editor "đường dẫn tới Unity.exe"` nếu cài ở nơi khác. Xem kết quả trong `Logs` và `Builds`. Các thư mục tạm, bản chạy và dữ liệu cá nhân nằm ngoài Git.

### Đóng gói và quay demo

Sau khi Build thành công, chạy [Package-Windows.ps1](Tools/Package-Windows.ps1) để tạo ZIP, kiểm tra tệp giải nén và xuất SHA-256. Bản chạy trong `Builds/Windows` sử dụng hồ sơ thật, đã lược bỏ thư viện .NET không dùng và tệp gỡ lỗi. Bản quay trong `Builds/Capture` có kịch bản [Showcase](Assets/Scripts/QA/Showcase.cs), dùng hồ sơ tạm và cài đặt riêng, bấm các nút của game. Mã này chỉ được biên dịch khi có ký hiệu `CELESTIAL_CAPTURE`.

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Package-Windows.ps1
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Capture
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Capture.ps1 -Mode Gallery
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Capture.ps1 -Mode Tour
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Encode.ps1 -FFmpeg "ffmpeg.exe"
```

Gallery xuất ảnh các trạng thái của game. Thêm `-Width 1024 -Height 768 -Name Gallery43` để chụp ở kích thước khác vào thư mục riêng. Có thể chạy nhiều lượt chụp cùng lúc. Tour ghi khung hình và âm thanh của một lượt chơi từ đăng ký tới khi thắng, gồm lưu rồi đăng nhập lại. Chỉ bước ghép MP4 cần FFmpeg với bộ mã hóa H.264 và AAC. Ảnh trong README là khung hình từ bản chạy. Đóng game trước khi build hoặc quay lại.
