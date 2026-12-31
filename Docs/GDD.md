# Linh Dược Cốc
### Celestial Realm Farm · Game Design Document

**Thể loại** mô phỏng nông trại 2D, chơi đơn, điều khiển bằng chuột và bàn phím trên Windows. Người chơi là một tu sĩ trẻ nhận trông coi vườn thuốc trên núi cùng hồ ly Bạch Mi. Mục tiêu là phục hồi vườn, cung cấp đủ linh dược cho môn phái và sống sót trước yêu linh.

## Một lượt chơi

1. Tạo tài khoản hoặc đăng nhập để tiếp tục đúng khu vườn của mình. Khách có một vườn riêng trên máy.
2. Chọn hạt, đến ô đất và gieo. Tưới một lần để cây bắt đầu lớn. Mỗi ô có hình cây, trạng thái và thanh tiến độ riêng.
3. Thu hoạch để nhận dược liệu, điểm và tu vi. Từ cấp 2, dùng **Phong Thuật** để thu mọi cây chín. Từ cấp 3, dùng **Vũ Thuật** để tưới đồng loạt.
4. Bán dược liệu trong chợ, mua hạt hoặc đan hồi máu, mở rộng từ 9 lên 12 rồi 15 ô. Có thể bán hạt dư với nửa giá mua. Chỉ cây đã hái mới tính vào đơn hàng. Hồ ly có hạt dự phòng khi người chơi cạn vốn.
5. Từ lần thu hoạch đầu tiên, yêu linh định kỳ xuất hiện và đuổi theo người chơi. Né hoặc dùng **Trấn Yêu** ở cự ly gần. Một lần va chạm mất một tim.
6. **Thắng** khi đã bán ít nhất 12 cây, có đủ cả 3 loài trong số đã bán và mở thêm ít nhất 3 ô. **Thua** khi mất cả 5 tim. Màn kết quả cho phép bắt đầu vụ mới, giữ kỷ lục. Sau khi thắng có thể tiếp tục chăm vườn tự do.

## Cân bằng ban đầu

| Linh dược | Giá hạt | Giá bán | Sau khi tưới | Tu vi | Điểm |
|---|---:|---:|---:|---:|---:|
| Bạch Linh Thảo | 4 | 10 | 12 giây | 10 | 15 |
| Hỏa Linh Chi | 8 | 21 | 20 giây | 15 | 30 |
| Bích Tâm Liên | 12 | 34 | 30 giây | 20 | 50 |

Vốn 36 linh thạch, 6/3/2 hạt theo thứ tự bảng và một viên hồi phục. Ba cây mẫu thể hiện các trạng thái chín, đang lớn và cần nước. Ngưỡng tu vi tích lũy cho ba cảnh giới là 0, 30 và 100. Hai lần mở rộng giá 60 và 90. Đan giá 12, hồi hai tim tối đa 5. Phong Thuật hồi trong 10 giây, Vũ Thuật 15 giây, Trấn Yêu 3 giây.

## Trải nghiệm

Phong cách pixel art tươi sáng, nhà thuốc mái ngọc, đào nở và thác nước. Hình hạt, cây, giỏ, linh thạch và hiệu ứng dùng màu lẫn hình dạng riêng. Mỗi thao tác chính có phản hồi bằng hình, chữ hoặc âm thanh. Thanh nhiệm vụ luôn cho biết còn thiếu điều kiện nào. Khung 16:9 được co giãn theo cửa sổ.

## Phạm vi dữ liệu

Hồ sơ cục bộ theo từng tài khoản, lưu JSON trên máy. Tự lưu khi tiến độ thay đổi, có lưu thủ công và bản sao dự phòng. Mở bảng trong game sẽ tạm dừng lượt chơi. Cây đã tưới vẫn lớn trong thời gian thoát game, yêu linh không gây sát thương ngoại tuyến. Không cần máy chủ.
