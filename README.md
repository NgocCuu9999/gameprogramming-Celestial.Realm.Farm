# Linh Dược Cốc · Celestial Realm Farm

Game nông trại tu tiên 2D trên Windows, viết bằng C# và Unity 6000.0.85f2. Trồng và lai tạo 227 loài linh dược, xếp cây thành trận pháp, luyện đan, rèn pháp bảo, chống đại yêu phá vườn và lên tế đàn đỡ mười lần lôi kiếp từ Luyện Khí tới Tiên Đế, qua bốn mùa, ngày đêm và tám kiểu thời tiết.

![Toàn cảnh dược cốc với 8 khu đất trong bản chạy Windows](Docs/Images/Valley.jpg)

| Vườn trồng | Dược Phổ 227 loài | Bảng thuộc tính |
|---|---|---|
| ![Vườn trồng với thanh sinh lực và các nút thao tác gọn ở mép dưới](Docs/Images/Garden.jpg) | ![Dược Phổ liệt kê linh dược theo phẩm và cấp mở khóa](Docs/Images/Herbal.jpg) | ![Sáu thuộc tính cùng các chỉ số hiện tại](Docs/Images/Stats.jpg) |
| **Trấn yêu ở Khe Yêu Khí** | **Ban đêm** | **Mùa đông** |
| ![Yêu quái tinh anh trồi lên từ khe](Docs/Images/Battle.jpg) | ![Đèn lồng và đom đóm trong vườn ban đêm](Docs/Images/Night.jpg) | ![Tuyết phủ khu vườn](Docs/Images/Winter.jpg) |
| **Chín tầng và viên mãn** | **Cổng Độ Kiếp** | **Đỡ lôi kiếp trên tế đàn** |
| ![Bảng cảnh giới với chín ô tầng, ô viên mãn và viên đan cần có](Docs/Images/Realm.jpg) | ![Cổng đá với xoáy sét tím mở ra ở phía bắc vườn](Docs/Images/Gate.jpg) | ![Nhân vật vận công trên tế đàn khi vòng sáng khép tới bệ đá](Docs/Images/Trial.jpg) |
| **Trận pháp** | **Luyện đan** | **Mua đan dược** |
| ![Ba cây thẳng hàng nối nhau bằng đường sáng](Docs/Images/Arrays.jpg) | ![Giữ kim trong vùng nhiệt xanh khi luyện đan](Docs/Images/Alchemy.jpg) | ![Quầy đan dược có giá nguyên thạch và giá linh tinh](Docs/Images/Medicine.jpg) |
| **Trấn thủ mùa xuân** | **Huyết Nguyệt** | **Đại yêu kéo tới** |
| ![Cổ Mộc Vương nhận chiến thư giữa vườn](Docs/Images/Boss.jpg) | ![Cả vườn nhuộm đỏ trong đêm Huyết Nguyệt](Docs/Images/BloodMoon.jpg) | ![Bầy đại yêu vây quanh nhân vật, thanh giữa đếm ngược tới lúc phá vườn](Docs/Images/Raid.jpg) |
| **Vườn bị phá** | **Bị hạ và tụt cấp** | **Tế Đàn Hồi Sinh** |
| ![Ruộng nứt vỡ, lò đan đổ và lời chế giễu khi đại yêu bỏ đi](Docs/Images/Ruins.jpg) | ![Màn kết quả ghi con yêu quái đã hạ bạn và cảnh giới sau khi tụt](Docs/Images/Fallen.jpg) | ![Nhân vật tỉnh lại giữa tế đàn đang sáng](Docs/Images/Altar.jpg) |

## Mở và chạy

- **Chơi bản Windows** · Giải nén cả thư mục, mở `CelestialRealmFarm.exe` và giữ thư mục `CelestialRealmFarm_Data` cùng các DLL cạnh tệp chạy. Lần mở đầu có thể mất vài giây mới hiện cửa sổ vì Windows quét các tệp mới giải nén, những lần sau mở ngay.
- **Mở mã nguồn** · Trong Unity Hub, chọn **Add project from disk**, trỏ đến thư mục chứa `Assets`, `Packages`, `ProjectSettings`. Mở [MainMenu](Assets/Scenes/MainMenu.unity) rồi nhấn Play. Phiên bản khớp trong [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
- **Vào vườn** · Chọn Chơi khách hoặc Đăng ký. Tên có 3–20 ký tự, dùng chữ Latin không dấu, số và dấu gạch dưới. Mật khẩu dài 8–64 ký tự. Chỉ dùng mật khẩu dành riêng cho game thử nghiệm này.
- **Cửa sổ** · Kéo mép, phóng to hoặc nhấn Alt+Enter để toàn màn hình. Các bảng luôn bám vào góc của mình ở mọi tỉ lệ, từ 800 × 480 trở lên.
- **Mục tiêu** · Giao xong đơn hàng của môn phái. Đơn đầu cần bán 12 cây, đủ 3 loài và mở thêm một luống 3 ô. Các đơn sau lớn dần. Hết sinh lực thì hồi sinh ở tế đàn và tụt cấp, vẫn giữ vườn, giỏ đồ, nguyên thạch và đơn hàng.
- **Giao dịch** · Phím M mở Dược Các để mua hạt, bán dược liệu, mở ruộng và mua đan dược bằng nguyên thạch hoặc linh tinh. Hạt dư bán lại được nửa giá mua và không tính vào đơn hàng.
- **Tiên lộ** · Phím J mở cốt truyện và mọi hệ thống tu luyện. Mười một chương dẫn từ cây đầu tiên tới lúc khai tông.
- **Xem nhanh** · Nút **Thử vườn mẫu** ở trình đơn mở vườn chuẩn bị sẵn ở cấp 20, 61 hoặc 201. Vườn mẫu không lưu và không chạm tới vườn thật.

## Trong dược cốc có gì

| Phần | Luật chính |
|---|---|
| Linh dược | 227 loài thuộc 5 phẩm. Vườn mới có 3 loài, mỗi lần lên cấp mở thêm loài và tặng 2 hạt. Loài nhanh nhất chín sau 1 phút, loài lâu nhất cần 4 ngày. Cây đã tưới vẫn lớn khi thoát game. |
| Nhóm cây | Sơn trà giúp dễ lên phẩm chất, linh quả hồi 15% sinh lực khi hái, thủy sinh tăng tu vi và lớn nhanh dưới mưa. Dược liệu có bốn phẩm chất, phẩm cao bán được tới 220% giá. |
| Lai tạo | 12 dị chủng chỉ mọc ra khi trồng đúng cặp cây hoặc gặp đúng thiên tượng. Dược Phổ giữ bóng cây và gợi ý. |
| Trận pháp | Ba cây thẳng hàng tạo một trong sáu trận: Liệt Hỏa, Thủy Linh, Sinh Mệnh, Thiên Lôi, Tụ Linh, Hộ Sơn. Có thể khóa hàng để giữ trận khi thu hoạch. |
| Luyện đan | Bốn đan cơ bản và năm đan nâng cao, trong đó có đan độ kiếp của cảnh giới kế tiếp. Luyện tay bằng cách giữ kim trong vùng nhiệt, mẻ hoàn mỹ cho gấp đôi hiệu quả. |
| Cấp độ | 201 cấp, từ Luyện Khí đến Tiên Đế. Mỗi cảnh giới có 9 tầng rồi tới viên mãn. Hái cây và diệt yêu quái đều cho tu vi và điểm thưởng, cấp càng cao càng cần nhiều tu vi. Mỗi lần lên cấp nhận 3 điểm thuộc tính, điểm thưởng và hồi đầy sinh lực. |
| Độ kiếp | Từ viên mãn phải có đúng đan của cảnh giới kế tiếp, như Trúc Cơ Đan để lên Trúc Cơ. Đan tự luyện hoặc mua ở Dược Các. Mang đan qua Cổng Độ Kiếp ở phía bắc vườn, bước lên tế đàn trên mây và vận công đỡ 3 đến 6 tia sét. Sét luôn đánh vào người chơi nên phải đỡ đúng lúc, không né được. Vượt qua thì học một thần thông như ngự kiếm, phân thân hay gọi thời tiết. Thất bại chỉ mất viên đan. |
| Đạo tu | Bốn đạo Kiếm, Đan, Mộc và Trận, mỗi đạo có một gốc, hai nhánh và một tuyệt kỹ. |
| Thuộc tính | Căn Cốt, Linh Lực, Hộ Thể, Thân Pháp, Ngộ Tính và Linh Căn. Có thể tẩy điểm để chia lại. |
| Sinh lực | Thanh máu bắt đầu ở 550, tăng theo cấp và Căn Cốt. |
| Pháp bảo | Sáu món rèn bằng tinh quặng, mỗi món tối đa bậc 5, mang cùng lúc ba món. |
| Yêu quái | 12 loài với đòn đánh riêng, 5 bậc từ Ấu đến Yêu Vương. Mỗi con có loài, bậc và sức mạnh ngẫu nhiên, mạnh dần theo cấp người chơi. Mỗi mùa có một trấn thủ để thách đấu. |
| Đại yêu | Từ cấp 10, cứ 5 đến 6 phút có 4 đến 5 con cao hơn bạn 4 đến 5 cấp kéo tới. Chỉ chúng mới rơi linh tinh. Có 90 giây để hạ hết. Quá hạn thì chúng phá ruộng và lò đan, hồi gần đầy máu và đánh đau hơn 35%. Sau 60 giây nữa chúng bỏ đi kèm lời chế giễu. Sửa vườn tốn nguyên thạch. |
| Hồi sinh | Bị hạ thì tỉnh lại ở Tế Đàn và tụt cấp, từ 1 cấp ở Luyện Khí tới 10 cấp ở Chân Tiên, tức 5 cảnh giới nhỏ. Có thể rớt về cảnh giới trước và phải độ kiếp lại. |
| Kỳ ngộ | Sáu sự kiện như Huyết Nguyệt, Thiên Thạch, thương nhân, đại hội luyện đan và ma khí xâm nhập. Có thể thắp hương để gọi sớm. |
| Cốt truyện và tông môn | 11 chương, 14 thành tựu và cư dân để trò chuyện. Tiên Đế lập tông môn, giao ba đệ tử chăm vườn, luyện đan hoặc hộ viện. |
| Thiên thời | Một ngày dài 3 phút, hai ngày là một mùa. Cây đúng mùa lớn nhanh hơn, mưa tự tưới cả vườn, yêu quái ban đêm mạnh hơn và thưởng nhiều hơn. |
| Khu vườn | Rộng hơn ba màn hình, camera đi theo nhân vật. Có 8 khu đất với 30 ô, lò luyện đan, linh tuyền hồi máu, đình tọa thiền, mộc nhân, khe yêu khí, tế đàn hồi sinh, cổng độ kiếp, bảng đơn hàng, bia cảnh giới và hồn thiên nghi. |

Số liệu và công thức đầy đủ nằm trong [GDD](Docs/GDD.md).

## Điều khiển

| Thêm (Tab) | Xem tiến độ cây | Ẩn giao diện (F9) |
|---|---|---|
| ![Bảng 12 biểu tượng có nhãn và gợi ý của Bạch Mi](Docs/Images/Menu.jpg) | ![Trỏ vào một ô để xem cây và thời gian còn lại](Docs/Images/Plot.jpg) | ![Vườn khi ẩn toàn bộ giao diện](Docs/Images/Scenery.jpg) |

**Trỏ vào cây hoặc đi tới gần** để xem tiến độ của một ô. Giọt nước xanh báo cây khô, sao vàng báo cây chín. Thanh dưới chỉ hiện những hạt đã gắn và kỹ năng đã mở. Nút **Thêm** ở góc dưới bên phải mở các chức năng còn lại.

**Bấm hình con mắt ở góc trên bên phải hoặc F9** để ngắm vườn. Bạn vẫn đi được bằng WASD hoặc mũi tên. Nhấn F9, Esc hoặc nhấp chuột để hiện lại. Cú nhấp đầu chỉ hiện giao diện.

Sau **60 giây** đứng yên và không thao tác, giao diện tự ẩn. Rê chuột hoặc nhấn phím để hiện lại. Nhấn **Esc** trong vườn để đổi tùy chọn tự ẩn. Cây và yêu quái vẫn hoạt động trong lúc ẩn, nên hãy dùng **Tạm dừng** khi cần rời máy.

| Phím | Thao tác |
|---|---|
| WASD, mũi tên hoặc nhấp vào bãi cỏ | Di chuyển. Khi nhấp chuột, nhân vật tự tìm đường vòng qua vật cản |
| Nhấp vào ô đất hay nơi có bảng tên, hoặc E khi đứng gần | Gieo, tưới, hái hoặc dùng nơi đó |
| 1 đến 5, lăn chuột | Chọn hạt trên thanh công cụ |
| Q · Phong Thuật | Thu mọi cây chín, từ cấp 2 |
| R · Vũ Thuật | Tưới mọi cây khô, từ cấp 3 |
| G · Địa Thuật | Gieo hạt đang cầm vào mọi ô trống, từ cấp 5 |
| Space · Trấn Yêu | Vung kiếm vào yêu quái trong vòng tròn quanh nhân vật. Trên tế đàn độ kiếp thì vận công đỡ sét, nhấp chuột cũng được |
| F | Dùng đan, hồi 40% sinh lực |
| X | Nhổ cây chưa chín |
| Tab / F2 / P | Mở hoặc thu bảng Thêm, bản đồ, hàng phép. Phím tắt dùng phép vẫn hoạt động khi thu hàng |
| F9 | Ẩn hoặc hiện toàn bộ giao diện khi đang ở vườn |
| T / B / M / O | Dược Phổ, giỏ đồ, Dược Các, đơn hàng |
| C / L / H | Bảng thuộc tính, thiên thời, cẩm nang |
| Mũi tên trái phải, lăn chuột khi mở bảng | Lật trang |
| J | Tiên lộ, mở ở trang cốt truyện |
| Z / U / N | Trận pháp, lò đan nâng cao, pháp bảo |
| Y / I | Cảnh giới và độ kiếp, kỳ ngộ, đại yêu và trấn thủ |
| V | Kích hoạt Liệt Hỏa Trận hoặc Thiên Lôi Trận |
| K | Tuyệt kỹ của đạo tu |
| 6 7 8 9 0 - = [ ] | Thần thông của từng cảnh giới, từ Ngự kiếm tới Chuyển thời |
| Esc | Đóng bảng hoặc mở tạm dừng, lưu, âm thanh và rời vườn |

## Nguồn tài nguyên và quyền sử dụng

**Nhân vật là ảnh tạo bằng AI riêng cho dự án.** Tệp gốc [Hero.png](Assets/Resources/Art/Hero.png) chứa 9 khung trên nền trong suốt. Không có họa sĩ vẽ tay, bản phác thảo, PSD hay tệp Aseprite cho bộ hình này. Bốn hướng di chuyển dùng ba hàng khung hình và lật hướng ngang trong Unity.

**224 linh dược, yêu quái, trấn thủ, cư dân, muông thú và cảnh vật được vẽ bằng mã nguồn của dự án.** Mỗi hình là một đoạn chương trình Python trong [ArtSource/draw](ArtSource/draw), chạy lại sẽ cho đúng bộ hình đang dùng. Không lấy sprite từ trò chơi khác, ảnh tìm kiếm hay gói asset của tác giả bên ngoài.

| Tài nguyên gốc | Nguồn / người tạo | Căn cứ sử dụng và cách đưa vào game |
|---|---|---|
| [Tu sĩ](Assets/Resources/Art/Hero.png) | OpenAI Image Generation, tạo theo mô tả riêng của dự án | Đầu ra AI. Khung nhân vật được xác định trong [Art.cs](Assets/Scripts/Visuals/Art.cs). |
| [Tranh vườn gốc](ArtSource/Garden-goc.png), [bình minh](Assets/Resources/Art/Dawn.png), [logo](Assets/Resources/Art/Logo.png) | OpenAI Image Generation | Đầu ra AI. Bộ ảnh nền và chữ được tạo riêng, giữ nguyên PNG gốc, trừ một hình nhỏ cạnh nhân vật trong tranh bình minh được xóa bằng [retouch.py](ArtSource/draw/retouch.py). Lớp sương mờ quanh logo được cắt khi nhập vào Unity bằng [ArtImporter.cs](Assets/Editor/ArtImporter.cs). |
| [Vườn trong game](Assets/Resources/Art/Garden.png) | Tranh vườn gốc ở trên, mở rộng bằng mã nguồn riêng của dự án | [widen.py](ArtSource/draw/widen.py) ghép tiếp cỏ, núi và hàng rào từ chính các mảng của tranh gốc. Phần cỏ dùng thuật toán image quilting của Efros và Freeman (2001), tự cài đặt. [garden.py](ArtSource/draw/garden.py) vẽ thêm lối đi, sân đá và viền ruộng. |
| [Bảng 16 hình](Assets/Resources/Art/Items.png) | OpenAI Image Generation | Đầu ra AI. Bao gồm ba linh dược đầu, túi hạt, Yêu Linh và vật phẩm. Một ô không còn dùng được xóa bằng [retouch.py](ArtSource/draw/retouch.py). |
| 200 linh dược, 12 dáng cây non, 11 yêu quái và 8 loài vật trong [Herbs0](Assets/Resources/Art/Herbs0.png), [Herbs1](Assets/Resources/Art/Herbs1.png), [Herbs2](Assets/Resources/Art/Herbs2.png), [Herbs3](Assets/Resources/Art/Herbs3.png) | Mã nguồn riêng của dự án | Vẽ bằng hàm hình học, xem [plants.py](ArtSource/draw/plants.py), [catalog.py](ArtSource/draw/catalog.py) và [creatures.py](ArtSource/draw/creatures.py). |
| 24 loài thuộc nhóm sơn trà, linh quả, thủy sinh và dị chủng trong [HerbsValley](Assets/Resources/Art/HerbsValley.png) | Mã nguồn riêng của dự án | Vẽ bằng [valley.py](ArtSource/draw/valley.py). |
| Trấn thủ, cư dân, pháp bảo, hình trận, linh tinh, đan độ kiếp và dụng cụ trong [Spirits](Assets/Resources/Art/Spirits.png) | Mã nguồn riêng của dự án | Vẽ bằng [spirits.py](ArtSource/draw/spirits.py). |
| [40 biểu tượng](Assets/Resources/Art/Icons.png) và [47 vật trang trí, công trình](Assets/Art/Props) | Mã nguồn riêng của dự án | Vẽ bằng [icons.py](ArtSource/draw/icons.py) và [props.py](ArtSource/draw/props.py). |
| [Tế đàn độ kiếp trên mây](Assets/Resources/Art/Summit.png) | Mã nguồn riêng của dự án | Vẽ bằng [summit.py](ArtSource/draw/summit.py). |
| [Nhạc Thanh Âm](Assets/Resources/Audio/ThanhAm.wav) và [nhạc Thiên Kiếp](Assets/Resources/Audio/ThienKiep.wav) | OpenAI Sound, tạo nhạc không lời từ mô tả | Đầu ra AI. Không dùng bản thu mẫu. Bản Thanh Âm có [tệp dữ liệu đi kèm](ArtSource/ThanhAm.dat). |
| Tiếng gieo, tưới, kiếm, kỹ năng, mưa, dế đêm và các hiệu ứng khác | Mã nguồn riêng của dự án | Tạo sóng âm bằng C# trong [SoundBus.cs](Assets/Scripts/Visuals/SoundBus.cs), không dùng mẫu âm thanh tải ngoài. |
| Ô đất, thanh tiến độ, khung bảng, ánh đèn và hạt sáng | Mã nguồn riêng của dự án | Tạo hình bằng thuật toán C# trong [Art.cs](Assets/Scripts/Visuals/Art.cs) và [SoilArt.cs](Assets/Editor/SoilArt.cs). |
| [Biểu tượng hoa sen của bản Windows](Assets/Prefabs/LotusIcon.png) | Mã nguồn riêng của dự án | Vẽ bằng hàm hình học, xem [AppIcon.cs](Assets/Editor/AppIcon.cs). |
| Be Vietnam Pro Medium, Bold | © 2021 [The Be Vietnam Pro Project Authors](https://github.com/bettergui/BeVietnamPro), lấy từ [Google Fonts](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/bevietnampro) | [SIL Open Font License 1.1](Docs/Licenses/BeVietnamPro-OFL.txt), giữ nguyên tệp và kèm bản quyền. |
| Lora | © 2011 [The Lora Project Authors](https://github.com/cyrealtype/Lora-Cyrillic), lấy từ [Google Fonts](https://github.com/google/fonts/tree/d50d12f162efc7bde4ce60f64b03949c56c9f317/ofl/lora) | [SIL Open Font License 1.1](Docs/Licenses/Lora-OFL.txt), tên dành riêng Lora. Tệp gốc được đổi tên trên đĩa để nạp trong Unity, dữ liệu phông giữ nguyên. |
| Unity 6, Tilemap, uGUI, Physics 2D, Test Framework | Unity Technologies, [gói cài kèm Editor](Packages/manifest.json) | [Điều khoản Unity Editor và Runtime](https://unity.com/legal/editor-terms-of-service/software) và giấy phép từng gói cài kèm. |

### Minh chứng nguồn

- [Toàn bộ mô tả tạo hình và nhạc](ArtSource/Prompts.md) ghi công cụ tích hợp và yêu cầu đầu vào từng tệp. [Danh sách SHA-256](ArtSource/SHA256SUMS.txt) dùng để đối chiếu các bản gốc. Ba tệp phông cùng hai giấy phép được đối chiếu trực tiếp với bản ở commit Google Fonts nêu trên.
- Theo mục **Content** trong [điều khoản OpenAI](https://openai.com/policies/terms-of-use/), giữa người dùng và OpenAI, người dùng sở hữu đầu ra trong phạm vi pháp luật cho phép. Với tài khoản tổ chức, xem [Services Agreement, mục 4](https://openai.com/policies/services-agreement/). Đây là căn cứ dùng đầu ra tạo cho dự án, không phải tuyên bố ảnh độc quyền, được vẽ tay hay có giấy phép CC0. Đầu ra có thể tương tự nội dung của người khác.
- Giấy phép SIL OFL 1.1 cho phép đóng gói phông cùng phần mềm kèm thông báo bản quyền và giấy phép. Thư mục [Docs/Licenses](Docs/Licenses) giữ cả hai bản gốc. Bản Windows có bản sao bên cạnh tệp chạy.
- Bộ vẽ dùng Python cùng hai thư viện mã nguồn mở NumPy và Pillow. Cả ba chỉ dùng khi làm hình, không đóng gói vào game.
- Dự án có sử dụng AI trong lập trình, tạo ảnh, nhạc và tài liệu. Khi nộp bài cần tuân theo quy định công bố của môn học.

## Tài khoản và dữ liệu

Dữ liệu nằm ở `%USERPROFILE%\AppData\LocalLow\CelestialRealm\Celestial Realm Farm\Profiles` trên Windows. Mỗi tài khoản có hồ sơ và vườn JSON riêng, kèm bản sao `.bak` của lần lưu hợp lệ trước. Khách dùng `guest.json` chung trên máy. Tùy chọn âm thanh và tự ẩn giao diện được lưu trong PlayerPrefs. Không dùng SQLite, máy chủ, dịch vụ tài khoản trực tuyến hay đồng bộ giữa máy.

Game tự lưu sau mỗi thay đổi, khi tạm dừng và khi thoát. Vườn của bốn phiên bản trước được chuyển sang định dạng mới ngay lần mở đầu, giữ nguyên hạt, cây, nguyên thạch, cấp độ và kỷ lục. Linh thú của các bản đó không còn trong game.

[LocalStore.cs](Assets/Scripts/Data/LocalStore.cs) dùng PBKDF2-HMAC-SHA256, salt ngẫu nhiên 16 byte và 600.000 vòng theo [hướng dẫn lưu mật khẩu OWASP](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html#pbkdf2). Trên Windows, [PasswordHash.cs](Assets/Scripts/Data/PasswordHash.cs) gọi thư viện mật mã có sẵn của hệ điều hành nên mỗi lần đăng nhập mất khoảng 0,3 giây. Nếu không gọi được thì dùng bản .NET, cho kết quả giống hệt nhưng chậm hơn. Không lưu mật khẩu rõ. Ai có quyền sửa tệp trên máy vẫn có thể sửa tiến độ. Sao lưu cả thư mục Profiles khi chuyển máy.

## Mã nguồn

| Thư mục | Vai trò |
|---|---|
| [Scripts/Core](Assets/Scripts/Core) | Luật chơi bằng C# thuần, không phụ thuộc Unity: linh dược, lai tạo, trận pháp, lịch, thuộc tính, ruộng, chợ, luyện đan, quầy đan dược, độ kiếp, pháp bảo, kỳ ngộ, đại yêu, cốt truyện, chiến đấu và trạng thái được lưu |
| [Scripts/Data](Assets/Scripts/Data) | Tài khoản, băm mật khẩu, lưu và phục hồi JSON |
| [Scripts/World](Assets/Scripts/World) | Nhân vật, tìm đường, yêu quái và đòn đánh, ruộng, tế đàn độ kiếp, cư dân, muông thú và các nơi sử dụng được |
| [Scripts/UI](Assets/Scripts/UI) | HUD, hàng thần thông, bản đồ nhỏ, cẩm nang, sổ Tiên lộ và các bảng |
| [Scripts/Visuals](Assets/Scripts/Visuals) | Camera, hình, ánh sáng, thời tiết, hiệu ứng và âm thanh |
| [Scripts/Flow](Assets/Scripts/Flow) | Phiên chơi, trình đơn và màn kết quả |
| [Editor](Assets/Editor) | Quy tắc nhập hình, dựng cảnh, biểu tượng và build |
| [ArtSource/draw](ArtSource/draw) | Bộ vẽ hình và danh mục linh dược |

## Hồ sơ và công cụ

- [GDD ngắn](Docs/GDD.md) · [Kế hoạch 4 tuần](Docs/Ke-hoach-4-tuan.md)
- [88 tình huống thử](Docs/TestCases.md) · [144 bài kiểm thử luật và dữ liệu](Assets/Tests/EditMode) · [54 bài kiểm thử cảnh, vật lý và giao diện](Assets/Tests/PlayMode)
- [Màn hình chợ](Docs/Images/Market.jpg) · [Tệp hướng dẫn đi kèm bản Windows](Docs/Choi-game.txt)

Đóng cửa sổ Editor đang mở dự án này và để Unity Hub chạy với giấy phép hợp lệ. Dùng PowerShell từ thư mục dự án để chạy kiểm thử và build Windows.

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Test
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action PlayTest
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Build
```

Có thể thêm `-Editor "đường dẫn tới Unity.exe"` nếu cài ở nơi khác, hoặc `-Filter "tên bài"` để chỉ chạy những bài kiểm thử có tên khớp. Xem kết quả trong `Logs` và `Builds`. Các thư mục tạm, bản chạy và dữ liệu cá nhân nằm ngoài Git.

### Sửa danh mục linh dược và vẽ lại hình

Tên, công dụng, dáng cây, màu, thời gian, phẩm và mùa của 200 loài mới nằm trong [catalog.py](ArtSource/draw/catalog.py). Giá và phần thưởng được tính từ thời gian, phẩm và cấp mở khóa. 24 loài của bốn nhóm mới nằm trong [valley.py](ArtSource/draw/valley.py). Sau khi sửa, chạy lệnh dưới đây để vẽ lại hình và ghi lại [HerbTable.cs](Assets/Scripts/Core/HerbTable.cs) cùng [ValleyTable.cs](Assets/Scripts/Core/ValleyTable.cs), rồi chạy lại kiểm thử.

```powershell
python -m pip install numpy pillow
python ArtSource\draw\make.py
```

Có thể vẽ riêng từng phần bằng `make.py herbs`, `extra`, `figures`, `icons`, `props`, `garden` hoặc `summit`. Phần `extra` là 24 loài mới, `figures` là trấn thủ, cư dân và pháp bảo, `summit` là tế đàn trên mây. Vị trí cảnh vật đặt trong [GardenScene.cs](Assets/Editor/GardenScene.cs). Lệnh `Tools\Unity.ps1 -Action Prepare` dựng lại cả ba cảnh từ mã và ghi đè những gì đã sửa tay trong cảnh.

### Đóng gói và quay demo

Sau khi Build thành công, chạy [Package-Windows.ps1](Tools/Package-Windows.ps1) để tạo ZIP, kiểm tra tệp giải nén và xuất SHA-256. Bản chạy trong `Builds/Windows` sử dụng hồ sơ thật, đã lược bỏ thư viện .NET không dùng và tệp gỡ lỗi. Bản quay trong `Builds/Capture` có kịch bản [Showcase](Assets/Scripts/QA/Showcase.cs), dùng hồ sơ tạm và cài đặt riêng, bấm các nút của game. Mã này chỉ được biên dịch khi có ký hiệu `CELESTIAL_CAPTURE`.

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Package-Windows.ps1
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Unity.ps1 -Action Capture
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Capture.ps1 -Mode Gallery
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Capture.ps1 -Mode Tour
powershell.exe -ExecutionPolicy Bypass -File .\Tools\Encode.ps1 -FFmpeg "ffmpeg.exe"
```

Gallery xuất 94 ảnh các trạng thái của game, chia thành bảy phần. Dùng `-Parts hud` để chụp riêng giao diện vườn, `-Parts demons` để chụp riêng đại yêu và tế đàn. Dùng `-Parts idle -Name Idle` để kiểm tra tự ẩn sau một phút thực, cây tiếp tục lớn và rê chuột hiện giao diện. Thêm `-Width 1024 -Height 768 -Name Gallery43` để chụp ở kích thước khác vào thư mục riêng, `-Parts journey,wonders` để chỉ chụp một số phần, `-AtOnce 2` để giảm số cửa sổ chạy cùng lúc. Tour ghi hình và âm thanh của một tài khoản mới từ đăng ký tới cấp 2, sau đó giới thiệu các vườn mẫu qua bốn mùa, trận pháp, luyện đan, tế đàn độ kiếp, trấn thủ, tông môn, sáu kỳ ngộ, đại yêu và tế đàn hồi sinh. Chỉ bước ghép MP4 cần FFmpeg với bộ mã hóa H.264 và AAC. Ảnh trong README là khung hình từ bản chạy. Đóng game trước khi build hoặc quay lại.
