# Linh Dược Cốc
### Celestial Realm Farm · Game Design Document

**Thể loại** mô phỏng nông trại 2D kết hợp nhập vai, chơi đơn, điều khiển bằng chuột và bàn phím trên Windows. Người chơi là một tu sĩ trẻ nhận trông coi dược cốc trên núi cùng hồ ly Bạch Mi. Mục tiêu là trồng đủ linh dược cho môn phái, tu luyện từ Luyện Khí đến Tiên Đế và giữ vườn trước yêu quái.

![Toàn cảnh dược cốc](Images/Valley.jpg)

## Một lượt chơi

1. Tạo tài khoản hoặc đăng nhập để tiếp tục đúng khu vườn của mình. Khách có một vườn riêng trên máy.
2. Chọn hạt, đến ô đất và gieo. Tưới một lần để cây bắt đầu lớn. Mỗi ô có hình cây, thanh tiến độ và thời gian còn lại.
3. Hái cây chín để nhận dược liệu, tu vi và điểm. Mỗi lần lên cấp mở thêm một loài, nhận 3 điểm thuộc tính và điểm thưởng.
4. Bán dược liệu ở Dược Các, mua hạt, mua đan và mở ruộng từ 9 lên 30 ô.
5. Từ lần hái đầu tiên, yêu quái tìm đến vườn. Trấn yêu để nhận tu vi, điểm thưởng, linh thạch và đôi khi cả hạt giống hoặc đan.
6. **Thắng** khi giao đủ đơn hàng, sau đó nhận đơn kế tiếp hoặc chăm vườn tự do. **Thua** khi hết sinh lực. Chơi lại mất một phần năm linh thạch, điểm của lượt và tiến độ đơn hàng, còn cấp độ, thuộc tính, ruộng, giỏ đồ và kỷ lục được giữ.

## Linh dược

203 loài, gồm 3 loài có sẵn và 200 loài mở dần. Cấp 2 mở loài thứ tư, cấp 201 mở loài cuối. Mỗi loài có tên, công dụng, hình, phẩm, mùa ưa, thời gian chín, giá và phần thưởng riêng.

| Phẩm | Số loài | Thời gian chín | Giá hạt | Giá bán |
|---|---:|---|---:|---:|
| Phàm phẩm | 100 | 1 đến 6 phút | 4 – 370 | 10 – 880 |
| Linh phẩm | 58 | 10 phút đến 1 giờ | 58 – 2.130 | 137 – 5.050 |
| Huyền phẩm | 25 | 1 đến 6 giờ | 270 – 8.850 | 640 – 21.000 |
| Địa phẩm | 11 | 8 đến 20 giờ | 3.760 – 25.500 | 8.950 – 60.500 |
| Thiên phẩm | 9 | 1 đến 4 ngày | 20.500 – 107.500 | 49.000 – 256.000 |

| Ba loài đầu | Giá hạt | Giá bán | Thời gian | Tu vi | Điểm | Mùa |
|---|---:|---:|---:|---:|---:|---|
| Bạch Linh Thảo | 4 | 10 | 1 phút | 10 | 15 | Xuân |
| Hỏa Linh Chi | 8 | 21 | 1 phút 30 giây | 15 | 30 | Hạ |
| Bích Tâm Liên | 12 | 34 | 2 phút 30 giây | 20 | 50 | Bốn mùa |

Thời gian trong bảng là thời gian gốc. Tốc độ lớn thực tế nhân với các hệ số sau.

- **Mùa** · đúng mùa 1,25, trái mùa đối diện 0,8, loài bốn mùa 1,1, còn lại 1.
- **Ngày đêm** · 18 loài ưa đêm lớn 1,25 vào ban đêm và 0,9 vào ban ngày.
- **Thời tiết** · mưa 1,15, giông 1,1, nắng gắt 0,9, tuyết 0,8 trừ loài mùa đông.
- **Người chơi** · mỗi điểm Linh Căn thêm 1%, Sinh Cơ Dịch nhân 1,5.

Khi mở bảng, tạm dừng hoặc thoát game, cây đã tưới lớn theo giờ thật và chỉ nhân với Linh Căn. Nhờ vậy loài cần vài ngày vẫn chín khi không mở game.

## Cấp độ và thuộc tính

Với *n* = cấp hiện tại − 1, tu vi cần để lên cấp tiếp theo là 30 + 40*n* + 0,6*n*(*n* − 1) + *n*⁴/3200.

| Cấp | 1 | 2 | 10 | 30 | 50 | 100 | 150 | 200 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Tu vi cần | 30 | 70 | 435 | 1.898 | 5.202 | 39.829 | 173.247 | 521.705 |

Mỗi 20 cấp là một cảnh giới: Luyện Khí, Trúc Cơ, Kim Đan, Nguyên Anh, Hóa Thần, Luyện Hư, Hợp Thể, Đại Thừa, Độ Kiếp, Chân Tiên. Cấp 201 là Tiên Đế. Điểm thưởng khi đạt cấp *L* là 40 + 10*L*. Lên cấp hồi đầy sinh lực và tặng 2 hạt của loài vừa mở.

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
| Phong Thuật | Q | 2 | 10 giây | Thu mọi cây chín |
| Vũ Thuật | R | 3 | 15 giây | Tưới mọi cây khô |
| Địa Thuật | G | 5 | 8 giây | Gieo hạt đang cầm vào mọi ô trống |
| Trấn Yêu | Space | 1 | 1,1 giây | Đánh mọi yêu quái trong tầm kiếm |

## Yêu quái

12 loài: Yêu Linh, Hỏa Linh, Thủy Yêu, Độc Thiềm, Huyết Bức, Thạch Quỷ, Mộc Yêu, Băng Phách, Hắc Thù, Cốt Yêu, Lôi Thú và Yêu Hoa. Mỗi loài có sinh lực, sức đánh, tốc độ riêng và xuất hiện từ một cấp nhất định. Hỏa Linh hay gặp vào mùa hạ, Băng Phách vào mùa đông, Huyết Bức và Cốt Yêu vào ban đêm, Lôi Thú khi có giông.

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
- **Khe Yêu Khí** · chủ động dụ một con, thường là Tinh Anh trở lên khi đã đủ cấp.

Đan hồi phục hồi 40% sinh lực, giá 12 linh thạch và tăng 3 mỗi cấp.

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
| Lò Luyện Đan | Dùng dược liệu để pha Tụ Linh Đan, Thần Lực Đan, Sinh Cơ Dịch hoặc Hồi Nguyên Đan |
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

Phong cách pixel art tươi sáng, nhà thuốc mái ngọc, đào nở và thác nước. Thanh sinh lực và tu vi có số, thanh công cụ ghi phím tắt, bản đồ nhỏ chỉ vị trí người chơi, cây chín và yêu quái. Mỗi thao tác chính có phản hồi bằng hình, chữ hoặc âm thanh. Bạch Mi luôn nhắc việc nên làm tiếp. Mỗi bảng bám vào một mép hoặc một góc cửa sổ nên giữ nguyên chỗ khi kéo giãn, phóng to hay thu nhỏ. Cửa sổ hẹp thì chữ và nút lớn hơn so với khung hình, cửa sổ cao hoặc rộng thì thấy thêm vườn. Đã xem từ 800 × 480 tới 21:9.

## Phạm vi dữ liệu

Hồ sơ cục bộ theo từng tài khoản, lưu JSON trên máy. Tự lưu khi tiến độ thay đổi, có lưu thủ công và bản sao dự phòng. Mở bảng sẽ dừng yêu quái, đồng hồ và kỹ năng, riêng cây đã tưới vẫn lớn. Yêu quái không gây sát thương ngoại tuyến. Không cần máy chủ.
