# Linh Dược Cốc
### Celestial Realm Farm · Game Design Document

**Thể loại** mô phỏng nông trại 2D kết hợp nhập vai, chơi đơn, điều khiển bằng chuột và bàn phím trên Windows. Người chơi là một tu sĩ trẻ nhận trông coi dược cốc trên núi cùng hồ ly Bạch Mi. Mục tiêu là trồng đủ linh dược cho môn phái, vượt mười lần thiên kiếp từ Luyện Khí đến Tiên Đế, giữ vườn trước yêu quái rồi lập tông môn của riêng mình.

![Toàn cảnh dược cốc](Images/Valley.jpg)

## Một lượt chơi

1. Tạo tài khoản hoặc đăng nhập để tiếp tục đúng khu vườn của mình. Khách có một vườn riêng trên máy.
2. Chọn hạt, đến ô đất và gieo. Tưới một lần để cây bắt đầu lớn. Giọt nước xanh đánh dấu cây khô, ngôi sao vàng đánh dấu cây chín. Chỉ hiện thanh tiến độ và thời gian còn lại của cây đang trỏ chuột hoặc cây gần nhân vật nhất nếu chuột ở ngoài luống.
3. Hái cây chín để nhận dược liệu, tu vi và điểm. Mỗi lần lên cấp mở thêm một loài, nhận 3 điểm thuộc tính và điểm thưởng.
4. Bán dược liệu ở Dược Các, mua hạt, mua đan và mở ruộng từ 9 lên 30 ô.
5. Từ lần hái đầu tiên, yêu quái tìm đến vườn. Trấn yêu để nhận tu vi, điểm thưởng, linh thạch, yêu đan, tinh quặng và đôi khi cả hạt giống hoặc đan.
6. Xếp cây thành trận pháp, luyện đan, nuôi linh thú, rèn pháp bảo và đón kỳ ngộ. Mười một chương cốt truyện dẫn người chơi qua từng phần.
7. Cứ 20 cấp phải vượt một lần thiên kiếp để vào cảnh giới mới và học một thần thông.
8. **Thắng** khi giao đủ đơn hàng, sau đó nhận đơn kế tiếp hoặc chăm vườn tự do. **Thua** khi hết sinh lực. Chơi lại mất một phần năm linh thạch, điểm của lượt và tiến độ đơn hàng, còn cấp độ, thuộc tính, ruộng, giỏ đồ, Tiên lộ và kỷ lục được giữ.

## Linh dược

227 loài. 3 loài có sẵn, 200 loài mở theo từng cấp từ 2 đến 201, 12 loài thuộc ba nhóm mới mở ở các cấp riêng, 12 dị chủng chỉ có được nhờ lai tạo. Mỗi loài có tên, công dụng, hình, phẩm, mùa ưa, thời gian chín, giá và phần thưởng riêng.

| Phẩm | Số loài | Thời gian chín | Giá hạt | Giá bán |
|---|---:|---|---:|---:|
| Phàm phẩm | 106 | 1 đến 6 phút | 4 – 370 | 10 – 880 |
| Linh phẩm | 74 | 4 phút đến 1 giờ | 22 – 2.130 | 51 – 5.050 |
| Huyền phẩm | 27 | 1 đến 6 giờ | 270 – 8.850 | 640 – 21.000 |
| Địa phẩm | 11 | 8 đến 20 giờ | 3.760 – 25.500 | 8.950 – 60.500 |
| Thiên phẩm | 9 | 1 đến 4 ngày | 20.500 – 107.500 | 49.000 – 256.000 |

| Ba loài đầu | Giá hạt | Giá bán | Thời gian | Tu vi | Điểm | Mùa |
|---|---:|---:|---:|---:|---:|---|
| Bạch Linh Thảo | 4 | 10 | 1 phút | 10 | 15 | Xuân |
| Hỏa Linh Chi | 8 | 21 | 1 phút 30 giây | 15 | 30 | Hạ |
| Bích Tâm Liên | 12 | 34 | 2 phút 30 giây | 20 | 50 | Bốn mùa |

| Nhóm mới | Loài và cấp mở | Khi hái |
|---|---|---|
| Sơn trà | Trà Bạch Vân 2, Trà Kim Quế 5, Trà Tuyết Nha 14, Trà Dạ Hương 28 | 90 giây dễ lên phẩm chất |
| Linh quả | Mật Kim Quất 3, Đào San Hô 8, Nho Huyền Bích 18, Lê Ánh Trăng 35 | Mỗi quả thêm 1 mật linh nuôi linh thú |
| Thủy sinh | Liên Diệp Ngọc 4, Bèo Lam Tinh 10, Súng Tử Hà 22, Sen Mắt Cá 45 | 60 giây nhận thêm 30% tu vi. Lớn nhanh 1,4 lần dưới mưa |

Thời gian trong bảng là thời gian gốc. Tốc độ lớn thực tế nhân với các hệ số sau.

- **Mùa** · đúng mùa 1,25, trái mùa đối diện 0,8, loài bốn mùa 1,1, còn lại 1.
- **Ngày đêm** · 24 loài ưa đêm lớn 1,25 vào ban đêm và 0,9 vào ban ngày.
- **Thời tiết** · mưa 1,15, giông 1,1, nắng gắt 0,9, tuyết 0,8 trừ loài mùa đông.
- **Người chơi** · mỗi điểm Linh Căn thêm 1%, Sinh Cơ Dịch nhân 1,5. Linh thú, pháp bảo, đạo tu, đan và kỳ ngộ có hệ số riêng ở các phần sau.

Khi mở bảng, tạm dừng hoặc thoát game, cây đã tưới lớn theo giờ thật và chỉ nhân với các hệ số lâu dài của người chơi. Nhờ vậy loài cần vài ngày vẫn chín khi không mở game.

### Phẩm chất

Mỗi lần hái, dược liệu thuộc một trong bốn phẩm chất Hạ, Trung, Thượng, Cực, bán được 100%, 125%, 160% và 220% giá. Game tung một số từ 0 đến 99 rồi cộng may mắn. Từ 63 là Trung, từ 91 là Thượng, từ 112 là Cực, nên muốn có Cực phẩm phải chuẩn bị trước. May mắn đến từ Linh Khí Bạo Phát 20, sơn trà hoặc Ngọc Lộ 18, cây có dấu lai 12, dị chủng 12, Linh Phong 8 và cây đúng mùa 6. Khi luyện đan hay cho thú ăn, game luôn dùng phẩm thấp trước.

### Lai tạo

Cây đã tưới ghi nhớ những gì nó trải qua cho tới lúc hái. Lần đầu gặp đúng điều kiện chắc chắn nhận 2 hạt dị chủng. Các lần sau có 14%, thêm khi có Linh Phong, kỹ năng Phấn hoa hoặc Linh Khí Bạo Phát. Loài chưa tìm ra chỉ hiện bóng và một câu gợi ý trong Dược Phổ.

| Dị chủng | Điều kiện |
|---|---|
| Âm Dương Liên | Hỏa Linh Chi cạnh Bích Tâm Liên |
| Lôi Linh Thảo | Sét giông đánh trúng cây |
| Nguyệt Hoa Tiên Thảo | Trăng tròn, đêm thứ hai của mỗi mùa |
| Ma Huyết Thảo | Yêu quái ngã gần luống |
| Kết Giới Chi | Lớn trong một trận pháp |
| Trà Đào Vân | Sơn trà cạnh linh quả |
| Mễ Liên Châu | Linh Mễ cạnh cây thủy sinh |
| Hàn Sương Nhụy | Cây mùa đông trong tuyết |
| Dương Viêm Quả | Cây mùa hạ dưới nắng gắt |
| Hồng Nguyệt Cô | Cây qua lúc Huyết Nguyệt |
| Kim Phong Liên | Linh Phong đồng hành khi có cây thủy sinh |
| Vạn Biến Mộc | Hai dị chủng khác nhau cạnh nhau |

## Cấp độ và thuộc tính

Với *n* = cấp hiện tại − 1, tu vi cần để lên cấp tiếp theo là 30 + 40*n* + 0,6*n*(*n* − 1) + *n*⁴/3200.

| Cấp | 1 | 2 | 10 | 30 | 50 | 100 | 150 | 200 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Tu vi cần | 30 | 70 | 435 | 1.898 | 5.202 | 39.829 | 173.247 | 521.705 |

Mỗi 20 cấp là một cảnh giới: Luyện Khí, Trúc Cơ, Kim Đan, Nguyên Anh, Hóa Thần, Luyện Hư, Hợp Thể, Đại Thừa, Độ Kiếp, Chân Tiên. Cấp 201 là Tiên Đế. Điểm thưởng khi đạt cấp *L* là 40 + 10*L*. Lên cấp hồi đầy sinh lực và tặng 2 hạt của mỗi loài vừa mở.

| Thuộc tính | Mỗi điểm |
|---|---|
| Căn Cốt | +24 sinh lực tối đa, hồi máu theo giây nhanh hơn |
| Linh Lực | +5 công kích |
| Hộ Thể | +3 phòng ngự |
| Thân Pháp | Đi nhanh hơn, +0,33% né, +0,4% chí mạng, ra đòn nhanh hơn 0,45% |
| Ngộ Tính | +1,5% tu vi, kỹ năng hồi nhanh hơn 0,6% |
| Linh Căn | Cây lớn nhanh hơn 1%, +0,5% cơ hội hái đôi |

Chỉ số gốc ở cấp 1 là 550 sinh lực, 45 công kích, 10 phòng ngự. Mỗi cấp tự thêm 12 sinh lực, 3 công kích, 1 phòng ngự. Mỗi thuộc tính nâng tối đa 100 điểm nên người chơi phải chọn hướng phát triển. Tẩy điểm giá 50 linh thạch nhân với cấp.

| Kỹ năng | Phím | Mở ở cấp | Hồi chiêu | Tác dụng |
|---|---|---:|---:|---|
| Phong Thuật | Q | 2 | 10 giây | Thu mọi cây chín, trừ hàng trận đã khóa |
| Vũ Thuật | R | 3 | 15 giây | Tưới mọi cây khô |
| Địa Thuật | G | 5 | 8 giây | Gieo hạt đang cầm vào mọi ô trống |
| Trấn Yêu | Space | 1 | 1,1 giây | Đánh mọi yêu quái trong tầm kiếm |

## Thiên kiếp và cảnh giới

Đến cấp 20, 40, 60 và tiếp tục tới 200, tu vi dừng ở mức đầy. Phần nhận thêm được để dành, tối đa hai lần mức cần. Muốn đi tiếp phải luyện đan đột phá, trấn hết yêu quái rồi mở Cảnh giới bằng phím Y.

- **Đan** · 1 viên tới cấp 80, 2 viên từ cấp 100, 3 viên từ cấp 180. Mỗi cảnh giới có tên đan riêng, từ Trúc Cơ Đan tới Tiên Đế Đan.
- **Thử thách** · 3 đến 6 đợt sét. Vòng đỏ hiện dưới chân người chơi, thu lại trong 1,8 giây ở cấp 20 và nhanh dần tới 1,25 giây ở cấp 200. Ra khỏi vòng là an toàn.
- **Trúng sét** · mất 40% sinh lực tối đa ở cấp 20, tăng dần tới 50% ở cấp 200. Hộ Sơn, Kính Hộ Tâm, Huyền Vũ và Kim Cương Đan giảm được một phần.
- **Thất bại** · mất một viên đan, giữ nguyên cấp, còn một phần ba sinh lực và có thể thử lại.
- **Thành công** · vào cảnh giới mới, nhận 3 tinh quặng, điểm thưởng và một thần thông.

| Cấp | Cảnh giới | Thần thông | Phím | Tác dụng | Hồi |
|---:|---|---|:-:|---|---:|
| 21 | Trúc Cơ | Ngự kiếm | 6 | Cưỡi kiếm, đi nhanh hơn 52% | |
| 41 | Kim Đan | Phi kiếm | 7 | Kiếm tự tìm địch trong 18 giây | 42 giây |
| 61 | Nguyên Anh | Phân thân | 8 | Bóng phân thân tưới và hái trong 45 giây | 90 giây |
| 81 | Hóa Thần | Gọi thời tiết | 9 | Chọn một trong tám kiểu thời tiết cho 75 giây | 100 giây |
| 101 | Luyện Hư | Linh điền | 0 | Một ô riêng luôn ẩm, lớn nhanh gấp đôi | |
| 121 | Hợp Thể | Hợp thể | - | Cùng linh thú, +45% công kích và −35% sát thương trong 25 giây | 70 giây |
| 141 | Đại Thừa | Hồi sinh | = | Trồng lại cây vừa nhổ, giữ tuổi cây | 60 giây |
| 161 | Độ Kiếp | Thiên lôi | [ | Đánh mọi yêu quái bằng 2,4 lần công kích | 28 giây |
| 181 | Chân Tiên | Chuyển thời | ] | Cây lớn nhanh gấp bốn trong 45 giây | 100 giây |
| 201 | Tiên Đế | Khai tông | | Lập tông môn, xem phần dưới | |

## Đạo tu

Từ Trúc Cơ, người chơi chọn một trong năm đạo. Có 1 điểm ở cấp 21, thêm 1 điểm mỗi 5 cấp, đủ 4 điểm ở cấp 36. Phải học gốc, rồi một nhánh, rồi mới tới tuyệt kỹ. Tuyệt kỹ dùng bằng phím K, kéo dài 20 giây và hồi trong 55 giây. Đổi đạo cần một Chuyển Đạo Đan và được trả lại mọi điểm.

| Đạo | Gốc | Nhánh trái | Nhánh phải | Tuyệt kỹ |
|---|---|---|---|---|
| Kiếm Tu | Kiếm khí, công +18% | Đoạn ngọc, chí mạng +22% | Liên trảm, đánh nhanh hơn 20% | Vạn kiếm, công +60% và gọi phi kiếm |
| Đan Tu | Ôn hỏa, vùng nhiệt rộng hơn | Tâm pháp, thành thạo sau 2 mẻ | Song đan, 40% thêm một phần đan | Linh hỏa, hồi 40% máu và nới vùng nhiệt |
| Mộc Tu | Dưỡng căn, cây lớn nhanh 25% | Song sinh, thêm 18% hái đôi | Phấn hoa, thêm 25% hạt lai | Xuân về, tưới cả vườn và cây lớn gấp đôi |
| Trận Tu | Tụ khí, trận mạnh hơn 35% | Luân trận, kích trận hồi nhanh gấp đôi | Bất phá, Hộ Sơn giảm thêm 12% | Thiên đồ, hồi trận ngay và mạnh thêm 50% |
| Ngự Thú Sư | Song thú, mang hai linh thú | Đồng tâm, thân mật nhân đôi | Tam linh, mang ba linh thú | Thú triều, thú đánh liên tục |

## Trận pháp

Ba cây đã tưới nằm thẳng hàng tạo thành trận. Khu vườn đầu có 3 hàng và 3 cột, mỗi khu mở thêm có một hàng, tổng cộng 13 hàng. Ô đất nối nhau bằng đường sáng khi trận hoạt động. Bảng Trận pháp ở phím Z có nút gieo các ô còn thiếu và nút khóa hàng để Q và phân thân không hái mất.

| Trận | Ba ô theo thứ tự | Tác dụng |
|---|---|---|
| Liệt Hỏa | Hỏa Linh Chi, Bích Tâm Liên, Hỏa Linh Chi | Nhấn V, nổ gấp 3 công kích trong 5 bước quanh tâm trận |
| Thủy Linh | Bích Tâm Liên, Bạch Linh Thảo, Bích Tâm Liên | Tự tưới mọi luống |
| Sinh Mệnh | Bạch Linh Thảo, Bích Tâm Liên, Bạch Linh Thảo | Hồi 1,8% sinh lực mỗi giây khi đứng trong 4 bước |
| Thiên Lôi | Hỏa Linh Chi, Bạch Linh Thảo, Hỏa Linh Chi | Nhấn V, sét gấp 1,6 công kích lên mọi yêu quái |
| Tụ Linh | Bích Tâm Liên, Hỏa Linh Chi, Bích Tâm Liên | Thêm 25% tu vi |
| Hộ Sơn | Bạch Linh Thảo, Hỏa Linh Chi, Bạch Linh Thảo | Giảm 20% sát thương, yêu quái không hút được cây |

Nhiều trận tấn công cộng dồn tới 5 lần công kích. Sau khi nhấn V, trận hồi trong 12 giây.

## Luyện đan

Lò Luyện Đan có bốn công thức cơ bản, lấy dược liệu rẻ nhất trong giỏ và xong ngay: Tụ Linh Đan thêm 50% tu vi, Thần Lực Đan thêm 30% công kích, Sinh Cơ Dịch giúp cây lớn nhanh gấp rưỡi, mỗi loại kéo dài 3 phút, còn Hồi Nguyên Đan cho 3 viên đan hồi phục.

Phím U mở lò nâng cao. Mỗi mẻ cháy 7 giây. Giữ Space để tăng nhiệt, thả tay để hạ nhiệt và giữ kim trong vùng xanh. Vùng xanh dời lên cao hơn ở nửa sau. Có thể kết đan sớm sau 4 giây. Điểm của mẻ là số giây đúng nhiệt cộng phẩm chất dược liệu, dược dẫn và nửa điểm nếu kết khi kim còn trong vùng xanh. Từ 2,7 là thành công. Từ 5,6 và kim còn trong vùng xanh lúc kết là hoàn mỹ, nhân đôi hiệu quả. Dưới 2,7 thì hỏng mẻ và mất nguyên liệu. Luyện tay thành công 3 lần một công thức sẽ mở luyện tự động, chỉ ra đan thường.

| Đan | Bạch Linh Thảo | Hỏa Linh Chi | Bích Tâm Liên | Yêu đan | Tác dụng |
|---|---:|---:|---:|---:|---|
| Đan đột phá | 3 | 2 | 1 | 1 | Mở thử thách độ kiếp |
| Chuyển Đạo Đan | 2 | 1 | 2 | 2 | Đổi đạo và hoàn điểm kỹ năng |
| Ngự Linh Hoàn | 2 | 1 | | | 3 mật linh nuôi linh thú |
| Kim Cương Đan | 1 | 2 | 1 | 1 | Giảm 28% sát thương trong 90 giây |
| Ngọc Lộ | 2 | | 2 | | Dễ lên phẩm và thêm 30% tu vi trong 3 phút |
| Tật Phong Đan | | 3 | 2 | 1 | Cây lớn nhanh gấp bốn trong 45 giây |

## Linh thú và pháp bảo

Kết khế ước bằng yêu đan nhận từ yêu quái. Mặc định mang được một linh thú, Ngự Thú Sư mang tới ba. Mỗi 20 điểm thân mật tăng một cấp. Mật linh cho 12 điểm, một dược liệu cho 5 điểm. Cấp 9 là dạng tiến hóa.

| Linh thú | Yêu đan | Việc giúp | Tiến hóa |
|---|---:|---|---|
| Bạch Mi | có sẵn | Nhặt hạt sau trận, đôi khi là dị chủng | Cửu Vĩ Thiên Hồ |
| Linh Phong | 1 | Dễ lên phẩm, thêm hạt lai, thụ phấn cho thủy sinh | Kim Sí Linh Phong |
| Bạch Hổ | 2 | Vồ kẻ địch gần nhất | Thần Hổ |
| Huyền Vũ | 3 | Dựng khiên khi giao chiến, giảm 32% sát thương | Huyền Minh Quy |
| Thanh Long | 4 | Cây lớn nhanh thêm 14% đến 30%, gọi mưa khi còn ô khô | Thương Thiên Long |
| Chu Tước | 5 | Phun lửa trên diện rộng, giữ nhiệt lò đan | Hỏa Phượng |

Pháp bảo rèn bằng tinh quặng, tối đa bậc 5, mỗi bậc giá 2 quặng cộng 2 cho mỗi bậc đã có. Mang cùng lúc ba món. Món có ấn của thương nhân Vân Du mạnh hơn một bậc.

| Pháp bảo | Mỗi bậc |
|---|---|
| Thanh Vân Kiếm | +8% công kích |
| Huyền Thiết Y | Phòng ngự +6 và thêm một phần ba cấp |
| Trận Tâm Ấn | Trận pháp mạnh thêm 8% |
| Chuông Gió | Kỹ năng hồi nhanh thêm 7% |
| Quạt Ba Tiêu | Cây lớn nhanh thêm 8% |
| Kính Hộ Tâm | −4% sát thương |

## Yêu quái

12 loài, mỗi loài có sinh lực, sức đánh, tốc độ và một đòn riêng. Trừ Yêu Linh, mọi đòn đều có vùng báo trước trên mặt đất từ 0,6 đến 1,15 giây để người chơi tránh.

| Loài | Từ cấp | Hay gặp | Đòn đánh |
|---|---:|---|---|
| Yêu Linh | 1 | | Đuổi theo và húc |
| Thủy Yêu | 1 | Mùa xuân | Dậy sóng quanh mình, làm chậm |
| Độc Thiềm | 2 | | Để lại vũng độc |
| Hỏa Linh | 3 | Mùa hạ | Bắn cầu lửa |
| Băng Phách | 3 | Mùa đông | Vùng băng làm chậm |
| Huyết Bức | 4 | Ban đêm | Bổ nhào |
| Mộc Yêu | 6 | Mùa xuân | Hút linh khí của cây |
| Thạch Quỷ | 8 | | Dậm đất quanh mình, đau nhất |
| Hắc Thù | 10 | | Ném tơ làm chậm |
| Cốt Yêu | 12 | Ban đêm, nhất là mùa thu | Ném ba khúc xương |
| Yêu Hoa | 14 | Mùa hạ | Hút linh khí của cây và máu người |
| Lôi Thú | 16 | Khi có giông | Lao thẳng |

| Bậc | Tỉ lệ | Từ cấp | Sinh lực | Công kích | Phần thưởng |
|---|---:|---:|---:|---:|---:|
| Ấu | 22% | 1 | 0,6 | 0,7 | 0,6 |
| Thường | 43% | 1 | 1 | 1 | 1 |
| Tinh Anh | 22% | 2 | 1,8 | 1,25 | 2,2 |
| Thủ Lĩnh | 10% | 5 | 3,2 | 1,5 | 4,5 |
| Yêu Vương | 3% | 12 | 6 | 1,9 | 10 |

- **Cấp** · bằng cấp người chơi, lệch ngẫu nhiên trong khoảng 2 cấp. Sức mạnh từng con còn dao động thêm 10%.
- **Ban đêm** · mạnh hơn 20%, thưởng nhiều hơn 25%, đến nhanh hơn.
- **Số lượng** · 1 con trước cấp 6, 2 con trước cấp 30, sau đó 3 con. Từ cấp 15, ban đêm thêm 1 con.
- **Sát thương** · công kích² / (công kích + 2 × phòng ngự), cho cả hai phía. Sau khi trúng đòn, người chơi được bảo vệ 1,2 giây.
- **Hút cây** · mỗi lần lấy tối đa 8 giây lớn của cây. Hàng trận đã khóa và vườn có Hộ Sơn thì không bị hút.
- **Chiến lợi phẩm** · yêu đan từ mọi con, tinh quặng từ Tinh Anh trở lên và đôi khi từ con thường.
- **Khe Yêu Khí** · chủ động dụ một con từ Tinh Anh trở lên khi đã đủ cấp.

Từ cấp 5, mỗi mùa có thể gọi một **trấn thủ** ở bảng Thiên biến: Cổ Mộc Vương mùa xuân, Xích Diệm Hầu mùa hạ, Bạch Cốt Tướng mùa thu, Hàn Sương Chủ mùa đông. Trấn thủ có sinh lực và công kích của Yêu Vương, còn nửa máu thì cuồng nộ, đi nhanh hơn 1,5 lần và ra đòn dồn dập. Phần thưởng là 8 tinh quặng, 1 đan đột phá, 1 nén hương và nửa cấp tu vi. Mỗi mùa thắng một lần.

Đan hồi phục hồi 40% sinh lực, giá 12 linh thạch và tăng 3 mỗi cấp.

## Kỳ ngộ

Kỳ ngộ đầu đến 65 giây sau lần hái đầu tiên, các lần sau cách nhau 48 đến 76 giây. Mỗi loại xuất hiện một lần trước khi lặp lại. Có thể thắp một nén hương hoặc dùng 2 yêu đan để gọi sớm. Đồng hồ chỉ chạy khi đang ở vườn.

| Kỳ ngộ | Điều xảy ra |
|---|---|
| Huyết Nguyệt | Trời đỏ, yêu quái mạnh hơn và rơi thêm yêu đan |
| Thiên Thạch | Đá rơi giữa vườn, tới nhặt được 6 tinh quặng và 1 nén hương |
| Thương nhân thần bí | Vân Du bán hạt dị chủng, tinh quặng, hương và một pháp bảo có ấn |
| Linh Khí Bạo Phát | Cây lớn nhanh hơn 65%, dễ lên phẩm và có hạt lai |
| Thần Thú Giáng Lâm | Một linh thú chưa có xin kết duyên miễn phí |
| Đại Hội Luyện Đan | Mẻ đan luyện tay được chấm điểm cùng ba đan sư, vượt mỗi người nhận 1 tinh quặng, 50 linh thạch và 100 điểm, đứng đầu thêm 1 nén hương |
| Ma Khí Xâm Nhập | Hạ ba yêu quái trong 85 giây để nhận 4 tinh quặng, 1 nén hương, 150 linh thạch và 500 điểm |

Sáu kỳ ngộ còn lại kéo dài 60 giây.

## Cốt truyện và cư dân

Phím J mở Tiên lộ, nơi gom cốt truyện, trận pháp, luyện đan, linh thú, pháp bảo, thiên biến, cảnh giới, đạo tu, thành tựu và tông môn. Bạch Mi, Đan sư Liễu, Lão thợ rèn, Kiếm khách Vân và ba đệ tử đứng trong vườn. Đến gần nhấn E để trò chuyện, mở phần họ phụ trách hoặc nhận thưởng chương.

| Chương | Tên | Mục tiêu |
|---:|---|---|
| 1 | Mầm đầu mùa | Hái cây đầu tiên |
| 2 | Hàng cây phát sáng | Lập một trận pháp |
| 3 | Lò lửa đầu tiên | Luyện thành một mẻ nâng cao |
| 4 | Rèn vật hộ thân | Trấn một yêu quái và rèn một pháp bảo |
| 5 | Kết bạn phương xa | Cho linh thú ăn ba lần |
| 6 | Thủ hộ bốn mùa | Hạ một trấn thủ |
| 7 | Vượt cửa Trúc Cơ | Vượt thiên kiếp đầu tiên |
| 8 | Hạt giống bí ẩn | Tìm bốn dị chủng |
| 9 | Tứ linh quy phục | Hạ đủ bốn trấn thủ |
| 10 | Con đường phi thăng | Đạt Tiên Đế |
| 11 | Một mái nhà | Khai tông và giao việc cho ba đệ tử |

Mỗi chương thưởng 2 tinh quặng, 1 nén hương, 30 linh thạch và 100 điểm nhân với số chương. Mục tiêu làm trước vẫn được tính. 14 thành tựu, từ hái 10 lần tới thu đủ 227 loài, mỗi cái tặng 3 tinh quặng, 1 nén hương, 2 mật linh và 500 điểm.

## Tông môn

Tiên Đế có thể khai tông và nhận ba đệ tử An, Nhiên, Tịnh. Mỗi 30 giây, từng đệ tử làm việc được giao.

| Việc | Kết quả mỗi đợt |
|---|---|
| Chăm vườn | Gieo một hạt của loài đã chọn và luôn chừa lại hạt cuối, tưới cả vườn, cây lớn thêm 90 giây |
| Luyện đan | Đổi 2 Bạch Linh Thảo lấy 3 đan hồi phục |
| Hộ viện | Làm yêu quái đến chậm 12 giây, hồi 16% sinh lực, giảm 6% sát thương |

## Thiên thời

Một ngày dài 3 phút, trong đó ban đêm chiếm 40%. Hai ngày là một mùa, tám ngày là một năm. Đồng hồ chỉ chạy khi đang chơi. Màu cỏ, tán cây, ánh sáng và tiếng động đổi theo mùa, giờ và thời tiết.

| Thời tiết | Tác dụng |
|---|---|
| Quang đãng, nhiều mây | Cây lớn bình thường |
| Mưa | Tự tưới mọi luống, cây lớn nhanh 15% |
| Giông | Tự tưới mọi luống, cây lớn nhanh 10%, sét đánh yêu quái |
| Sương linh | Tu vi nhận được tăng 20% |
| Nắng gắt | Cây lớn chậm 10%, chỉ có mùa hạ |
| Gió lớn | Kỹ năng hồi nhanh gấp rưỡi |
| Tuyết | Cây lớn chậm 20% trừ loài mùa đông, chỉ có mùa đông |

## Các nơi trong dược cốc

| Nơi | Tác dụng |
|---|---|
| Dược Các | Mua hạt, bán dược liệu, mua đan, mở ruộng |
| Bảng Đơn Hàng | Xem đơn của môn phái và phần thưởng |
| Hồn Thiên Nghi | Xem mùa, giờ, thời tiết và ảnh hưởng tới cây |
| Bia Cảnh Giới | Nâng thuộc tính, xem chỉ số |
| Lò Luyện Đan | Pha bốn loại đan cơ bản, mở lò nâng cao |
| Linh Tuyền | Hồi đầy sinh lực, 90 giây một lần |
| Đình Tọa Thiền | Bỏ qua thời gian tới tối hoặc sáng, vườn lớn theo, 120 giây một lần |
| Mộc Nhân | Tập ra đòn |
| Khe Yêu Khí | Dụ yêu quái mạnh |

Ngoài ra vườn có rừng trúc, thác và hồ sen, giàn phơi thuốc, tổ ong, cầu gỗ ven hồ, đèn lồng, cờ phướn, cây theo mùa cùng hạc, gà, bướm và cá chép di chuyển tự do.

## Kinh tế

Vốn ban đầu là 36 linh thạch, 6, 3 và 2 hạt của ba loài đầu, một viên đan. Vườn có sẵn một cây chín, một cây đang lớn và một cây cần nước để minh họa ba trạng thái. Hạt bán lại được nửa giá mua. Khi hết tiền, hạt, cây và dược liệu, Bạch Mi tặng 2 hạt.

| Khu đất mở thêm | Nam Uyển | Trung Uyển | Hạ Uyển | Liên Uyển | Đông Uyển | Trúc Uyển | Đan Uyển |
|---|---:|---:|---:|---:|---:|---:|---:|
| Giá linh thạch | 60 | 90 | 250 | 600 | 1.500 | 4.000 | 10.000 |

Đơn hàng thứ *n* cần bán 6 + 6*n* cây, tối đa 60, thuộc 2 + *n* loài, tối đa 12, và đã mở *n* khu đất, tối đa 7. Phần thưởng là 60*n* linh thạch và 200*n* điểm.

## Trải nghiệm

Phong cách pixel art tươi sáng, nhà thuốc mái ngọc, đào nở và thác nước. Chân dung, cấp, thanh sinh lực và tu vi ở góc trên trái. Trỏ chuột vào chân dung để xem chi tiết tu vi hoặc vào linh thạch để xem điểm và kỷ lục. Mép dưới dành cho hạt đã gắn, thao tác theo vị trí, kỹ năng làm vườn đã mở, trấn yêu, hồi máu, giỏ đồ, chợ và nút **Thêm**.

- **Thêm** hoặc **Tab** mở bảng 12 biểu tượng có nhãn và gợi ý của Bạch Mi. **O** mở đơn hàng, **F2** mở bản đồ. **P** mở hàng phép nếu có trận công kích, tuyệt kỹ hoặc thần thông. Phím tắt của phép vẫn dùng được khi thu hàng này.
- Mỗi lần chỉ mở một trong ba bảng nổi. Bấm **Esc** để thu lại. Cảnh báo ở giữa mép trên dành cho thiên kiếp, trấn thủ hoặc kỳ ngộ khi có sự kiện.
- Biểu tượng con mắt hoặc **F9** ẩn cả giao diện và nhãn trên đất. Vẫn đi được bằng WASD hoặc mũi tên. Nhấn **F9**, **Esc** hoặc nhấp chuột để hiện lại. Cú nhấp đầu được dành cho việc hiện giao diện.
- Sau 60 giây không thao tác và không di chuyển, giao diện tự ẩn. Rê chuột hoặc nhấn phím để hiện lại. Tùy chọn này mặc định bật, có thể đổi trong **Tạm dừng** và được lưu riêng trên máy. Khi mở hộp thoại, thời gian chờ bắt đầu lại sau khi đóng.

Mỗi thao tác chính có phản hồi bằng hình, chữ hoặc âm thanh. Khi nhiều tiếng chồng lên nhau, phần quá lớn được nén mềm để không bị rè. Nhạc chiến đấu nổi lên khi độ kiếp, đánh trấn thủ, trong Huyết Nguyệt hay ma khí xâm nhập và mỗi lần gặp yêu quái từ cấp 5.

Mỗi bảng bám vào một mép hoặc một góc cửa sổ nên giữ nguyên chỗ khi kéo giãn, phóng to hay thu nhỏ. Cửa sổ hẹp thì chữ và nút lớn hơn so với khung hình, cửa sổ cao hoặc rộng thì thấy thêm vườn. Đã xem từ 800 × 480 tới 21:9.

Trình đơn có mục **Thử vườn mẫu** với ba khu vườn chuẩn bị sẵn ở cấp 20, 61 và 201 để thử thiên kiếp, trấn thủ và tông môn. Vườn mẫu không lưu và không chạm tới vườn thật.

## Phạm vi dữ liệu

Hồ sơ cục bộ theo từng tài khoản, lưu JSON trên máy. Tự lưu khi tiến độ thay đổi, có lưu thủ công và bản sao dự phòng. Vườn của hai phiên bản trước được chuyển sang định dạng mới khi mở, không mất hạt, cây hay linh thạch. Khi mở hộp thoại như Giỏ đồ hoặc Tạm dừng, yêu quái, kỳ ngộ, đồng hồ và kỹ năng dừng lại, riêng cây đã tưới vẫn lớn. Ẩn giao diện hoặc mở Thêm, bản đồ, hàng phép vẫn cho phép thế giới tiếp tục chạy. Thoát giữa thiên kiếp thì lần sau tiếp tục đúng đợt sét đó. Yêu quái không gây sát thương ngoại tuyến. Không cần máy chủ.
