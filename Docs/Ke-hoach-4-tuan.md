# Celestial Realm Farm · Kế hoạch 4 tuần

Đây là kế hoạch triển khai cho nhóm sinh viên, có thể dùng làm tiến độ báo cáo. Các mốc là mục tiêu nghiệm thu, không phải nhật ký giờ làm hay phân công đã thực hiện.

| Tuần | Việc chính | Phân việc gợi ý cho hai thành viên | Sản phẩm kiểm tra được |
|---|---|---|---|
| **1 · Thiết kế và khởi tạo** | Chốt GDD, tên game, luật thắng thua, Git, .gitignore Unity, cấu trúc thư mục và bản đồ. | A dựng Tilemap, camera, di chuyển và va chạm. B dựng trình đơn, mô hình dữ liệu và giao diện mẫu. | Mở dự án Unity, từ menu vào vườn, di chuyển trong ranh giới. Có GDD và kế hoạch. |
| **2 · Vòng chơi** | Gieo, tưới, tăng trưởng, thu hoạch, giỏ đồ, mua bán, mở đất, cấp độ, kỹ năng và yêu quái. | A làm điều khiển, tìm đường, tương tác, AI và thanh máu. B làm cây trồng, kinh tế, hồ sơ và lưu JSON. | Hoàn tất một lượt từ hạt giống đến bán dược liệu, mở được kỹ năng và tải lại đúng vườn. |
| **3 · Hoàn thiện** | Mở rộng lên 227 linh dược, thuộc tính, bốn mùa, ngày đêm, thời tiết. Thêm trận pháp, lai tạo, luyện đan, quầy đan dược, tế đàn độ kiếp, đạo tu, pháp bảo, kỳ ngộ, đại yêu, tế đàn hồi sinh, cốt truyện và tông môn. Tích hợp chuyển cảnh, HUD tiếng Việt, âm thanh, hoạt ảnh, hướng dẫn, tạm dừng, xử lý lỗi và thắng thua. | A hoàn thiện bản đồ, hiệu ứng, thời tiết, đòn đánh và cân bằng yêu quái, lôi kiếp, kỳ ngộ. B hoàn thiện danh mục linh dược, lai tạo, luyện đan, độ kiếp, sổ Tiên lộ, các bảng, xác thực, sao lưu và tài liệu kiến trúc. Cùng kiểm tra chéo. | Chơi được từ đăng ký tới kết quả, có thể chơi lại. Có bản build thử và bảng test case. |
| **4 · Kiểm thử và bàn giao** | Chạy kiểm thử tự động, smoke test bản Windows sau khi giải nén sạch, thử trên máy khác, sửa lỗi, quay demo và tổng kết. | A phụ trách build, kiểm thử gameplay và quay demo. B đối chiếu hồ sơ, nguồn asset, báo cáo và slide. Cả nhóm trình bày. | Bản chạy độc lập, mã nguồn Unity, Git, GDD, báo cáo, test case kèm kết quả thực tế, video demo và slide. |

## Quy ước làm việc

- Mỗi tính năng cần có cách thử. Khi sửa lỗi, ghi lại bước tái hiện và kết quả chạy lại.
- Commit theo chức năng, giữ các tệp .meta của Unity, tránh sửa cùng một Scene vào cùng thời điểm.
- Lưu nguồn và giấy phép tài nguyên trong hồ sơ. Không đưa mật khẩu, dữ liệu người chơi hay thư mục Library lên Git.
- Chỉ đánh dấu đã thử trên máy khác khi có người chạy bản nén độc lập và ghi nhận cấu hình, kết quả.
