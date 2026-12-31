# Phiếu kiểm thử · Linh Dược Cốc

Có thể thử bằng tài khoản mới hoặc vườn khách trống. Không dùng mật khẩu cá nhân. Nếu đang có vườn cần giữ, tạo tài khoản thử thay vì bấm chơi lại. Mỗi lần sửa lỗi, ghi phiên bản, bước tái hiện, kết quả quan sát và ảnh minh chứng vào phiếu của nhóm.

## Chức năng

| ID | Điều kiện và thao tác | Kết quả mong đợi |
|---|---|---|
| TC01 | Giải nén đầy đủ trên Windows x64, mở CelestialRealmFarm.exe. | Hiện trình đơn tiếng Việt, logo, nhạc nền, nút Đăng nhập, Đăng ký, Chơi khách, Cẩm nang và Thoát. |
| TC02 | Đăng ký tên 2 ký tự, tên có dấu cách hoặc có dấu phân cách thư mục. | Báo tên không hợp lệ, ở lại màn hình tạo tài khoản. |
| TC03 | Dùng mật khẩu 7 ký tự, sau đó nhập hai mật khẩu khác nhau. | Thông báo đúng lỗi, không tạo tài khoản. Mật khẩu hiển thị bằng dấu sao. |
| TC04 | Đăng ký tên hợp lệ, về menu, đăng ký lần nữa với tên viết hoa khác đi. | Lần đầu mở vườn, lần hai báo tên đã dùng. |
| TC05 | Đăng nhập sai mật khẩu rồi đăng nhập đúng. | Lần sai báo lỗi, xóa ô mật khẩu và đặt sẵn con trỏ để nhập lại. Lần đúng tải trạng thái gần nhất của tài khoản. |
| TC06 | Hái và bán một cây trong vườn A, vào vườn B và thử Chơi khách. | Ba vườn độc lập. Trở lại A còn đúng tiến độ đã lưu. |
| TC07 | Dùng WASD hoặc mũi tên đi về hồ, hàng rào và nhà thuốc. | Hướng nhân vật thay đổi, bước chân có hoạt ảnh, nhân vật không đi xuyên vật cản. |
| TC08 | Nhấp ô xa, sau đó thử đổi đích bằng WASD. | Nhân vật đi đến ô để tương tác. Di chuyển thủ công hủy đích cũ. |
| TC09 | Gieo một hạt, chờ 30 giây khi chưa tưới. | Trừ đúng một hạt. Mầm vẫn khô và có biểu tượng bình nước. |
| TC10 | Tưới ba loại cây, chờ 12, 20 và 30 giây. | Thanh tiến độ và số giây thay đổi, cây chín đúng thứ tự, không tự mất cây khi đã chín. |
| TC11 | Hái một cây chín bằng E, kiểm tra B. | Cây vào giỏ một lần, ô trở lại trống, cộng đúng điểm và tu vi. |
| TC12 | Chọn loại hết hạt, thử gieo tiếp. | Không phát sinh cây hoặc số lượng âm. Có gợi ý đổi hạt hoặc mua thêm. |
| TC13 | Nhấn M, mua một hạt từng loại rồi bán lại. | Mua trừ 4/8/12 linh thạch. Bán hạt nhận 2/4/6. Số cây giao cho môn phái không thay đổi. |
| TC14 | Bán một cây, sau đó chọn Bán hết cây. | Bán đúng giá 10/21/34. Số hạt không thay đổi. Số lượng cây về 0, các nút bán không còn hàng thì mờ đi. |
| TC15 | Thử mở luống khi thiếu tiền, rồi khi đủ 60 và 90 linh thạch. | Không cho chi âm. Khu đất tăng lần lượt lên 12 và 15 ô. Không được mua vượt mức. |
| TC16 | Dùng Q dưới 30 tu vi. Sau khi đủ 30, để một số cây chín và một số cây đang lớn, nhấn Q hai lần. | Chỉ cây chín được thu. Kỹ năng hồi 10 giây. Không có cây chín thì không tiêu lượt. |
| TC17 | Đạt 100 tu vi rồi dùng R khi có cây khô và cây đang lớn. | Tưới tất cả cây khô, không đặt lại tiến độ cũ. Kỹ năng hồi 15 giây. |
| TC18 | Chờ trước khi hái cây đầu, sau đó hái và chờ yêu linh tới, nhấn Space ở gần. | Không có địch trước lần hái đầu. Địch đuổi theo nhân vật, bị trấn thì biến mất và cộng 20 điểm. |
| TC19 | Để yêu linh chạm, dùng F rồi dùng thêm khi đầy máu. | Va chạm mất một tim. Đan hồi tối đa hai tim, không vượt 5, không tiêu phí khi đã đầy. |
| TC20 | Mở B, M, H hoặc Esc lúc cây đang lớn và yêu linh đang đuổi. | Tiến độ và sát thương tạm dừng, hoạt động trở lại khi đóng bảng. Thông báo cũ tự ẩn, không che tiêu đề và nút đóng. |
| TC21 | Chuyển cửa sổ lúc đang chơi, xem menu tạm dừng. Tắt và bật riêng nhạc, hiệu ứng. | Game chuyển sang tạm dừng khi mất tiêu điểm. Hai lựa chọn âm thanh độc lập. |
| TC22 | Cạn vốn dưới 4 linh thạch, không còn cây trên đất, hạt hoặc dược liệu. | Chợ cho nhận hai hạt cứu trợ. Khi đã có hạt, không nhận thêm ngay được. |
| TC23 | Bán 12 cây cùng loại hoặc chưa mở luống. Bổ sung các điều kiện còn thiếu. | Chưa đủ cả ba điều kiện thì không thắng. Khi đủ, chuyển màn kết quả đúng một lần. |
| TC24 | Chọn chăm vườn tự do sau khi thắng. | Giữ vườn và điểm, có thể tiếp tục chơi mà không lặp màn thắng sau mỗi giao dịch. |
| TC25 | Để hết 5 tim, thử chơi lại. Thử bắt đầu vụ mới và bấm hủy giữa vụ. | Màn thua hiện điểm. Chơi lại hồi đầy tim, đặt lại vụ và giữ kỷ lục. Hủy thì giữ nguyên vườn. |
| TC26 | Gieo hai cây, chỉ tưới một cây. Lưu và thoát hơn 30 giây rồi vào lại. | Cây tưới đã chín, cây khô còn nguyên. Thời gian ngoại tuyến không gây sát thương. |
| TC27 | Trong môi trường tạm của EditMode, thử một tệp JSON lỗi rồi cả hai tệp lỗi. | Tải được bản sao khi bản chính hỏng. Nếu cả hai lỗi, báo lỗi và giữ nguyên các tệp. |
| TC28 | Đổi kích thước cửa sổ, kiểm tra chữ tiếng Việt, biểu tượng và thanh tiến độ. | Giữ tỉ lệ nội dung 16:9, điều khiển có thể tiếp cận, không có vùng hồng báo thiếu shader. |
| TC29 | Giải nén ở thư mục mới có khoảng trắng, so sánh SHA-256 và mở game. | Bản chạy độc lập khởi động được, không thiếu DLL, có hướng dẫn và hai giấy phép phông chữ. |
| TC30 | Đưa nguyên ZIP cho một máy Windows x64 khác, giải nén và thử TC01, TC04, TC10, TC20, TC26. | Hoàn thành trên máy không cài Editor. Ghi lại thông số máy và kết quả thực tế trước khi đánh dấu đạt. |

## Chạy tự động

- [EditMode](../Assets/Tests/EditMode) kiểm tra luật, định dạng tên, xác thực, giao dịch, các điều kiện kết thúc và phục hồi dữ liệu hỏng bằng thư mục tạm.
- [PlayMode](../Assets/Tests/PlayMode) nạp Scene và Prefab thật, chạy bước vật lý, bấm nút qua các sự kiện Unity, giả lập phím bấm, kiểm tra chuyển cảnh, lưu tải và báo lỗi khi không ghi được. Các ca này không thay thế thử bàn phím, chuột và âm thanh trên máy đích.
- [Hướng dẫn chạy công cụ](../README.md) có lệnh Test, PlayTest và Build. Kết quả tự động và thử tay được ghi riêng. Không coi kết quả trên máy phát triển là kết quả máy thứ hai.
