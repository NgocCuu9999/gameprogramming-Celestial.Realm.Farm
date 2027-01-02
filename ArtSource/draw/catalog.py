"""Danh mục 200 linh dược mới: tên, phẩm, mùa, thời gian, công dụng và cách vẽ.

Chạy: python catalog.py  -> ghi ảnh vào Assets/Resources/Art và bảng số liệu vào Assets/Scripts/Core/HerbTable.cs
One herb opens at every level from 2 to 201, in the order of this list.
"""
from plants import *

P, L, H, D, T = range(5)                                # Phàm, Linh, Huyền, Địa, Thiên
X, Ha, Th, Do, N4 = range(5)                            # Xuân, Hạ, Thu, Đông, bốn mùa
NIGHT = True


class Row:
    def __init__(self, name, rank, season, minutes, note, family, draw, night=False, glow=None):
        self.name, self.rank, self.season, self.minutes, self.note = name, rank, season, minutes, note
        self.family, self.draw, self.night, self.glow = family, draw, night, glow


HERBS = [Row(*r) for r in (
    # ---- cấp 2 - 20
    ('Linh Mễ', P, Th, 1, 'Gạo linh, bữa cơm của đệ tử mới nhập môn', 'grain', lambda c: grain(c, 'lime', 'gold', 'rice')),
    ('Thanh Tâm Thảo', P, X, 1.5, 'Giữ lòng tĩnh khi tọa thiền', 'leaf', lambda c: herb(c, 'fresh', 'cyan', 'star', 5, 9)),
    ('Ngọc Diệp Thái', P, Do, 2, 'Cải ngọc, càng lạnh càng ngọt', 'leaf', lambda c: cabbage(c)),
    ('Kỷ Tử', P, Ha, 2, 'Sáng mắt, bổ khí', 'tree', lambda c: bush(c, 'fresh', 'red', 'berry', 12, 3.1)),
    ('Bồ Công Anh', P, X, 1.5, 'Thanh nhiệt, hạt bay theo gió', 'leaf', lambda c: herb(c, 'fresh', 'white', 'puff', 3, 11, cut=5)),
    ('Hồng La Bặc', P, Th, 2.5, 'Củ cải đỏ, tiêu thực', 'root', lambda c: radish(c, 'red')),
    ('Cam Thảo', P, Ha, 3, 'Vị ngọt, điều hòa mọi thang thuốc', 'leaf', lambda c: herb(c, 'mist', 'violet', 'spike', 3, 11)),
    ('Tử Linh Chi', L, Th, 12, 'An thần, dưỡng thọ', 'mush', lambda c: fungus(c, 'fan', 'purple', 'brown', 'pink')),
    ('Thanh Trúc', P, N4, 3, 'Trúc xanh bốn mùa, làm ống thuốc', 'shoot', lambda c: bamboo(c)),
    ('Kim Ngân Hoa', P, Ha, 2, 'Nở trắng rồi hóa vàng, giải độc', 'vine', lambda c: vine(c, 'fresh', None, 'flower', 'cream', 6.6, 'gold')),
    ('Hoàng Kim Mạch', P, Ha, 2, 'Lúa mạch vàng, ủ linh tửu', 'grain', lambda c: grain(c, 'lime', 'gold', 'wheat')),
    ('Ngưng Huyết Thảo', P, Th, 3, 'Cầm máu vết thương', 'leaf', lambda c: herb(c, 'wine', 'crimson', 'ball', 3, 9)),
    ('Nhân Sâm', H, Do, 60, 'Vua của các vị thuốc bổ', 'root', lambda c: root(c)),
    ('Bạch Cúc', P, Th, 2.5, 'Pha trà, mát gan', 'leaf', lambda c: bloom(c, 'fresh', 'white', 'mum')),
    ('Thanh Mai', L, X, 15, 'Mơ xanh, giải khát trên đường xa', 'tree', lambda c: tree(c, 'fresh', 'lime', 'round', r=4.2)),
    ('Hỏa Tiêu', P, Ha, 2, 'Ớt lửa, xua hàn khí', 'leaf', lambda c: bush(c, 'fresh', 'red', 'pepper')),
    ('Tụ Linh Thảo', L, N4, 10, 'Hút linh khí quanh vườn vào đầu lá', 'leaf', lambda c: herb(c, 'sea', 'cyan', 'orb', 5, 10), False, 'cyan'),
    ('Lô Hội', P, Ha, 4, 'Dịu vết bỏng', 'cactus', lambda c: succulent(c, 'jade', 'aloe', None, 'orange')),
    ('Hồ Lô', L, Th, 20, 'Phơi khô để đựng đan dược', 'vine', lambda c: vine(c, 'fresh', None, 'gourd', 'gold', 9, 'red')),
    # ---- cấp 21 - 40
    ('Tử Vân Thảo', P, Th, 2, 'Cỏ mây tím, dưỡng đất cho vụ sau', 'leaf', lambda c: herb(c, 'plum', 'violet', 'daisy', 5, 8)),
    ('Ngọc Mễ', P, Ha, 3, 'Bắp ngọc, hạt đều như châu', 'grain', lambda c: grain(c, 'fresh', 'gold', 'corn')),
    ('Hồng Liên', L, Ha, 25, 'Sen đỏ, thanh lọc tâm ma', 'lotus', lambda c: lotus(c, 'rose', 'gold')),
    ('Đảng Sâm', P, Th, 4, 'Bổ tỳ, thay nhân sâm khi thiếu', 'root', lambda c: root(c, 'amber', 'fresh', None, 'man', 6.6, 'white')),
    ('Dạ Quang Thảo', L, N4, 18, 'Phát sáng ban đêm, soi đường núi', 'leaf', lambda c: herb(c, 'night', 'lime', 'star', 5, 9), NIGHT, 'lime'),
    ('Hồng Mẫu Đơn', L, X, 30, 'Quốc sắc, luyện Trú Nhan Đan', 'leaf', lambda c: bloom(c, 'deep', 'pink', 'peony')),
    ('Bạch Ngọc La Bặc', P, Do, 2.5, 'Củ trắng như ngọc, ấm bụng ngày đông', 'root', lambda c: radish(c, 'white', 'deep', None, 36, 10.5)),
    ('Tử Tô', P, Ha, 2, 'Tía tô, giải cảm', 'leaf', lambda c: herb(c, 'purple', None, n=11, long=42, wide=8, cut=7)),
    ('Nguyệt Quang Cô', L, Th, 22, 'Nấm hứng ánh trăng', 'mush', lambda c: fungus(c, 'toad', 'blue', 'white', 'sky', 'cream', 5), NIGHT, 'sky'),
    ('Huyết Đằng', H, Ha, 90, 'Dây máu, luyện Tụ Huyết Đan', 'vine', lambda c: vine(c, 'wine', None, 'cluster', 'red', 9), False, 'red'),
    ('Khổ Qua', P, Ha, 3, 'Đắng mà mát, rèn tâm tính', 'vine', lambda c: vine(c, 'fresh', None, 'long', 'lime')),
    ('Thủy Tiên', P, Do, 2.5, 'Nở bên suối lúc cuối đông', 'bulb', lambda c: herb(c, 'fresh', 'white', 'daisy', 3, 11, 3.4, 9, 42, 'amber', 6, spread=72)),
    ('Phượng Vĩ Thảo', P, X, 3.5, 'Lá đỏ như lông đuôi phượng', 'leaf', lambda c: fern(c, 'rust', 7, 50, 'red')),
    ('Chu Quả', L, Ha, 28, 'Quả son, một quả thêm mười ngày tu', 'tree', lambda c: bush(c, 'deep', 'red', 'berry', 6, 6.4)),
    ('Hàm Tu Thảo', P, Ha, 2, 'Chạm nhẹ là khép lá', 'leaf', lambda c: herb(c, 'jade', 'pink', 'ball', 3, 9, 4.4, 11, 36, cut=9)),
    ('Tử Trúc', L, X, 35, 'Trúc tím, làm sáo gọi hạc', 'shoot', lambda c: bamboo(c, 'violet', 'plum', 4, 'F1C9FF')),
    ('Thạch Liên Hoa', P, Do, 4, 'Sen đá, sống trên khe đá', 'cactus', lambda c: succulent(c, 'mist', 'rosette', 'pink')),
    ('Hướng Dương Hoa', P, Ha, 3, 'Theo mặt trời, tích dương khí', 'leaf', lambda c: bloom(c, 'fresh', 'gold', 'sun', 'brown')),
    ('Băng Tâm Thảo', L, Do, 20, 'Một mảnh lòng băng, trấn tâm hỏa', 'leaf', lambda c: herb(c, 'ice', 'sky', 'star', 4, 10, heart='white'), False, 'sky'),
    ('Tuyết Liên', H, Do, 120, 'Sen tuyết, chữa nội thương', 'lotus', lambda c: lotus(c, 'white', 'gold', 29, 'ice', 3, tips='sky'), False, 'sky'),
    # ---- cấp 41 - 60
    ('Thảo Mai', P, X, 2, 'Dâu đất, hái một quả lại muốn hái thêm', 'leaf', lambda c: herb(c, 'fresh', 'white', 'daisy', 2, 7, 7, 9, 34, cut=5, berry='red', size=5)),
    ('Tam Thất', L, Th, 24, 'Kim bất hoán, trị thương', 'root', lambda c: root(c, 'olive', 'deep', 'red', 'tuber')),
    ('Huyết Cao Lương', P, Th, 3, 'Cao lương đỏ, cất linh tửu', 'grain', lambda c: grain(c, 'fresh', 'crimson', 'millet')),
    ('Lam Chung Hoa', P, X, 2.5, 'Chuông lam, gió qua nghe tiếng', 'leaf', lambda c: herb(c, 'deep', 'blue', 'bell', 5)),
    ('Tử Đằng', L, X, 40, 'Giàn hoa tím che mát động phủ', 'vine', lambda c: vine(c, 'fresh', None, 'rain', 'violet')),
    ('Kim Cúc', P, Th, 3, 'Cúc vàng, kéo dài tuổi xuân', 'leaf', lambda c: bloom(c, 'deep', 'gold', 'mum', 'amber')),
    ('Tuyết Nhĩ', P, Do, 4, 'Mộc nhĩ trắng, nhuận phổi', 'mush', lambda c: fungus(c, 'frill', 'white')),
    ('Hồ Điệp Lan', L, X, 32, 'Lan hình bướm, đậu là không muốn bay', 'leaf', lambda c: orchid(c)),
    ('Kim Qua', P, Th, 5, 'Bí vàng, để dành qua đông', 'vine', lambda c: melon(c, 'orange')),
    ('Hà Thủ Ô', D, Do, 480, 'Tóc bạc hóa đen, trăm năm mới thành hình', 'root', lambda c: root(c, '7A3E2A', 'deep', 'cream', 'tuber'), False, 'amber'),
    ('Long Tu Thảo', P, N4, 3, 'Mềm như râu rồng, bện dây trói yêu', 'grain', lambda c: herb(c, 'jade', None, n=17, long=50, wide=2.4, droop=.8, spread=64)),
    ('Ngu Mỹ Nhân', P, X, 2, 'Cánh mỏng như lụa đỏ', 'leaf', lambda c: bloom(c, 'mist', 'red', 'poppy', 'black')),
    ('Hắc Linh Chi', L, Do, 38, 'Nấm đen, bổ thận', 'mush', lambda c: fungus(c, 'fan', 'black', 'brown', 'silver')),
    ('Lam Linh Quả', P, Ha, 3, 'Quả lam nhỏ, sáng thần thức', 'tree', lambda c: bush(c, 'deep', 'blue', 'berry', 11, 3.8)),
    ('Linh Lan', L, X, 26, 'Chuỗi chuông trắng nơi bóng râm', 'bulb', lambda c: bellstalk(c)),
    ('Thạch Lựu', L, Th, 42, 'Lựu ngọc, nhiều hạt nhiều phúc', 'tree', lambda c: tree(c, 'deep', 'coral', 'round', r=5.8, n=6)),
    ('Tiên Nhân Chưởng', P, Ha, 5, 'Bàn tay tiên, giữ nước giữa nắng gắt', 'cactus', lambda c: succulent(c, 'fresh', 'column')),
    ('Xương Bồ', P, Ha, 3, 'Treo trước cửa để trừ tà', 'grain', lambda c: reeds(c)),
    ('Tỉnh Thần Thảo', P, X, 2.5, 'Bạc hà linh, tỉnh táo khi canh lò', 'leaf', lambda c: herb(c, 'jade', None, n=13, long=38, wide=7.4, cut=9)),
    ('Hỏa Liên', H, Ha, 150, 'Sen lửa, dẫn hỏa cho lò đan', 'lotus', lambda c: lotus(c, 'red', 'gold', 29, 'rust', 3, tips='orange'), False, 'orange'),
    # ---- cấp 61 - 80
    ('Tử Cam Lam', P, Th, 3, 'Bắp cải tím, linh khí cuộn từng lớp', 'leaf', lambda c: cabbage(c, 'plum', 'violet')),
    ('Huân Y Thảo', P, Ha, 2.5, 'Hương tím dễ ngủ', 'leaf', lambda c: herb(c, 'mist', 'violet', 'spike', 5, 9)),
    ('Bách Hợp', L, Ha, 30, 'Trăm mảnh hợp lại, yên phổi', 'bulb', lambda c: bloom(c, 'fresh', 'white', 'lily', spots='pink')),
    ('Hoàng Tinh', P, Th, 4, 'Củ vàng, lương khô của ẩn sĩ', 'root', lambda c: root(c, 'gold', 'fresh', None, 'tuber')),
    ('Bỉ Ngạn Hoa', H, Th, 180, 'Hoa nở không thấy lá, dẫn lối vong linh', 'bulb', lambda c: bloom(c, 'wine', 'red', 'lycoris', leaves=0), NIGHT, 'red'),
    ('Thanh Khoa', P, X, 2.5, 'Lúa xứ cao nguyên', 'grain', lambda c: grain(c, 'fresh', 'lime', 'wheat')),
    ('Kim Linh Chi', L, Th, 45, 'Linh chi vàng, dưỡng kim đan', 'mush', lambda c: fungus(c, 'fan', 'gold', 'brown', 'cream'), False, 'gold'),
    ('Thất Tinh Thảo', P, N4, 3, 'Bảy hoa xếp như sao Bắc Đẩu', 'leaf', lambda c: herb(c, 'night', 'lemon', 'star', 7, 7), NIGHT),
    ('Vân Chi', P, Th, 4, 'Nấm vân mây trên gỗ mục', 'mush', lambda c: fungus(c, 'shelf', 'orange', 'brown', 'cream')),
    ('Bàn Đào', D, X, 600, 'Đào tiên, ba nghìn năm một mùa quả', 'tree', lambda c: tree(c, 'fresh', 'pink', 'round', r=6.8, n=6), False, 'pink'),
    ('Ngũ Vị Tử', P, Th, 3, 'Một quả đủ năm vị', 'vine', lambda c: vine(c, 'fresh', None, 'cluster', 'red')),
    ('Mặc Lan', L, Do, 34, 'Lan mực, hương trầm trong thư phòng', 'leaf', lambda c: orchid(c, 'pine', 'purple', 'gold', 'black')),
    ('Tuyết Qua', P, Do, 5, 'Dưa tuyết, vỏ phủ sương', 'vine', lambda c: melon(c, 'white', 0, 'ice', 'net', flower=None)),
    ('Uất Kim Hương', P, X, 2, 'Chén hoa hứng sương mai', 'bulb', lambda c: bloom(c, 'mist', 'magenta', 'tulip')),
    ('Lôi Trúc', H, Ha, 200, 'Trúc vàng bị sét đánh, khắc chế tà ma', 'shoot', lambda c: bamboo(c, 'gold', 'olive', 4, spark='lemon'), False, 'lemon'),
    ('Hồi Xuân Thảo', P, X, 3, 'Cây héo gặp nó lại xanh', 'leaf', lambda c: herb(c, 'lime', 'pink', 'daisy', 7, 7)),
    ('Long Thiệt Lan', L, Ha, 36, 'Lá sắc như lưỡi rồng', 'cactus', lambda c: succulent(c, 'sea', 'aloe', 'gold', n=11)),
    ('Tử Tinh Quả', P, Th, 3.5, 'Chùm quả tím như sao', 'tree', lambda c: bush(c, 'fresh', 'violet', 'bunch', 8, 5.4)),
    ('Huyết Sâm', H, Do, 220, 'Sâm uống khí huyết của đất', 'root', lambda c: root(c, 'crimson', 'wine', 'red', 'man'), False, 'red'),
    ('Băng Liên', L, Do, 50, 'Sen kết từ hơi băng', 'lotus', lambda c: lotus(c, 'sky', 'white', 29, 'ice')),
    # ---- cấp 81 - 100
    ('Quỷ Diện Cô', P, N4, 4, 'Mũ nấm có mặt cười, dọa chim ăn hạt', 'mush', lambda c: fungus(c, 'toad', 'purple', 'ivory', 'violet', None, 1, 25, face='lemon'), NIGHT),
    ('Kim Châm Hoa', P, Ha, 3, 'Hoa hiên, nấu canh dưỡng huyết', 'leaf', lambda c: herb(c, 'fresh', 'amber', 'trumpet', 3, 13)),
    ('Lệ Chi', L, Ha, 40, 'Vải ngọt, phi ngựa dâng về kinh', 'tree', lambda c: tree(c, 'deep', 'coral', 'round', r=3.9, n=11)),
    ('Vân Nhứ Hoa', P, Th, 3, 'Bông mây, dệt đạo bào', 'tree', lambda c: bush(c, 'moss', 'white', 'bunch', 8, 6.2)),
    ('Long Cốt Quyết', P, N4, 4, 'Dương xỉ xương rồng, có từ thời cổ', 'leaf', lambda c: fern(c, 'mist', 7, 50, 'ivory')),
    ('Thược Dược', L, X, 33, 'Hoa tiễn biệt, dưỡng huyết', 'leaf', lambda c: bloom(c, 'fresh', 'magenta', 'peony', r=23, n=9, rows=2)),
    ('Mạn Đà La', L, Th, 44, 'Mê hoặc thần trí, dùng phải thật ít', 'leaf', lambda c: herb(c, 'plum', 'violet', 'trumpet', 3, 14), NIGHT, 'violet'),
    ('Thiên Ma', P, Do, 5, 'Củ không lá, trị đau đầu', 'bulb', lambda c: bellstalk(c, 'olive', 'amber', 'tower', n=7)),
    ('Hỏa Long Quả', L, Ha, 48, 'Thanh long lửa, vảy đỏ ruột trắng', 'cactus', lambda c: succulent(c, 'fresh', 'dragon')),
    ('Thiên Sơn Tuyết Liên', D, Do, 720, 'Trên đỉnh Thiên Sơn, trăm năm nở một lần', 'lotus', lambda c: lotus(c, 'white', 'cyan', 32, 'ice', 3, tips='cyan'), False, 'cyan'),
    ('Tang Thầm', P, X, 3, 'Dâu tằm chín đen', 'tree', lambda c: bush(c, 'fresh', 'blood', 'bunch', 9, 4.2)),
    ('Tử Đinh Hương', P, X, 3, 'Đinh hương tím thơm cả sườn núi', 'tree', lambda c: bush(c, 'deep', 'violet', 'bunch', 10, 7.4)),
    ('Thạch Hộc', L, X, 46, 'Lan mọc trên vách đá, dưỡng âm', 'leaf', lambda c: orchid(c, 'fresh', 'cream', 'gold', 'violet', 5, 9)),
    ('Huyết Chi', H, Th, 240, 'Linh chi đỏ như máu, nối kinh mạch', 'mush', lambda c: fungus(c, 'fan', 'blood', 'wine', 'red'), False, 'red'),
    ('Ngọc Trúc', P, X, 3.5, 'Chuỗi hoa ngọc dưới lá', 'bulb', lambda c: bellstalk(c, 'fresh', 'lime', 'arch')),
    ('Ma Tiêu', P, Th, 3, 'Tiêu tê, xua khí độc', 'tree', lambda c: bush(c, 'deep', 'coral', 'bunch', 11, 4.4)),
    ('Nguyệt Kiến Thảo', P, Ha, 4, 'Chỉ mở cánh khi thấy trăng', 'leaf', lambda c: herb(c, 'deep', 'lemon', 'daisy', 5, 10, petals=4, heart='lime'), NIGHT),
    ('Phượng Lê', L, Ha, 38, 'Dứa mắt phượng, giải rượu', 'cactus', lambda c: pineapple(c)),
    ('Vong Ưu Thảo', P, Ha, 3, 'Ngắm hoa quên muộn phiền', 'leaf', lambda c: herb(c, 'fresh', 'orange', 'trumpet', 5, 11)),
    ('Vạn Niên Linh Chi', T, N4, 1440, 'Vạn năm thành hình, cải tử hoàn sinh', 'mush', lambda c: fungus(c, 'fan', 'C8562A', 'brown', 'lemon', None, 3, 22), False, 'gold'),
    # ---- cấp 101 - 120
    ('Bạch Đậu Khấu', P, Ha, 3, 'Hạt thơm ấm dạ', 'leaf', lambda c: bush(c, 'fresh', 'cream', 'pod', 10)),
    ('Kim Tuyến Lan', L, Th, 36, 'Lá nhung viền chỉ vàng', 'leaf', lambda c: orchid(c, 'wine', 'white', 'gold', 'gold', 3, 11)),
    ('Thanh Liên', L, Ha, 50, 'Gần bùn mà không nhiễm', 'lotus', lambda c: lotus(c, 'jade', 'gold', 29, 'sea', 3, tips='lime')),
    ('Hắc Mẫu Đơn', H, X, 200, 'Mẫu đơn đen, đẹp và nguy hiểm', 'leaf', lambda c: bloom(c, 'pine', 'black', 'peony'), False, 'purple'),
    ('Mạch Môn', P, Do, 3, 'Củ nhỏ sinh tân dịch', 'grain', lambda c: herb(c, 'pine', 'indigo', 'ball', 4, 7, 2.6, 15, 43, droop=.8, spread=72)),
    ('Địa Hoàng', P, Th, 4, 'Củ vàng nuôi huyết', 'root', lambda c: root(c, 'amber', 'olive', None, 'claw', flower='rose')),
    ('Tuyết Nhung Hoa', P, Do, 3.5, 'Hoa phủ lông tuyết trên núi cao', 'leaf', lambda c: herb(c, 'mist', 'white', 'star', 3, 14, petals=9, heart='lemon')),
    ('Tử Tinh Bồ Đào', L, Th, 45, 'Nho tím, ủ thành quỳnh tương', 'vine', lambda c: vine(c, 'fresh', None, 'grape', 'purple')),
    ('Phượng Hoàng Hoa', H, Ha, 260, 'Hoa mọc nơi phượng hoàng từng đậu', 'flame', lambda c: bloom(c, 'rust', 'orange', 'star', 'lemon', 28, 9, 3), False, 'orange'),
    ('Long Huyết Thụ', D, Ha, 840, 'Nhựa đỏ như máu rồng, luyện thể', 'tree', lambda c: tree(c, 'deep', 'red', 'fan', '8A3B2E', 3.2, 9), False, 'red'),
    ('Tử Mễ', P, Th, 3, 'Gạo tím, cúng tổ sư', 'grain', lambda c: grain(c, 'fresh', 'violet', 'rice')),
    ('Kiếm Lan', P, Ha, 3.5, 'Lá như kiếm, hoa mọc từng bậc', 'grain', lambda c: herb(c, 'fresh', 'coral', 'spike', 3, 13, 3.8, 9, 50, spread=42)),
    ('Hồng Hạnh', L, X, 42, 'Cành hạnh vượt tường báo xuân', 'tree', lambda c: tree(c, 'fresh', None, 'round', flower='pink', r=6.4, n=11)),
    ('Kim Hổ Cầu', P, Ha, 5, 'Cầu gai vàng, giữ của trong nhà', 'cactus', lambda c: succulent(c, 'fresh', 'barrel', spine='gold')),
    ('Dạ Lai Hương', P, Ha, 4, 'Đêm xuống mới tỏa hương', 'vine', lambda c: vine(c, 'deep', None, 'flower', 'lime', 7, 'lemon'), NIGHT),
    ('Sơn Trà Hoa', L, Do, 35, 'Trà hoa đỏ nở giữa tuyết', 'tree', lambda c: bush(c, 'pine', 'red', 'flower', 7, 10)),
    ('Thủy Tinh Lan', H, Do, 230, 'Hoa trong suốt, sống bằng bóng tối', 'bulb', lambda c: bellstalk(c, 'silver', 'white', 'arch', 'sky', 5, 6.4), NIGHT, 'sky'),
    ('Đan Sâm', P, Th, 4, 'Củ đỏ hoạt huyết', 'root', lambda c: root(c, 'red', 'deep', None, 'claw', flower='violet')),
    ('Hồng Hoa', P, Ha, 3, 'Nhuộm đạo kỳ, tan máu bầm', 'leaf', lambda c: herb(c, 'fresh', 'orange', 'ball', 3, 11, cut=7, heart='red')),
    ('Kim Liên', H, Ha, 300, 'Sen vàng nâng bước người đắc đạo', 'lotus', lambda c: lotus(c, 'gold', 'amber', 30, 'sea', 3, tips='lemon'), False, 'gold'),
    # ---- cấp 121 - 140
    ('Thanh Vũ Quyết', P, X, 3.5, 'Lá xanh như lông chim loan', 'leaf', lambda c: fern(c, 'sea', 7, 50, 'lime')),
    ('Băng Cúc', L, Do, 40, 'Cúc băng, trị hỏa độc', 'leaf', lambda c: bloom(c, 'ice', 'sky', 'mum', 'white')),
    ('Long Trảo Căn', P, Th, 4.5, 'Rễ như vuốt rồng bám đá', 'root', lambda c: root(c, 'brown', 'olive', None, 'claw')),
    ('Huyết Ngọc Lan', L, Th, 52, 'Lan huyết ngọc, nhuận sắc', 'leaf', lambda c: orchid(c, 'pine', 'crimson', 'gold', 'cream')),
    ('Ngộ Đạo Trà', D, X, 960, 'Một chén trà, một lần ngộ đạo', 'tree', lambda c: tree(c, 'jade', None, 'cloud', flower='white', r=5, n=9), False, 'jade'),
    ('Tiên Đậu', P, X, 3, 'Đậu tiên, ăn một hạt no cả ngày', 'vine', lambda c: bush(c, 'fresh', 'lime', 'pod', 11)),
    ('Tử Kim Hồ Lô', H, Th, 280, 'Bầu tím vàng, thu được cả yêu quái', 'vine', lambda c: vine(c, 'plum', None, 'gourd', 'purple', 10, 'gold'), False, 'gold'),
    ('Nhật Luân Hoa', L, Ha, 38, 'Vành hoa như mặt trời giữa trưa', 'leaf', lambda c: bloom(c, 'fresh', 'amber', 'sun', 'red', 27)),
    ('Nguyệt Quang Hoa', L, Th, 46, 'Nở theo trăng tròn', 'leaf', lambda c: bloom(c, 'night', 'cream', 'star', 'sky', 25, 10, 2), NIGHT, 'cream'),
    ('Huyền Băng Thảo', P, Do, 4, 'Cỏ băng, chạm vào tê tay', 'leaf', lambda c: herb(c, 'ice', None, n=13, long=48, wide=4, droop=0, spread=70)),
    ('Kim Trúc', L, Th, 50, 'Trúc vàng, đốt nào cũng thẳng', 'shoot', lambda c: bamboo(c, 'gold', 'lime', 4)),
    ('Thực Nhân Hoa', L, Ha, 44, 'Hoa ăn thịt, nhớ đứng xa một bước', 'leaf', lambda c: trap(c)),
    ('San Hô Thảo', P, Ha, 4, 'San hô mọc trên cạn', 'mush', lambda c: fungus(c, 'coral', 'coral')),
    ('Thất Diệp Nhất Chi Hoa', L, X, 55, 'Bảy lá một hoa, rắn độc phải tránh', 'leaf', lambda c: whorl(c)),
    ('Tinh Thần Hoa', H, N4, 320, 'Hứng ánh sao, mỗi cánh một vì sao', 'leaf', lambda c: bloom(c, 'night', 'indigo', 'star', 'lemon', 27, 5, 2, wide=.42), NIGHT, 'lemon'),
    ('Phỉ Thúy Thái', P, X, 3.5, 'Cải phỉ thúy, cọng trắng lá xanh', 'leaf', lambda c: cabbage(c, 'jade', 'ivory', 'bok')),
    ('Long Nhãn', L, Th, 48, 'Mắt rồng, bổ tâm an giấc', 'tree', lambda c: tree(c, 'fresh', 'amber', 'round', r=3.6, n=11)),
    ('Hắc Kim Cô', P, Th, 5, 'Nấm đen đốm vàng', 'mush', lambda c: fungus(c, 'toad', 'black', 'ivory', 'gold', 'gold', 3)),
    ('Quỷ Đằng', H, Th, 270, 'Dây leo có mắt, canh vườn giúp chủ', 'vine', lambda c: vine(c, 'plum', None, 'eyes', 'purple'), NIGHT, 'violet'),
    ('Huyết Bồ Đề', D, N4, 1080, 'Quả bồ đề đỏ, trị trọng thương', 'tree', lambda c: tree(c, 'wine', 'red', 'cloud', '5A3428', 5, 10), False, 'red'),
    # ---- cấp 141 - 160
    ('Lưu Ly Thảo', P, X, 4, 'Hoa lưu ly, đừng quên ước hẹn', 'leaf', lambda c: herb(c, 'mist', 'sky', 'daisy', 7, 7.4, petals=5, heart='lemon')),
    ('Phật Thủ', L, Th, 50, 'Quả như bàn tay Phật, thơm cả điện', 'tree', lambda c: fingers(c)),
    ('Mặc Cúc', P, Th, 4, 'Cúc mực, khí tiết của ẩn sĩ', 'leaf', lambda c: bloom(c, 'pine', 'purple', 'mum', 'lemon')),
    ('Thiên Trúc Quỳ', P, X, 4, 'Chùm hoa đỏ đuổi muỗi', 'leaf', lambda c: herb(c, 'fresh', 'coral', 'ball', 3, 12, 7, cut=5)),
    ('Kim Mẫu Đơn', H, X, 340, 'Mẫu đơn vàng, vận nước hưng thịnh', 'leaf', lambda c: bloom(c, 'deep', 'gold', 'peony', 'red', 26), False, 'gold'),
    ('Băng Tinh Hoa', L, Do, 55, 'Cánh hoa là tinh thể băng', 'crystal', lambda c: crystal(c, 'sky', 'flower', second='white')),
    ('Hỏa Vân Chi', P, Ha, 5, 'Nấm mây lửa', 'mush', lambda c: fungus(c, 'shelf', 'red', 'brown', 'gold')),
    ('Hắc Liên', H, Do, 350, 'Sen đen dưới đầm sâu', 'lotus', lambda c: lotus(c, 'black', 'purple', 30, 'night', 3, tips='purple'), NIGHT, 'purple'),
    ('Ngân Hạnh', L, Th, 55, 'Bạch quả, lá vàng rụng như tiền', 'tree', lambda c: tree(c, 'E0B534', None, 'fan')),
    ('Phù Tang Thụ', T, Ha, 2160, 'Cây thần nơi mặt trời mọc', 'tree', lambda c: globe(c, '7A3E2A', 'red', 'orange', 'lemon'), False, 'orange'),
    ('Cửu Dương Hoa', L, Ha, 45, 'Chín cánh chín phần dương', 'flame', lambda c: bloom(c, 'olive', 'lemon', 'star', 'red', 26, 9, 2, wide=.34), False, 'amber'),
    ('Lôi Văn Thảo', P, Ha, 4.5, 'Lá in vân sấm', 'leaf', lambda c: herb(c, 'indigo', 'lemon', 'star', 3, 10, cut=9)),
    ('Thanh Long Đằng', L, X, 55, 'Hoa rủ như râu rồng xanh', 'vine', lambda c: vine(c, 'sea', None, 'rain', 'jade')),
    ('Vô Hoa Quả', P, Th, 5, 'Kết quả mà chẳng thấy hoa', 'tree', lambda c: bush(c, 'moss', 'purple', 'berry', 7, 5.6, leafsize=7)),
    ('Huyễn Điệp Hoa', L, X, 42, 'Hoa hóa bướm khi gió qua', 'leaf', lambda c: orchid(c, 'sea', 'sky', 'lemon', 'violet', 5, 11)),
    ('Kim Sâm', H, Do, 360, 'Sâm vàng ngàn năm, biết chạy trốn', 'root', lambda c: root(c, 'gold', 'lime', 'red', 'man'), False, 'gold'),
    ('Hải Đường', P, X, 4.5, 'Hải đường say giấc xuân', 'tree', lambda c: bush(c, 'fresh', 'pink', 'flower', 11, 7.4)),
    ('Ám Dạ Tường Vi', L, N4, 50, 'Tường vi đêm, gai có độc', 'tree', lambda c: bush(c, 'plum', 'magenta', 'flower', 7, 10, heart='lemon'), NIGHT, 'magenta'),
    ('Thủy Tinh Cô', P, Do, 5, 'Nấm trong như thủy tinh', 'mush', lambda c: fungus(c, 'toad', 'silver', 'white', 'sky', None, 5)),
    ('Cửu U Minh Hoa', D, Do, 1200, 'Mọc bên suối Cửu U, soi đường luân hồi', 'bulb', lambda c: bloom(c, 'night', 'cyan', 'lycoris', 'white', leaves=2), NIGHT, 'cyan'),
    # ---- cấp 161 - 180
    ('Phong Tín Tử', P, X, 4, 'Hoa đưa tin theo gió', 'bulb', lambda c: herb(c, 'fresh', 'indigo', 'spike', 1, 22, 5, 7, 38)),
    ('Thiên Nhãn Thảo', L, N4, 48, 'Mắt trời, nhìn thấu ẩn thân', 'leaf', lambda c: bloom(c, 'deep', 'violet', 'eye', 'gold')),
    ('Xích Diễm Thảo', P, Ha, 5, 'Cỏ cháy mà không tàn', 'flame', lambda c: blaze(c, kind='grass')),
    ('Nguyệt Quế', H, Th, 330, 'Cây quế trên cung trăng', 'tree', lambda c: tree(c, 'sea', None, 'round', flower='lemon', r=5.4, n=11), NIGHT, 'cream'),
    ('Bạch Ngọc Trúc', L, Do, 55, 'Trúc trắng như ngọc giữa tuyết', 'shoot', lambda c: bamboo(c, 'ivory', 'mist', 4, 'B9CF8E')),
    ('Tử Tinh Thảo', P, N4, 5, 'Tinh thể tím mọc như cỏ', 'crystal', lambda c: crystal(c, 'violet')),
    ('Huyết Mai Khôi', L, Ha, 40, 'Hồng nhung đỏ thẫm', 'leaf', lambda c: bloom(c, 'deep', 'crimson', 'rose')),
    ('Cửu Vĩ Thảo', P, Th, 5, 'Bông mềm như chín đuôi hồ ly', 'grain', lambda c: reeds(c, 'fresh', 'amber', 'tail')),
    ('Ngọc Tủy Chi', H, N4, 350, 'Linh chi hấp thụ tủy ngọc', 'mush', lambda c: fungus(c, 'fan', 'jade', 'ivory', 'cream'), False, 'jade'),
    ('Xích Huyết Phong', D, Th, 900, 'Phong đỏ, thu về nhuộm cả núi', 'tree', lambda c: tree(c, 'red', None, 'cloud'), False, 'coral'),
    ('Kinh Cức Hoa', P, N4, 5, 'Hoa gai, càng khổ càng nở', 'leaf', lambda c: bloom(c, 'mist', 'magenta', 'protea', 'pink')),
    ('Băng Bạc Hà', P, Do, 4, 'Mát lạnh tới tận đan điền', 'leaf', lambda c: herb(c, 'ice', 'white', 'spike', 3, 9, 7, 11, 36, cut=7)),
    ('Song Sinh Hoa', H, X, 340, 'Một cành hai số phận', 'leaf', lambda c: twin(c), False, 'violet'),
    ('Long Châu Quả', L, Ha, 58, 'Quả tròn như ngọc rồng ngậm', 'tree', lambda c: bush(c, 'sea', 'gold', 'berry', 5, 8.4), False, 'gold'),
    ('Thái Tuế', T, N4, 2880, 'Khối thịt linh dưới đất, cắt rồi lại mọc', 'mush', lambda c: fungus(c, 'lump', 'wine', 'brown', 'gold'), False, 'crimson'),
    ('Vân Tùng', L, Do, 56, 'Tùng mây đứng gió nghìn năm', 'tree', lambda c: tree(c, 'pine', None, 'pine')),
    ('Mạn Thiên Tinh', P, X, 5, 'Hoa li ti như sao đầy trời', 'leaf', lambda c: bush(c, 'mist', 'white', 'flower', 12, 5)),
    ('Thủy Tinh Qua', L, Ha, 52, 'Dưa thủy tinh, bổ ra toàn nước ngọt', 'vine', lambda c: melon(c, 'cyan', -.16, 'sea', 'stripe')),
    ('Khô Lâu Hoa', H, N4, 360, 'Nở trên chiến trường xưa', 'leaf', lambda c: bloom(c, 'plum', 'purple', 'skull', 'cyan'), NIGHT, 'cyan'),
    ('Kiến Mộc', T, X, 3600, 'Cây thần nối trời với đất', 'tree', lambda c: globe(c, '6E5A3A', 'fresh', 'lime', 'cyan'), False, 'lime'),
    # ---- cấp 181 - 201
    ('Thất Sắc Mễ', P, Th, 5, 'Gạo bảy màu, mỗi bông một vị', 'grain', lambda c: grain(c, 'fresh', 'gold', 'rice', 7, ('red', 'orange', 'lemon', 'lime', 'cyan', 'blue', 'violet'))),
    ('Cẩm Tú Cầu', P, Ha, 5, 'Đổi màu theo linh khí của đất', 'tree', lambda c: bloom(c, 'deep', 'sky', 'hydrangea', 'white')),
    ('Lưu Tinh Hoa', L, Th, 55, 'Nở đúng đêm sao rơi', 'leaf', lambda c: herb(c, 'night', 'gold', 'star', 5, 12, petals=5, heart='white'), NIGHT, 'gold'),
    ('Hỏa Tinh Quả', L, Ha, 58, 'Quả sao lửa, làm mồi cho lò đan', 'flame', lambda c: bush(c, 'rust', 'orange', 'star', 7, 10, heart='lemon'), False, 'orange'),
    ('Vạn Niên Thanh', P, Do, 6, 'Xanh mãi, quả đỏ báo phúc', 'leaf', lambda c: herb(c, 'deep', None, n=9, long=48, wide=8.4, spread=58, berry='red', size=4)),
    ('Cửu Chuyển Kim Liên', D, Ha, 1080, 'Chín lần chuyển hóa mới nở', 'lotus', lambda c: lotus(c, 'gold', 'red', 32, 'jade', 3, tips='coral'), False, 'gold'),
    ('Quy Giáp Thảo', P, N4, 6, 'Mai rùa mọc rễ, tăng phòng ngự', 'cactus', lambda c: melon(c, 'moss', 0, 'olive', 'net', flower='lemon')),
    ('Khổng Tước Thảo', L, X, 58, 'Lá xòe như đuôi công', 'leaf', lambda c: fern(c, 'sea', 7, 50, None, ('teal', 'gold', 'indigo'))),
    ('Đế Vương Hoa', H, Ha, 360, 'Vua các loài hoa', 'leaf', lambda c: bloom(c, 'mist', 'rose', 'protea', 'cream', 29), False, 'pink'),
    ('Nhật Nguyệt Quả', H, N4, 360, 'Cành ngày kết vàng, cành đêm kết bạc', 'tree', lambda c: tree(c, 'deep', ('gold', 'sky'), 'cloud', r=6.2, n=8), False, 'cream'),
    ('Tiên Linh Cô', P, X, 6, 'Vòng nấm nơi tiên nữ múa', 'mush', lambda c: fungus(c, 'toad', 'pink', 'white', 'cream', 'white', 5)),
    ('Thanh Long Sâm', D, Do, 1200, 'Sâm quấn long khí, có vảy xanh', 'root', lambda c: root(c, 'jade', 'sea', 'lemon', 'man'), False, 'jade'),
    ('Vũ Y Hoa', L, X, 60, 'Cánh nhẹ như áo lông vũ', 'leaf', lambda c: bloom(c, 'sea', 'pink', 'lily', 'lemon', 27, wide=.24)),
    ('Phù Vân Hoa', P, Th, 6, 'Hoa tụ như mây trôi', 'leaf', lambda c: herb(c, 'mist', 'white', 'ball', 5, 11)),
    ('Tam Sinh Thạch Hoa', H, N4, 360, 'Ba bông nở trên đá ba kiếp', 'crystal', lambda c: stonebloom(c), False, 'violet'),
    ('Phượng Hoàng Mộc', D, Ha, 1200, 'Gỗ phượng, lửa thiêu lại đâm chồi', 'tree', lambda c: tree(c, 'fresh', None, 'fan', flower='red', r=6.2, n=11), False, 'orange'),
    ('Luân Hồi Quả', T, N4, 4320, 'Quả đen quả trắng, nhân và quả', 'tree', lambda c: orbtree(c), False, 'violet'),
    ('Hỗn Độn Thanh Liên', T, X, 5040, 'Sen xanh từ thuở hỗn độn', 'lotus', lambda c: lotus(c, 'teal', 'gold', 33, 'night', 3, tips='cyan'), False, 'cyan'),
    ('Bất Tử Thảo', T, N4, 5400, 'Một ngọn cỏ, một mạng người', 'leaf', lambda c: herb(c, 'gold', 'cyan', 'flame', 5, 13, 5, 11, 40, heart='white'), False, 'lemon'),
    ('Thế Giới Thụ', T, N4, 5400, 'Mỗi chiếc lá là một thế giới', 'tree', lambda c: globe(c, '7A5636', 'teal', 'jade', 'lemon'), False, 'jade'),
    ('Thiên Đạo Hoa', T, N4, 5760, 'Hoa của đạo trời, vườn nào nở được là đắc đạo', 'crystal', lambda c: bloom(c, 'gold', 'white', 'star', 'gold', 31, 12, 3), False, 'lemon'),
)]

assert len(HERBS) == 200 and len({h.name for h in HERBS}) == 200


def paint(row, seed):
    c = Canvas(seed)
    row.draw(c)
    strength = (0, .30, .42, .55, .66)[row.rank]
    return c.image(C_(row.glow) if row.glow else None, strength, (0, 0, 1, 3, 5)[row.rank], reach=5 + (row.rank == T))


# ---- cân bằng
RANK = (1, 1.1, 1.25, 1.5, 2)


def nice(v):
    step = 1 if v < 200 else 5 if v < 1000 else 10 if v < 5000 else 50 if v < 20000 else 500
    return max(1, int(round(v / step)) * step)


def numbers(level, row):
    """Giá hạt, giá bán, giây, kinh nghiệm, điểm. Cây lâu năm lời hơn mỗi ô nhưng kém hơn mỗi phút."""
    m = row.minutes
    price = (10 + 1.2 * level) * m ** .72 * RANK[row.rank]
    exp = (10 + .72 * level) * m ** .68 * RANK[row.rank]
    return nice(price * .42), nice(price), int(m * 60), nice(exp), nice(exp * 1.5)
