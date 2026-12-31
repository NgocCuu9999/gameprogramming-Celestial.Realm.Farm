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
| TC07 | Dùng WASD hoặc mũi tên đi khắp vườn, đi về hồ, hàng rào và nhà thuốc. | Camera đi theo, hướng nhân vật thay đổi, bước chân có hoạt ảnh, nhân vật không đi xuyên vật cản. |
| TC08 | Nhấp ô ở xa hoặc phía sau vật cản, sau đó thử đổi đích bằng WASD. | Nhân vật tự tìm đường vòng tới ô để tương tác. Di chuyển thủ công hủy đích cũ. |
| TC09 | Gieo một hạt khi trời không mưa, chờ 30 giây mà không tưới. | Trừ đúng một hạt. Mầm vẫn khô và có biểu tượng bình nước. |
| TC10 | Đầu mùa xuân, gieo và tưới ba loài có sẵn, chờ khoảng 48, 90 và 136 giây. | Thanh tiến độ và số giây giảm dần, cây chín theo thứ tự Bạch Linh Thảo, Hỏa Linh Chi, Bích Tâm Liên. Cây chín không tự mất. |
| TC11 | Hái một cây Bạch Linh Thảo chín bằng E, kiểm tra giỏ bằng B. | Cây vào giỏ một lần, ô trở lại trống, cộng 10 tu vi và 15 điểm. |
| TC12 | Chọn loài hết hạt, thử gieo tiếp. | Không phát sinh cây hoặc số lượng âm. Có gợi ý đổi hạt hoặc mua thêm. |
| TC13 | Nhấn M, mua một hạt từng loài có sẵn rồi trả lại. | Mua trừ 4, 8, 12 linh thạch. Trả hạt nhận 2, 4, 6. Tiến độ đơn hàng không đổi. |
| TC14 | Bán một cây, sau đó chọn Bán cả giỏ. | Bán đúng giá 10, 21, 34 mỗi cây. Số hạt không đổi. Giỏ dược liệu về 0, nút bán không còn hàng thì mờ đi. |
| TC15 | Thử mở ruộng khi thiếu tiền, rồi khi đủ 60 và 90 linh thạch. | Không cho chi âm. Ruộng tăng lần lượt lên 12 và 15 ô, tối đa 30 ô. |
| TC16 | Dùng Q ở cấp 1. Lên cấp 2, để một số cây chín và một số cây đang lớn, nhấn Q hai lần. | Cấp 1 báo cần cấp 2. Sau đó chỉ cây chín được thu, kỹ năng hồi 10 giây. Không có cây chín thì không mất lượt. |
| TC17 | Lên cấp 3 rồi dùng R khi có cây khô và cây đang lớn. | Tưới tất cả cây khô, không đặt lại tiến độ cũ. Kỹ năng hồi 15 giây. |
| TC18 | Chờ trước khi hái cây đầu, sau đó hái và chờ yêu quái tới, nhấn Space khi nó vào vòng tròn quanh nhân vật. | Không có yêu quái trước lần hái đầu. Mỗi con có tên, cấp và thanh máu, trúng kiếm thì mất máu. Khi bị trấn, người chơi nhận tu vi, điểm và linh thạch. |
| TC19 | Để yêu quái chạm, dùng F rồi dùng thêm khi đầy máu. | Thanh máu bắt đầu ở 550 và giảm theo số sát thương hiện trên đầu. Đan hồi 40%, không vượt mức tối đa, không mất đan khi đã đầy. |
| TC20 | Mở B, M, H hoặc Esc lúc cây đang lớn và yêu quái đang đuổi. | Yêu quái, đồng hồ và hồi chiêu dừng lại, riêng cây đã tưới vẫn lớn. Đóng bảng thì tiếp tục. Thông báo cũ tự ẩn, không che tiêu đề và nút đóng. |
| TC21 | Chuyển cửa sổ lúc đang chơi, xem menu tạm dừng. Tắt và bật riêng nhạc, hiệu ứng. | Game chuyển sang tạm dừng khi mất tiêu điểm. Hai lựa chọn âm thanh độc lập. |
| TC22 | Còn dưới 4 linh thạch, không còn cây trên đất, hạt hoặc dược liệu. | Chợ có nút nhận 2 hạt miễn phí từ Bạch Mi. Khi đã có hạt, không nhận thêm ngay được. |
| TC23 | Ở đơn đầu, bán 12 cây cùng loài hoặc chưa mở ruộng. Bổ sung các điều kiện còn thiếu. | Chưa đủ 12 cây, 3 loài và 1 khu đất mới thì chưa thắng. Khi đủ, nhận 60 linh thạch, 200 điểm và chuyển màn kết quả đúng một lần. |
| TC24 | Sau khi thắng, thử Nhận đơn thứ 2 rồi ở lần thắng khác thử Chăm vườn tự do. | Đơn 2 cần 18 cây, 4 loài, 2 khu đất. Chăm vườn tự do giữ vườn và điểm, không lặp màn thắng sau mỗi giao dịch. |
| TC25 | Để hết máu rồi chơi lại. Ở bảng tạm dừng, bấm Chơi lại từ đầu rồi chọn Quay lại. | Màn thua hiện cấp và điểm. Chơi lại hồi đầy máu, mất một phần năm linh thạch và tiến độ đơn hàng, giữ cấp, thuộc tính, ruộng, giỏ và kỷ lục. Chọn Quay lại thì vườn không đổi. |
| TC26 | Gieo hai cây, chỉ tưới một cây. Lưu và thoát hơn 1 phút rồi vào lại. | Cây Bạch Linh Thảo đã tưới chín, cây khô còn nguyên. Thời gian ngoại tuyến không gây sát thương. |
| TC27 | Trong môi trường tạm của EditMode, thử một tệp JSON lỗi rồi cả hai tệp lỗi. | Tải được bản sao khi bản chính hỏng. Nếu cả hai lỗi, báo lỗi và giữ nguyên các tệp. |
| TC28 | Kéo từng mép và góc cửa sổ, phóng to, thu lại, nhấn Alt+Enter, thu thật nhỏ. Thử ở menu, trong vườn và khi đang mở bảng. | Bảng ở góc nào vẫn sát góc đó, không trôi, không đè lên nhau, tranh lấp kín cửa sổ. Bảng đang mở luôn ở giữa. Thả tay khi cửa sổ quá nhỏ thì nó tự trở về ít nhất 800 x 480 và không nhảy chỗ. |
| TC29 | Giải nén ở thư mục mới có khoảng trắng, so sánh SHA-256 và mở game. | Bản chạy độc lập khởi động được, không thiếu DLL, có hướng dẫn và hai giấy phép phông chữ. |
| TC30 | Đưa nguyên ZIP cho một máy Windows x64 khác, giải nén và thử TC01, TC04, TC10, TC20, TC26. | Hoàn thành trên máy không cài Editor. Ghi lại thông số máy và kết quả thực tế trước khi đánh dấu đạt. |
| TC31 | Hái cây và trấn yêu tới khi đủ 30 tu vi. | Hiện bảng lên cấp 2, mở loài Linh Mễ và tặng 2 hạt, thêm 3 điểm thuộc tính, 60 điểm thưởng, máu đầy ở mức 562. Cấp sau cần 70 tu vi. |
| TC32 | Nhấn T, đổi bộ lọc phẩm, lật trang bằng mũi tên và lăn chuột, chọn một loài đã mở. | Đủ 203 loài. Loài chưa mở hiện bóng và cấp cần đạt. Loài đã mở có thời gian, mùa, giá, tu vi và điểm. Nút Cầm hạt này đưa hạt lên thanh công cụ. |
| TC33 | Nhấn C, nâng bằng +1 và +5, sau đó tẩy điểm. | Chỉ số bên phải đổi ngay. Không nâng quá số điểm còn lại hay quá 100 mỗi thuộc tính. Tẩy điểm trừ 50 linh thạch nhân với cấp và trả lại đủ điểm. |
| TC34 | Dùng G ở cấp thấp hơn 5, rồi ở cấp 5 với ít hạt hơn số ô trống. | Dưới cấp 5 báo cần cấp. Sau đó gieo hạt đang cầm vào các ô trống tới khi hết hạt, hồi chiêu 8 giây. |
| TC35 | Đứng cạnh cây đang lớn, nhấn X, chọn Quay lại rồi làm lần nữa và đồng ý. | Có hỏi lại trước khi nhổ. Quay lại thì cây còn nguyên. Đồng ý thì ô trống và mất hạt. |
| TC36 | Nhấn L xem thiên thời, chờ trời mưa khi còn cây khô. | Bảng nêu mùa, giờ, thời tiết và tác dụng. Khi mưa, mọi luống tự được tưới, có tiếng mưa. |
| TC37 | Từ đầu ngày, chơi tiếp khoảng 1 phút 48 giây. | Trời tối dần, đèn lồng sáng, có đom đóm và tiếng dế. Từ cấp 2, yêu quái ban đêm mạnh hơn và cho phần thưởng nhiều hơn. |
| TC38 | Chơi hết hai ngày trong game, tức 6 phút. | Mùa xuân chuyển sang mùa hạ, màu cỏ và tán cây đổi. Loài đúng mùa lớn nhanh hơn 25%, loài trái mùa chậm hơn 20%. |
| TC39 | Tới Lò Luyện Đan, pha từng loại khi thiếu và khi đủ dược liệu. | Thiếu dược liệu thì không pha được. Khi đủ, lò lấy cây rẻ nhất trước. Ba loại thuốc có tác dụng 3 phút và hiện đồng hồ, Hồi Nguyên Đan thêm 3 viên đan. |
| TC40 | Khi mất máu, uống Linh Tuyền hai lần liền. Ngồi ở Đình Tọa Thiền lúc có và không có yêu quái. | Suối hồi đầy máu, lần sau phải chờ 90 giây. Có yêu quái thì không ngồi được. Khi yên tĩnh, thời gian nhảy tới tối hoặc sáng, vườn lớn theo, lần sau chờ 120 giây. |
| TC41 | Tới Khe Yêu Khí nhấn E khi vườn yên tĩnh, rồi nhấn lần nữa khi yêu quái còn sống. | Một yêu quái trồi lên từ khe. Lần sau báo phải trấn hết yêu quái trước. |
| TC42 | Đứng cạnh Mộc Nhân, nhấn Space vài lần. | Mộc Nhân rung và hiện số công kích hiện tại. Không cộng tu vi, điểm hay linh thạch. |
| TC43 | Từ cấp 5, gặp ít nhất 5 yêu quái. Chạy ra xa để chúng khuất màn hình. | Loài, cấp, bậc, cỡ người và lượng máu khác nhau. Bậc cao cho nhiều tu vi và điểm hơn. Mũi tên đỏ ở mép màn hình và bản đồ nhỏ chỉ đúng hướng yêu quái. |
| TC44 | Gieo và tưới một loài cần từ 10 phút trở lên, thoát game rồi mở lại sau một lúc. | Tiến độ tăng đúng bằng thời gian thật đã qua. Thời gian còn lại hiển thị theo phút, giờ hoặc ngày. |
| TC45 | Mở một vườn đã lưu bằng phiên bản cũ có 5 trái tim. | Vườn mở được, giữ nguyên hạt, cây, linh thạch, ruộng và kỷ lục. Sinh lực chuyển sang thanh máu. |

## Chạy tự động

- [EditMode](../Assets/Tests/EditMode) có 59 bài kiểm tra luật chơi, 203 loài, cấp độ, thuộc tính, yêu quái, lịch và thời tiết, giao dịch, tên tài khoản, xác thực, nâng cấp vườn cũ và phục hồi dữ liệu hỏng bằng thư mục tạm.
- [PlayMode](../Assets/Tests/PlayMode) có 17 bài nạp Scene và Prefab thật, chạy bước vật lý, bấm nút qua các sự kiện Unity, giả lập phím bấm, đi bộ tới mọi nơi và mọi khu đất, đo vị trí các bảng ở 8 cỡ cửa sổ, kiểm tra chuyển cảnh, lưu tải và báo lỗi khi không ghi được. Các ca này không thay thế thử bàn phím, chuột và âm thanh trên máy đích.
- [Hướng dẫn chạy công cụ](../README.md) có lệnh Test, PlayTest và Build. Kết quả tự động và thử tay được ghi riêng. Không coi kết quả trên máy phát triển là kết quả máy thứ hai.
