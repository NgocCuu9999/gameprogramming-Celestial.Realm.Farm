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
| TC09 | Gieo một hạt khi trời không mưa, chờ 30 giây mà không tưới. | Trừ đúng một hạt. Mầm vẫn khô và có biểu tượng giọt nước xanh. |
| TC10 | Đầu mùa xuân, gieo và tưới ba loài có sẵn, chờ khoảng 48, 90 và 136 giây. | Trỏ chuột hoặc đứng gần cây đang lớn để xem một thanh tiến độ tăng dần và thời gian còn lại giảm dần. Sao vàng đánh dấu cây chín theo thứ tự Bạch Linh Thảo, Hỏa Linh Chi, Bích Tâm Liên. Cây chín không tự mất. |
| TC11 | Hái một cây Bạch Linh Thảo chín bằng E, kiểm tra giỏ bằng B. | Cây vào giỏ một lần, ô trở lại trống, cộng 10 tu vi và 15 điểm. |
| TC12 | Chọn loài hết hạt, thử gieo tiếp. | Không phát sinh cây hoặc số lượng âm. Có gợi ý đổi hạt hoặc mua thêm. |
| TC13 | Nhấn M, mua một hạt từng loài có sẵn rồi trả lại. | Mua trừ 4, 8, 12 nguyên thạch. Trả hạt nhận 2, 4, 6. Tiến độ đơn hàng không đổi. |
| TC14 | Bán một cây, sau đó chọn Bán cả giỏ. | Hạ phẩm bán đúng giá 10, 21, 34 mỗi cây. Trung, Thượng, Cực phẩm cao hơn 25%, 60% và 120%, phẩm thấp được bán trước. Số hạt không đổi. Giỏ dược liệu về 0, nút bán không còn hàng thì mờ đi. |
| TC15 | Thử mở ruộng khi thiếu tiền, rồi khi đủ 60 và 90 nguyên thạch. | Không cho chi âm. Ruộng tăng lần lượt lên 12 và 15 ô, tối đa 30 ô. |
| TC16 | Dùng Q ở cấp 1. Lên cấp 2, để một số cây chín và một số cây đang lớn, nhấn Q hai lần. | Cấp 1 báo cần cấp 2. Sau đó chỉ cây chín được thu, kỹ năng hồi 10 giây. Không có cây chín thì không mất lượt. |
| TC17 | Lên cấp 3 rồi dùng R khi có cây khô và cây đang lớn. | Tưới tất cả cây khô, không đặt lại tiến độ cũ. Kỹ năng hồi 15 giây. |
| TC18 | Chờ trước khi hái cây đầu, sau đó hái và chờ yêu quái tới, nhấn Space khi nó vào vòng tròn quanh nhân vật. | Không có yêu quái trước lần hái đầu. Mỗi con có tên, cấp và thanh máu, trúng kiếm thì mất máu. Khi bị trấn, người chơi nhận tu vi, điểm, nguyên thạch và yêu đan. |
| TC19 | Để yêu quái chạm, dùng F rồi dùng thêm khi đầy máu. | Thanh máu bắt đầu ở 550 và giảm theo số sát thương hiện trên đầu. Đan hồi 40%, không vượt mức tối đa, không mất đan khi đã đầy. |
| TC20 | Mở B, M, H hoặc Esc lúc cây đang lớn và yêu quái đang đuổi. | Yêu quái, đồng hồ và hồi chiêu dừng lại, riêng cây đã tưới vẫn lớn. Đóng bảng thì tiếp tục. Thông báo cũ tự ẩn, không che tiêu đề và nút đóng. |
| TC21 | Chuyển cửa sổ lúc đang chơi, xem menu tạm dừng. Tắt và bật riêng nhạc, hiệu ứng. | Game chuyển sang tạm dừng khi mất tiêu điểm. Hai lựa chọn âm thanh độc lập. |
| TC22 | Còn dưới 4 nguyên thạch, không còn cây trên đất, hạt hoặc dược liệu. | Chợ có nút nhận 2 hạt miễn phí từ Bạch Mi. Khi đã có hạt, không nhận thêm ngay được. |
| TC23 | Ở đơn đầu, bán 12 cây cùng loài hoặc chưa mở ruộng. Bổ sung các điều kiện còn thiếu. | Chưa đủ 12 cây, 3 loài và 1 khu đất mới thì chưa thắng. Khi đủ, nhận 60 nguyên thạch, 200 điểm và chuyển màn kết quả đúng một lần. |
| TC24 | Sau khi thắng, thử Nhận đơn thứ 2 rồi ở lần thắng khác thử Chăm vườn tự do. | Đơn 2 cần 18 cây, 4 loài, 2 khu đất. Chăm vườn tự do giữ vườn và điểm, không lặp màn thắng sau mỗi giao dịch. |
| TC25 | Để yêu quái đánh hết máu rồi bấm Hồi sinh ở tế đàn. Ở bảng tạm dừng, bấm Chơi lại từ đầu rồi chọn Quay lại. | Màn thua ghi tên con đã hạ bạn, tên cảnh giới trước và sau khi tụt. Tỉnh lại ở Tế Đàn Hồi Sinh với đầy máu. Nguyên thạch, đơn hàng, thuộc tính, ruộng, giỏ, Tiên lộ và kỷ lục còn nguyên. Ở cấp 1 thì không có cấp để mất. Chọn Quay lại thì vườn không đổi. |
| TC26 | Gieo hai cây, chỉ tưới một cây. Lưu và thoát hơn 1 phút rồi vào lại. | Cây Bạch Linh Thảo đã tưới chín, cây khô còn nguyên. Thời gian ngoại tuyến không gây sát thương. |
| TC27 | Trong môi trường tạm của EditMode, thử một tệp JSON lỗi rồi cả hai tệp lỗi. | Tải được bản sao khi bản chính hỏng. Nếu cả hai lỗi, báo lỗi và giữ nguyên các tệp. |
| TC28 | Kéo từng mép và góc cửa sổ, phóng to, thu lại, nhấn Alt+Enter, thu thật nhỏ. Thử ở menu, trong vườn và khi đang mở bảng. | Bảng ở góc nào vẫn sát góc đó, không trôi, không đè lên nhau, tranh lấp kín cửa sổ. Hộp thoại lớn nằm giữa, các bảng Thêm, bản đồ và hàng phép ở sát thanh công cụ. Thả tay khi cửa sổ quá nhỏ thì nó tự trở về ít nhất 800 x 480 và không nhảy chỗ. |
| TC29 | Giải nén ở thư mục mới có khoảng trắng, so sánh SHA-256 và mở game. | Bản chạy độc lập khởi động được, không thiếu DLL, có hướng dẫn và hai giấy phép phông chữ. |
| TC30 | Đưa nguyên ZIP cho một máy Windows x64 khác, giải nén và thử TC01, TC04, TC10, TC20, TC26. | Hoàn thành trên máy không cài Editor. Ghi lại thông số máy và kết quả thực tế trước khi đánh dấu đạt. |
| TC31 | Hái cây và trấn yêu tới khi đủ 30 tu vi. | Hiện bảng lên cấp 2, mở Linh Mễ và Trà Bạch Vân, tặng 2 hạt mỗi loài, thêm 3 điểm thuộc tính, 60 điểm thưởng, máu đầy ở mức 562. Cấp sau cần 70 tu vi. |
| TC32 | Nhấn T, đổi bộ lọc phẩm và nhóm, lật trang bằng mũi tên và lăn chuột, chọn một loài đã mở. | Đủ 227 loài. Loài chưa mở hiện bóng và cấp cần đạt, dị chủng chưa tìm ra hiện bóng và gợi ý. Loài đã mở có thời gian, mùa, giá, tu vi và điểm. Nút Cầm hạt này đưa hạt lên thanh công cụ. |
| TC33 | Nhấn C, nâng bằng +1 và +5, sau đó tẩy điểm. | Chỉ số bên phải đổi ngay. Không nâng quá số điểm còn lại hay quá 100 mỗi thuộc tính. Tẩy điểm trừ 50 nguyên thạch nhân với cấp và trả lại đủ điểm. |
| TC34 | Dùng G ở cấp thấp hơn 5, rồi ở cấp 5 với ít hạt hơn số ô trống. | Dưới cấp 5 báo cần cấp. Sau đó gieo hạt đang cầm vào các ô trống tới khi hết hạt, hồi chiêu 8 giây. |
| TC35 | Đứng cạnh cây đang lớn, nhấn X, chọn Quay lại rồi làm lần nữa và đồng ý. | Có hỏi lại trước khi nhổ. Quay lại thì cây còn nguyên. Đồng ý thì ô trống và mất hạt. |
| TC36 | Nhấn L xem thiên thời, chờ trời mưa khi còn cây khô. | Bảng nêu mùa, giờ, thời tiết và tác dụng. Khi mưa, mọi luống tự được tưới, có tiếng mưa. |
| TC37 | Từ đầu ngày, chơi tiếp khoảng 1 phút 48 giây. | Trời tối dần, đèn lồng sáng, có đom đóm và tiếng dế. Từ cấp 2, yêu quái ban đêm mạnh hơn và cho phần thưởng nhiều hơn. |
| TC38 | Chơi hết hai ngày trong game, tức 6 phút. | Mùa xuân chuyển sang mùa hạ, màu cỏ và tán cây đổi. Loài đúng mùa lớn nhanh hơn 25%, loài trái mùa chậm hơn 20%. |
| TC39 | Tới Lò Luyện Đan, pha từng loại khi thiếu và khi đủ dược liệu. | Thiếu dược liệu thì không pha được. Khi đủ, lò lấy cây rẻ nhất trước. Ba loại thuốc có tác dụng 3 phút và hiện đồng hồ, Hồi Nguyên Đan thêm 3 viên đan. |
| TC40 | Khi mất máu, uống Linh Tuyền hai lần liền. Ngồi ở Đình Tọa Thiền lúc có và không có yêu quái. | Suối hồi đầy máu, lần sau phải chờ 90 giây. Có yêu quái thì không ngồi được. Khi yên tĩnh, thời gian nhảy tới tối hoặc sáng, vườn lớn theo, lần sau chờ 120 giây. |
| TC41 | Tới Khe Yêu Khí nhấn E khi vườn yên tĩnh, rồi nhấn lần nữa khi yêu quái còn sống. | Một yêu quái trồi lên từ khe. Lần sau báo phải trấn hết yêu quái trước. |
| TC42 | Đứng cạnh Mộc Nhân, nhấn Space vài lần. | Mộc Nhân rung và hiện số công kích hiện tại. Không cộng tu vi, điểm hay nguyên thạch. |
| TC43 | Từ cấp 5, gặp ít nhất 5 yêu quái. Chạy ra xa để chúng khuất màn hình, mở bản đồ bằng F2. | Loài, cấp, bậc, cỡ người và lượng máu khác nhau. Bậc cao cho nhiều tu vi và điểm hơn. Mũi tên đỏ ở mép màn hình và bản đồ nhỏ chỉ đúng hướng yêu quái. |
| TC44 | Gieo và tưới một loài cần từ 10 phút trở lên, thoát game rồi mở lại sau một lúc. | Tiến độ tăng đúng bằng thời gian thật đã qua. Thời gian còn lại hiển thị theo phút, giờ hoặc ngày. |
| TC45 | Mở một vườn đã lưu bằng phiên bản cũ có 5 trái tim. | Vườn mở được, giữ nguyên hạt, cây, nguyên thạch, ruộng và kỷ lục. Sinh lực chuyển sang thanh máu. |
| TC46 | Mở một vườn lưu bằng bản có 203 loài, chưa có Tiên lộ, rồi một vườn lưu bằng bản còn linh thú. | Cấp, thuộc tính, cây đang trồng, hạt, dược liệu, nguyên thạch và kỷ lục giữ nguyên. Vườn chưa có Tiên lộ bắt đầu từ chương 1. Đan đột phá cũ thành đan độ kiếp của cửa đang đứng trước. Linh thú không còn xuất hiện, các phần khác của Tiên lộ giữ nguyên. |

## Tiên lộ

Các ca có ghi *vườn mẫu* thử được ngay bằng nút Thử vườn mẫu ở trình đơn. Vườn mẫu cấp 20 dành cho độ kiếp, cấp 61 cho đạo tu, pháp bảo và trấn thủ, cấp 201 cho thần thông và tông môn.

| ID | Điều kiện và thao tác | Kết quả mong đợi |
|---|---|---|
| TC47 | Hái cây đầu tiên, nhấn J, nhận thưởng chương 1. Bấm lần lượt chín mục bên trái, thử các phím Z, U, N, I, Y. | Mục tiêu chương 1 đã xong. Nhận 30 nguyên thạch, 2 tinh quặng, 1 nén hương, 100 điểm và hai hạt giống đúng một lần. Mỗi mục có nội dung riêng, mỗi phím mở đúng mục. Esc quay lại vườn. |
| TC48 | Trong vườn mới, gieo Hỏa Linh Chi vào ô bên trái cây sen ở giữa rồi tưới cả hàng. | Ba ô nối nhau bằng đường sáng, có thông báo trận đã sáng. Mục Trận pháp ghi Liệt Hỏa đang hoạt động. |
| TC49 | Khóa một hàng trận có cây chín, nhấn Q. Mở khóa rồi nhấn Q khi kỹ năng hồi xong. | Lần đầu hàng đã khóa giữ nguyên, các cây khác được thu. Lần sau hàng đó cũng được thu. |
| TC50 | Có Liệt Hỏa Trận. Nhấn V khi vườn yên tĩnh, rồi nhấn khi yêu quái trong vòng 5 bước quanh tâm trận. | Lần đầu có lời nhắc và không mất lượt. Lần sau nổ lửa, yêu quái mất máu, ô V đếm ngược 12 giây. |
| TC51 | Tưới Hỏa Linh Chi cạnh Bích Tâm Liên, hái một trong hai cây khi chín. | Lần đầu chắc chắn nhận 2 hạt Âm Dương Liên và có thông báo. Dược Phổ mục Dị chủng hiện tên, hình và số liệu. |
| TC52 | Từ cấp 2, hái nhiều cây, uống Ngọc Lộ hoặc hái sơn trà rồi hái tiếp. | Phẩm chất hiện trên đầu ô vừa hái khi từ Trung trở lên. Dược Phổ ghi số lượng từng phẩm. Hái sau sơn trà hay ra phẩm cao hơn. |
| TC53 | Nhấn U, chọn Ngọc Lộ khi có 2 Bạch Linh Thảo và 2 Bích Tâm Liên. Giữ và thả Space để kim nằm trong vùng xanh tới hết giờ. | Kim lên khi giữ, xuống khi thả. Vùng xanh dời lên ở nửa sau. Mẻ thường có tác dụng 3 phút, mẻ hoàn mỹ 6 phút. Nguyên liệu bị trừ đúng một lần. |
| TC54 | Nhóm lửa rồi bấm Hủy mẻ đan. Nhóm lại và để kim ngoài vùng xanh tới hết giờ. | Hủy thì không mất gì. Để hỏng thì mất nguyên liệu và báo mẻ hỏng, không nhận đan. |
| TC55 | Luyện tay thành công 3 lần cùng một công thức, sau đó bấm Luyện tự động. | Nút tự động chỉ sáng sau 3 lần. Mẻ tự động xong ngay và là đan thường. |
| TC56 | Trong vườn mới, tới Cổng Độ Kiếp ở phía bắc và nhấn E. Thử lại ở vườn mẫu cấp 20 sau khi dụ một yêu quái ở Khe Yêu Khí. | Cổng chưa mở. Thông báo nêu đúng điều còn thiếu, như chưa viên mãn hoặc còn yêu quái. Nhân vật ở lại trong vườn. |
| TC57 | Vườn mẫu cấp 20, nhấn Y, chọn Đến Cổng Độ Kiếp. Qua cổng, đi quanh sân rồi trở lại cổng và nhấn E. | Nhân vật tự đi tới cổng. Màn hình tối đi rồi hiện tế đàn trên mây. Không bước ra khỏi mép sân được. Qua cổng lần nữa thì đứng trước cổng trong vườn, đan còn nguyên. |
| TC58 | Nhấn N mở Pháp bảo, rèn Thanh Vân Kiếm bằng 2 tinh quặng, xem công kích trước và sau. Rèn đủ bốn món rồi thử mang hết. | Công kích tăng 8%. Chỉ mang được ba món, món thứ tư báo cần tháo bớt. |
| TC59 | Hái cây đầu tiên rồi chơi tiếp khoảng 65 giây. Mở một bảng khi kỳ ngộ đang diễn ra. | Thanh ở giữa mép trên ghi tên và thời gian còn lại. Đồng hồ kỳ ngộ dừng khi mở hộp thoại, tiếp tục chạy khi chỉ mở Thêm. |
| TC60 | Gặp Thiên Thạch, đi tới tảng đá rồi nhấn E. Nhấn thêm lần nữa. | Thấy đá rơi trước khi nhặt được. Nhận 6 tinh quặng và 1 nén hương đúng một lần. |
| TC61 | Gặp thương nhân, nói chuyện với Vân Du, mua từng món khi thiếu và khi đủ nguyên thạch. | Vân Du chỉ có mặt trong thời gian kỳ ngộ. Mỗi món mua được một lần, thiếu tiền thì không mua được. |
| TC62 | Gặp Đại Hội Luyện Đan, luyện tay một mẻ, xem bảng xếp hạng rồi luyện mẻ tốt hơn. | Mẻ tay được chấm điểm và xếp cùng ba đan sư. Mẻ sau chỉ cộng phần thưởng còn thiếu. Mẻ tự động không được chấm. |
| TC63 | Gặp Ma Khí Xâm Nhập, hạ ba yêu quái trong 85 giây. | Yêu quái đến nối tiếp nhau, nhạc chiến đấu nổi lên. Hạ con thứ ba thì nhận 4 tinh quặng, 1 nén hương, 150 nguyên thạch và 500 điểm. |
| TC64 | Từ cấp 5 hoặc vườn mẫu cấp 61, nhấn I rồi gọi trấn thủ của mùa. Hạ xong thử gọi lại. | Thanh máu của trấn thủ hiện ở đầu màn hình. Còn nửa máu thì cuồng nộ. Thắng nhận 8 tinh quặng, 1 đan độ kiếp của cửa đang đứng trước, 1 nén hương. Cùng mùa không gọi lại được. |
| TC65 | Gặp vài loài yêu quái, đứng yên rồi thử chạy ra khỏi vùng báo trước. | Mỗi loài có đòn khác nhau. Ra khỏi vùng trước khi hết giờ thì không mất máu. Tơ, sóng và băng làm đi chậm trong chốc lát. |
| TC66 | Vườn mẫu cấp 20, qua cổng, bước lên bệ đá và nhấn E. Nhấn Space mỗi khi vòng sáng vừa khép tới bệ đá. | Trừ 1 Trúc Cơ Đan. Có 3 tia sét, tia nhanh tia chậm. Đỡ được thì mất ít máu, đỡ ở khoảnh khắc cuối thì hiện Hoàn hảo và không mất máu. Sau tia cuối lên Trúc Cơ tầng 1, cấp 21, học Ngự kiếm và được đưa về vườn. |
| TC67 | Vườn mẫu cấp 20, nhổ cây giữa của Nam Uyển để tắt Hộ Sơn Trận, độ kiếp mà không đỡ. Lần sau nhấn Space ngay khi vòng sáng vừa hiện. | Sét luôn đánh trúng, mỗi tia lấy khoảng 50% sinh lực. Vận công quá sớm cũng mất chừng ấy. Khi hết máu vẫn ở Luyện Khí viên mãn, còn một phần ba sinh lực, mất đúng một viên đan và có thể thử lại. Sét không làm tụt cấp. |
| TC68 | Trong tài khoản đã tới cấp 20, bắt đầu độ kiếp, thoát game giữa chừng rồi mở lại. | Nhân vật vẫn đứng trên tế đàn. Đúng tia sét đó tụ lại từ đầu, kịp thời gian để đỡ. Không mất thêm đan. |
| TC69 | Vườn mẫu cấp 61, chọn một đạo, học gốc, một nhánh rồi tuyệt kỹ. Nhấn K giữa vườn, sau đó đổi đạo. | Chưa có nhánh thì không học được tuyệt kỹ. K có hiệu lực 20 giây và hồi 55 giây. Đổi đạo trừ một Chuyển Đạo Đan và trả lại điểm. |
| TC70 | Vườn mẫu cấp 201, bật loa, mở hàng phép bằng P, nhấn lần lượt 6 7 8 9 0 - = [ ]. Thu hàng rồi thử dùng phím tắt. Ở vườn cấp thấp, nhấn phím 6. | Mỗi phím dùng đúng thần thông, ô tương ứng đếm ngược. Phím 9 mở bảng chọn thời tiết, phím = cần một cây vừa nhổ, phím [ cần có yêu quái. Nhiều tiếng cùng lúc không bị rè. Cấp thấp thì có lời nhắc cảnh giới cần đạt. |
| TC71 | Tới gần Đan sư Liễu, Lão thợ rèn, Kiếm khách Vân và nhấn E hoặc nhấp chuột. | Tên và phím E hiện trên đầu người gần nhất. Bảng trò chuyện có nút mở lò đan, rèn pháp bảo hoặc chọn đạo tu. |
| TC72 | Vườn mẫu cấp 201, vào Tông môn, khai tông, nhận ba đệ tử, giao ba việc khác nhau và chờ 30 giây. | Đệ tử tới đứng ở chỗ làm. Sau mỗi đợt có hạt được gieo, cây lớn thêm, đan tăng 3 khi đủ 2 Bạch Linh Thảo. Hạt cuối cùng luôn được giữ. |
| TC73 | Chơi vườn mẫu, bấm Đặt lại vườn mẫu, rời đi rồi vào Chơi khách. | Vườn mẫu trở về ban đầu và không lưu. Vườn khách và các tài khoản không đổi. |
| TC74 | Mục Thành tựu, nhận thưởng khi chưa đủ và khi đã đủ điều kiện. | 14 thành tựu trên hai trang. Chưa đủ thì nút mờ. Nhận 3 tinh quặng, 1 nén hương, 2 viên đan hồi phục và 500 điểm đúng một lần. |

## Giao diện trong vườn

| ID | Điều kiện và thao tác | Kết quả mong đợi |
|---|---|---|
| TC75 | Vào vườn mới rồi vườn mẫu, mở Thêm bằng Tab, chuyển sang bản đồ, nhấn Esc. Mở Thêm rồi nhấp bên ngoài lên cây chín. | Hàng dưới chỉ hiện hạt đã gắn và kỹ năng đã mở. Thêm có 12 biểu tượng kèm nhãn. Chỉ có một bảng nổi mỗi lần. Nhấp bên ngoài thu bảng Thêm, cây vẫn còn. |
| TC76 | Nhấn hình con mắt, đi bằng WASD, rê chuột rồi nhấp lên cây chín. Thử lại bằng F9 và Esc. | Ẩn toàn bộ nút, nhãn, số sát thương và thông báo. Vẫn đi được. Nhấp lần đầu chỉ hiện giao diện, lần tiếp theo mới hái. F9 hoặc Esc hiện lại. |
| TC77 | Trước lần hái đầu, chờ 55 giây, rê chuột rồi đứng yên thêm một phút. Sau đó thử khi mở giỏ đồ và khi đã tắt tự ẩn trong Tạm dừng. | Thao tác đặt lại thời gian chờ. Đủ 60 giây thì giao diện mờ dần rồi biến mất, cây vẫn lớn. Rê chuột hoặc nhấn phím để hiện lại. Giỏ đồ luôn hiện khi đang mở. Tùy chọn đã tắt được giữ sau khi mở lại game, F9 vẫn dùng được. |

## Cảnh giới, đan dược và đại yêu

Thử nhanh bằng vườn mẫu. Cấp 20 đang ở Luyện Khí viên mãn, cấp 61 vừa vào Nguyên Anh. Cả hai có sẵn 20 linh tinh và 35.000 nguyên thạch.

| ID | Điều kiện và thao tác | Kết quả mong đợi |
|---|---|---|
| TC78 | Nhấn Y ở vườn mẫu cấp 20 rồi cấp 61. Xem chân dung ở góc trên trái. | Bảng có chín ô tầng và ô Viên mãn. Cấp 20 sáng hết, ghi Luyện Khí viên mãn. Cấp 61 ghi Nguyên Anh tầng 1 và chỉ sáng ô 1. Tên dưới chân dung khớp với bảng. |
| TC79 | Ở vườn mẫu cấp 20, nhấn M, mở quầy Đan dược. Mua một Trúc Cơ Đan bằng nguyên thạch và một viên bằng linh tinh. Mua tiếp tới khi hết linh tinh. | Trừ 610 nguyên thạch ở lần đầu, 8 linh tinh ở lần sau, mỗi lần thêm đúng một viên. Khi thiếu thì nút mờ, số tiền không âm. Chín loại đan đều có hai giá. |
| TC80 | Đã viên mãn và đầy tu vi nhưng không có đan, nhấn Y. Sau đó luyện hoặc mua rồi thử lại. | Nút Đến Cổng Độ Kiếp mờ, bảng ghi tên đan và số viên đang có, có nút Luyện đan và Mua đan. Có đan thì nút sáng, cổng mở được. Mỗi lần thử trừ một viên. |
| TC81 | Từ cấp 10, chờ đại yêu hoặc nhấn I rồi chọn Khiêu chiến ngay. | Trời sẫm lại, thanh giữa mép trên đếm ngược 12 giây. Sau đó 4 hoặc 5 con kéo tới, cấp cao hơn bạn 4 hoặc 5. Không có yêu quái thường hay kỳ ngộ xen vào. |
| TC82 | Hạ hết cả bầy trong 90 giây. | Mỗi con rơi 1 đến 3 linh tinh, con cuối thưởng thêm 3. Vườn và lò không hư hại. Đồng hồ chuyển sang chờ đợt sau. |
| TC83 | Để hết 90 giây khi còn đại yêu. | Lò bị phá nếu con cầm đầu còn sống, mỗi con còn lại phá một ô có cây. Chúng hồi gần đầy máu, đỏ lên và đánh đau hơn. Thanh giữa đếm ngược 60 giây. Có lời trêu chọc. |
| TC84 | Chờ thêm 60 giây mà không hạ hết. | Hai con lần lượt nói lời chế giễu rồi cả bầy biến mất, không còn gây sát thương. Những con chưa hạ không cho linh tinh. |
| TC85 | Nhấn E ở ô bị phá, tới lò, rồi mở Thiên biến chọn sửa hết. Thử khi thiếu và khi đủ nguyên thạch. | Ô bị phá không gieo được cho tới khi sửa. Lò vỡ không luyện được đan. Giá ghi trên nút đúng với số tiền bị trừ, thiếu tiền thì không sửa được. |
| TC86 | Ở Trúc Cơ tầng 1, cấp 21, để đại yêu hạ. Làm lại ở vườn cấp cao hơn. | Từ cấp 21 về cấp 19, Luyện Khí tầng 9. Vườn mẫu cấp 61 mất 4 cấp, vườn mẫu cấp 201 mất 10. Đợt đại yêu kết thúc, không phá thêm. Lên lại cấp cũ không được tặng lại điểm và hạt. |
| TC87 | Đứng trước Tế Đàn Hồi Sinh và nhấn E. | Thông báo cho biết nếu bị hạ sẽ tụt mấy cấp và về cảnh giới nào. |
| TC88 | Khi gần tới giờ đại yêu, nhấn F9 và chờ một phút, rồi hiện lại giao diện. | Trong lúc ẩn không có đợt mới. Hiện lại thì đồng hồ chạy tiếp từ chỗ cũ. |

## Chạy tự động

- [EditMode](../Assets/Tests/EditMode) có 144 bài kiểm tra luật chơi, 227 loài, cấp độ, tên tầng và viên mãn, số cấp mất khi ngã, thuộc tính, yêu quái, đại yêu, sửa vườn, quầy đan dược, lịch và thời tiết, trận pháp, lai tạo, luyện đan, đỡ lôi kiếp, đạo tu, pháp bảo, kỳ ngộ, tông môn, giao dịch, mức âm, tên tài khoản, xác thực, nâng cấp vườn cũ và phục hồi dữ liệu hỏng bằng thư mục tạm.
- [PlayMode](../Assets/Tests/PlayMode) có 54 bài nạp Scene và Prefab thật, chạy bước vật lý, bấm nút qua các sự kiện Unity, giả lập phím bấm, đi bộ tới mọi nơi và mọi khu đất, trò chuyện với cư dân, qua Cổng Độ Kiếp và đỡ sét trên tế đàn, đón sáu kỳ ngộ, chống đại yêu qua từng giai đoạn, hồi sinh ở tế đàn, đi hết cốt truyện, dò chữ tràn khung trên mọi bảng, đo vị trí các bảng ở 8 cỡ cửa sổ, kiểm tra chọn ô đất, thu gọn và tự ẩn sau 60 giây, kiểm tra chuyển cảnh, lưu tải và báo lỗi khi không ghi được. Các ca này không thay thế thử bàn phím, chuột và âm thanh trên máy đích.
- [Hướng dẫn chạy công cụ](../README.md) có lệnh Test, PlayTest và Build. Kết quả tự động và thử tay được ghi riêng. Không coi kết quả trên máy phát triển là kết quả máy thứ hai.
