# Kế hoạch tổng thể – Game Studio Tycoon (tên tạm)

Dec 15, 2026 · @Tran Dai

## Tóm tắt dự án

Game mô phỏng điều hành studio làm game, đồ họa pixel art isometric độ phân giải cao, phong cách cozy, cho iOS và Android trên cả phone lẫn tablet. Game miễn phí, kiếm tiền bằng quảng cáo có thưởng mà người chơi tự chọn xem. Một người phát triển cùng các AI agent, mục tiêu ra mắt sau khoảng 10–12 tháng.

**Pitch (tiếng Anh, dùng cho store):** Build a game studio from a tiny garage to a global hit-maker — hire quirky devs, chase wild trends, and keep your games alive long after launch.

| Hạng mục | Đề xuất |
| --- | --- |
| Tên | "Indie to Empire" (đã chọn; cần kiểm tra nhãn hiệu trước khi công bố) |
| Thể loại | Tycoon / management sim, phiên chơi 5–15 phút, có tiến trình offline nhẹ |
| Thị trường | Toàn cầu, ưu tiên Mỹ. Ra mắt bằng tiếng Anh, thêm ngôn ngữ sau |
| Người chơi mục tiêu | Người lớn 18–40 thích game quản lý cozy: fan Kairosoft, Two Point, Game Dev Tycoon |
| Phân loại độ tuổi | 12+ / Teen, không nhắm trẻ em, để tránh các ràng buộc quảng cáo cho trẻ em |
| Nền tảng | iOS và Android, phone và tablet, màn hình ngang |
| Kiếm tiền | Quảng cáo có thưởng tự nguyện, cộng một gói mua một lần để tắt quảng cáo (xem phần Economy) |
| Engine | Unity 6 (2D, Pixel Perfect Camera), Godot là phương án dự phòng (xem phần Tech stack) |
| Đội ngũ | 1 người + AI agent, thuê ngoài một phần art và âm thanh |

**Ba trụ cột thiết kế.** Mọi tính năng phải phục vụ ít nhất một trụ cột, nếu không thì cắt.

1. **Con người làm nên game.** Nhân viên có cá tính, quan hệ và ước mơ riêng. Câu chuyện của họ là thứ người chơi nhớ và kể lại.
2. **Game là thứ sống.** Ra mắt chỉ là giữa chặng: vá lỗi, DLC, cộng đồng, streamer quyết định game sống hay chết.
3. **Studio hỗn loạn mà dễ thương.** Văn phòng pixel isometric để ngắm, trang trí và cười, tận dụng tối đa màn hình tablet.

## Điểm khác biệt so với Game Dev Story

Bản 1.0 dồn sức vào ba thứ: nhân viên có cá tính, đời sống của game sau ra mắt, và văn phòng pixel isometric đẹp. Thị trường động và thẻ tính năng làm ở mức nhẹ. Nhiều kịch bản và New Game+ để dành cho bản cập nhật sau ra mắt.

| Hệ thống | Game Dev Story | Game của mình | Mức đầu tư ở bản 1.0 |
| --- | --- | --- | --- |
| Nhân viên | Bảng chỉ số, lên level | Tính cách, mối quan hệ, mức năng lượng, ước mơ riêng; có thể nghỉ việc mở studio đối thủ | Trụ cột |
| Sau ra mắt | Bán xong là hết | Vá lỗi, DLC, cập nhật nội dung, streamer, review bombing, cộng đồng fan | Trụ cột |
| Văn phòng | Pixel nhỏ, góc nghiêng, bố trí cố định | Pixel art isometric độ phân giải cao, tự đặt phòng và đồ, nhân vật đi lại, ngày và đêm | Trụ cột |
| Thiết kế game | Thể loại × chủ đề | Thể loại × chủ đề + 3 "thẻ tính năng" (multiplayer, open world, crafting…) với đánh đổi quy mô và deadline | Nhẹ |
| Thị trường | Gần như tĩnh | Xu hướng lên xuống, 3–4 studio đối thủ AI có tính cách, sự kiện ngành nhại đời thật | Nhẹ |
| Phát lại | Hết 20 năm là xong | Nhiều kịch bản khởi đầu, chọn thành phố, New Game+ giữ di sản | Sau ra mắt |

**Vì sao chọn ba trụ cột này:**

- Nhân viên có cá tính sinh ra câu chuyện, và câu chuyện là thứ người chơi chụp màn hình, chia sẻ, kéo người khác vào chơi.
- Giai đoạn sau ra mắt sửa đúng điểm yếu lớn nhất của Game Dev Story: cuối game lặp lại. Mỗi game của người chơi giờ có vòng đời riêng cần chăm.
- Văn phòng pixel isometric là điểm bán hàng nhìn thấy ngay trên ảnh store, và là nơi tablet tỏa sáng.

**Những gì cố ý không làm ở bản 1.0:** multiplayer thật, chat, gacha nhân viên, năng lượng giới hạn lượt chơi. Chúng làm phình phạm vi hoặc đi ngược mục tiêu "quảng cáo không phá trải nghiệm".

## Core loop và hệ thống gameplay

Mỗi vòng chơi đi qua năm bước: lên ý tưởng, phát triển, ra mắt, vận hành sau ra mắt, rồi tái đầu tư vào studio. Một game nhỏ mất 5–10 phút thật; một lượt chơi trọn chiến dịch nhắm 15–25 giờ (con số sẽ cân chỉnh khi playtest).

*Diagram: Mỗi game đi qua năm bước, và Vận hành là bước mới (vòng chơi chính · 5 bước)*

Bốn bước đầu Game Dev Story đều có; bước Vận hành (tô màu) là phần mới, biến mỗi game đã ra mắt thành thứ cần chăm sóc tiếp.

### Nhân viên

- **Kỹ năng:** Code, Art, Sound, Design, Writing, cộng Tốc độ.
- **Tính cách:** mỗi người 1–2 nét trong khoảng 20 nét, ví dụ Perfectionist (chất lượng cao, làm chậm), Night Owl (làm tốt ban đêm), Hype Machine (giỏi marketing), Lone Wolf (làm một mình tốt hơn).
- **Quan hệ:** cặp bạn thân làm chung thì tăng hiệu suất, cặp mâu thuẫn thì giảm. Quan hệ thay đổi theo thời gian làm chung.
- **Năng lượng:** giảm khi crunch, hồi ở phòng giải lao. Cạn năng lượng thì burnout và phải nghỉ phép.
- **Ước mơ:** ví dụ "muốn làm một game kinh dị". Đáp ứng thì tăng trung thành và có thưởng; bỏ qua lâu thì người đó có thể nghỉ việc, thậm chí mở studio đối thủ.
- **Tuyển dụng:** đăng tin, thuê headhunter, gặp ở hội chợ game; thỉnh thoảng xuất hiện nhân vật huyền thoại hiếm (nhại các nhà làm game nổi tiếng nhưng hoàn toàn hư cấu).

### Tạo một game

1. Chọn thể loại (12 lúc đầu, mở dần), chủ đề (30+), nền tảng (console hư cấu), quy mô (nhỏ / vừa / lớn / AAA) và 3 thẻ tính năng.
2. Xếp đội cho dự án. Tính cách và quan hệ trong đội ảnh hưởng kết quả.
3. Phát triển qua ba giai đoạn: Prototype, Production, Polish. Ở mỗi giai đoạn, người chơi chỉnh trọng tâm giữa Gameplay, Đồ họa, Cốt truyện, Âm thanh.
4. Sự kiện trong quá trình làm, mỗi cái là một lựa chọn có hệ quả: lỗi nghiêm trọng, ý tưởng đột phá, hai người cãi nhau, đối thủ ra game cùng thể loại.
5. Cuối cùng quyết định ra mắt đúng hạn với số bug hiện có, hay lùi lịch và crunch.

Cơ chế khám phá combo thể loại × chủ đề vẫn giữ, vì đó là niềm vui cốt lõi của thể loại này.

### Ra mắt và đánh giá

- Bốn nhà phê bình hư cấu, mỗi người một gu riêng, cộng điểm người dùng.
- Doanh số chạy theo đường cong hype. Chiến dịch marketing và hội chợ game (nhại E3, Gamescom) đẩy hype trước khi ra mắt.
- Giải thưởng cuối năm cho studio và từng nhân viên.

### Sau ra mắt

- Mỗi game đang hoạt động có hai chỉ số: số người chơi và tâm trạng cộng đồng.
- Hành động có thể làm: vá lỗi, cập nhật nội dung, bán DLC, làm bản remaster hoặc phần tiếp theo.
- Sự kiện: streamer nổi tiếng chơi game của bạn và nó viral, bị review bombing, cộng đồng speedrun hoặc mod nổi lên.
- Từ thời kỳ online trở đi mở thêm game dạng live-service có các mùa (season).
- Mỗi game đang hoạt động cần người vận hành, nên số game sống cùng lúc bị giới hạn bởi nhân sự. Đây là bài toán phân bổ mới mà Game Dev Story không có.

### Thị trường và đối thủ

- Mỗi thể loại có thanh xu hướng lên xuống theo chu kỳ. Đi đúng sóng thì bán chạy; đi ngược sóng nhưng làm cực hay thì có thể tạo ra xu hướng mới.
- 3–4 studio đối thủ do AI điều khiển, mỗi studio một tính cách: gã khổng lồ tham lam, indie nghệ sĩ, studio sao chép.
- Bảng xếp hạng doanh thu hằng năm để người chơi so với đối thủ.

### Dòng thời gian

Chiến dịch chính đi từ đầu thập niên 1980 tới thập niên 2030, qua năm kỷ nguyên: Arcade và 8-bit, 16-bit và CD, 3D và online, Mobile và indie, Streaming, VR và AI. Mỗi kỷ nguyên có console hư cấu riêng, thể loại mới và sự kiện ngành riêng.

### Văn phòng

- Studio lớn lên qua năm cấp: garage, căn hộ, văn phòng thuê, tòa nhà riêng, campus.
- Mỗi loại phòng mở một chức năng: phòng dev, phòng họp, phòng giải lao, QA lab, phòng thu âm, phòng server, phòng marketing.
- Đồ trang trí tăng tâm trạng nhân viên, và cũng là thứ người chơi muốn sưu tầm.

### Mục tiêu và tiến trình

- Mỗi kỷ nguyên là một chương với 3–5 mục tiêu, giúp người chơi mới luôn biết làm gì tiếp theo.
- Có thành tựu, giải thưởng và một bảng "Hall of Fame" lưu các game hay nhất.
- Kết thúc chiến dịch, người chơi nhận điểm di sản (sau này dùng cho New Game+).

## Economy và quảng cáo

Quảng cáo chỉ xuất hiện khi người chơi tự bấm xem để nhận thưởng; không có quảng cáo chen ngang và không có banner. Người chơi có thể chơi hết game mà không xem quảng cáo nào: quảng cáo chỉ giúp nhanh hơn, không mở khóa nội dung.

### Tài nguyên trong game

- **Tiền:** kiếm từ doanh số game và DLC, dùng trả lương, thuê, xây phòng, marketing.
- **Điểm nghiên cứu:** sinh ra khi làm game, dùng mở thể loại, thẻ tính năng, công nghệ.
- **Fan:** tăng theo chất lượng game, quyết định doanh số khởi điểm của game sau.
- Không có tiền tệ cao cấp mua bằng tiền thật. Điều này giữ game công bằng và đúng tinh thần "không phá trải nghiệm".

### Các vị trí quảng cáo có thưởng

| Vị trí | Phần thưởng | Giới hạn đề xuất |
| --- | --- | --- |
| Ngày ra mắt game mới | Nhân đôi doanh thu tuần đầu | 1 lần mỗi game |
| Quay lại sau khi offline | Nhân đôi tiền kiếm được lúc vắng mặt | 1 lần mỗi lần quay lại |
| Nhà đầu tư ghé thăm văn phòng | Một khoản tiền hoặc điểm nghiên cứu | Xuất hiện ngẫu nhiên, tối đa vài lần mỗi ngày |
| Nhân viên kiệt sức | Hồi đầy năng lượng ngay | Có thời gian chờ giữa hai lần |
| Tuyển dụng | Làm mới danh sách ứng viên miễn phí | Có thời gian chờ |
| Sự kiện trong lúc phát triển | Thêm một lựa chọn tốt hơn | 1 lần mỗi game |

Giới hạn tổng khoảng 8–10 lượt xem mỗi ngày; con số chính xác sẽ chỉnh sau khi soft launch. Mỗi vị trí được lồng vào thế giới game (nhà đầu tư, tin tức ngành) thay vì một nút "Xem quảng cáo" khô khan.

### Gói mua một lần

Gói "Studio Owner" (giá đề xuất khoảng $4.99): nhận thưởng của các vị trí trên mà không cần xem quảng cáo, kèm một bộ đồ trang trí độc quyền. Đây là lối thoát cho người ghét quảng cáo, và thường là nguồn doanh thu ổn định nhất của mô hình này. Sau ra mắt có thể bán thêm gói trang trí thuần thẩm mỹ.

### Hạ tầng quảng cáo

- Google AdMob làm mạng chính, bật mediation để nhiều mạng cạnh tranh giá.
- Hiện bảng xin đồng ý của Google (UMP) cho người dùng ở châu Âu, và bảng App Tracking Transparency trên iOS.
- Theo dõi bằng Firebase Analytics: số lượt xem mỗi người mỗi ngày, vị trí nào được bấm nhiều, giữ chân ngày 1 và ngày 7.

### Cân bằng economy

Đường cong tiền, lương, giá và doanh số được mô hình hóa trong một bảng tính, kèm một script mô phỏng chạy hàng nghìn lượt chơi tự động. Mục tiêu là người không xem quảng cáo vẫn tiến đều, còn người xem quảng cáo nhanh hơn khoảng 20–30%.

## Định hướng hình ảnh và UI

Phong cách: pixel art isometric độ phân giải cao, ấm áp kiểu "cozy", tham khảo Bedside Manor: Hospital Tycoon. Khác Kairosoft ở độ phân giải cao hơn, góc isometric, bảng màu pastel, animation mượt hơn, và đồ đạc đổi theo từng kỷ nguyên.

### Nguyên tắc hình ảnh

- **Góc nhìn:** isometric cố định, không xoay camera. Tường thấp ngang hông kèm cửa sổ kính, nên luôn thấy bên trong mọi phòng.
- **Màu sắc:** nền kem ấm; mỗi loại phòng một màu sàn riêng để nhận ra ngay; viền màu sẫm mềm, không dùng đen tuyền. Mỗi kỷ nguyên đổi nhẹ tông màu (thập niên 80 neon, thập niên 90 pastel…).
- **Đồ đạc theo kỷ nguyên:** máy CRT, rồi màn hình phẳng, rồi kính VR; máy arcade, kệ console, tủ server. Văn phòng tự kể chuyện thời gian trôi qua.
- **Nhân vật:** cao khoảng 40 px, to hơn tham chiếu một chút để thấy biểu cảm. Vẽ 2 hướng rồi lật gương thành 4; ghép lớp thân, tóc, áo, phụ kiện và đổi palette để tạo hàng trăm nhân viên. Chạm vào nhân viên mở ảnh chân dung pixel lớn, biểu cảm theo tâm trạng.
- **Hoạt cảnh:** gõ phím, cãi nhau, ngủ gục, ăn mừng khi game được 9 điểm. Đây là "linh hồn" của trụ cột 3.
- **Thông số kỹ thuật:** ô sàn 64×32 px; chỉ phóng theo bội số nguyên (2×, 3×, 4×) để pixel luôn sắc nét; phone thấy ít bản đồ hơn, tablet thấy nhiều hơn.

### Cách làm art khi chỉ có một người

- Mua bộ asset isometric pixel có sẵn (ví dụ trên itch.io) cho sàn, tường, đồ đạc cơ bản, rồi chỉnh lại theo bảng màu riêng.
- Thuê một pixel artist chính cho những thứ quyết định bản sắc: bộ nhân vật ghép lớp, chân dung, đồ đạc đặc trưng từng kỷ nguyên, icon app, key art cho store.
- Agent vẽ sprite tạm bằng code cho prototype; asset cuối cùng cần người vẽ bằng Aseprite để đúng lưới pixel và nhất quán.

### UI cho phone và tablet

| Thành phần | Phone (ngang) | Tablet |
| --- | --- | --- |
| Bố cục chính | Cảnh văn phòng toàn màn hình, thanh điều hướng 5 mục ở cạnh dưới | Cảnh văn phòng bên trái, panel thông tin cố định bên phải |
| Panel chi tiết | Trượt ra từ cạnh phải, che một phần cảnh | Mở trong cột phải, không che văn phòng |
| Năm mục điều hướng | Studio, Dự án, Nhân sự, Thị trường, Nghiên cứu | Như phone |
| Kích thước chạm | Tối thiểu 44 pt | Tối thiểu 44 pt |

- UI phẳng bo tròn, font tròn dễ đọc, vẽ ở độ phân giải gốc của máy và đặt trên nền pixel art. Hỗ trợ phóng to chữ và bảng màu thân thiện với người mù màu.
- Hiệu năng: game 2D nhẹ, mục tiêu 60 fps kể cả trên Android cấu hình yếu.

### Âm thanh

Nhạc đổi theo kỷ nguyên: chiptune ở thập niên 80, rồi tới lo-fi và jazz vui tươi ở các thời kỳ sau. Nguồn: mua giấy phép từ thư viện nhạc hoặc thuê nhạc sĩ freelance. Hiệu ứng âm thanh lấy từ thư viện có giấy phép thương mại.

## Nội dung và tông giọng

Giọng văn ấm áp, dí dỏm, nhại ngành game một cách trìu mến. Không chế giễu người thật, không đùa có ác ý. Người chơi đã làm trong ngành game phải bật cười vì thấy đúng quá.

- **Mọi tên đều hư cấu:** console, studio đối thủ, nhà phê bình, hội chợ, nhân vật huyền thoại. Tên gợi được thời kỳ (ví dụ một console tên "Nova 8" cho thập niên 80) nhưng không na ná nhãn hiệu thật.
- **Sự kiện ngành nhại đời thật:** cơn sốt battle royale, tranh cãi loot box, game ra mắt đầy bug rồi "hồi sinh" sau hai năm vá lỗi.
- **Khối lượng chữ ước tính cho bản 1.0:** khoảng 150–200 sự kiện ngắn, 20 nét tính cách, 30+ chủ đề, 12+ thể loại, 15–20 console, lời nhận xét của nhà phê bình. Agent viết nháp, bạn duyệt.
- **Ngôn ngữ:** ra mắt bằng tiếng Anh. Sau đó thêm theo thứ tự thị trường, ví dụ Tây Ban Nha, Bồ Đào Nha (Brazil), Đức, Pháp, Nhật, và tiếng Việt. Chữ hài khó dịch, nên cần người bản ngữ duyệt lại bản dịch của AI.
- **Hướng dẫn chơi:** 10 phút đầu là một câu chuyện ngắn ở garage, dạy từng hệ thống qua việc làm game đầu tiên, không dùng bức tường chữ.

## Tech stack và kiến trúc

Đề xuất dùng Unity 6 (bản LTS mới nhất) và C#, làm game 2D isometric. Lý do chính: game mobile kiếm tiền bằng quảng cáo là đúng sở trường của Unity, có SDK quảng cáo và mua trong app chính thức, kho asset lớn. Godot là phương án dự phòng.

### Vì sao Unity thay vì Godot

| Tiêu chí | Unity | Godot 4 |
| --- | --- | --- |
| 2D isometric pixel | Tilemap isometric, Pixel Perfect Camera | Rất mạnh về 2D |
| Quảng cáo và mediation | SDK chính thức của AdMob, AppLovin MAX, LevelPlay | Plugin cộng đồng cho AdMob trên Android và iOS ([Poing Studios](https://www.godotengine.org/asset-library/asset/2063)) |
| Mô hình kiếm tiền đã được chứng minh | Có nhiều game free-to-play có quảng cáo | Các game mobile Godot thành công gần đây chủ yếu bán đứt ([Ziva, 4/2026](https://ziva.sh/blogs/godot-mobile)) |
| AI agent viết code | Tốt với C#; file scene khó sửa bằng tay hơn | Rất tốt, mọi file đều là văn bản |
| Chi phí | Gói Personal miễn phí dưới ngưỡng doanh thu Unity quy định | Miễn phí hoàn toàn |

### Kiến trúc

- **Lõi mô phỏng viết bằng C# thuần, tách khỏi Unity.** Toàn bộ logic (nhân viên, dự án, thị trường, economy) chạy được không cần màn hình. Nhờ vậy agent có thể viết unit test và chạy mô phỏng hàng nghìn lượt chơi để cân bằng.
- **Nội dung là dữ liệu.** Thể loại, chủ đề, tính cách, sự kiện, console đều nằm trong file JSON. Thêm nội dung không cần sửa code, và agent viết nội dung có thể làm song song với agent viết code.
- **Lớp hiển thị** đọc trạng thái từ lõi mô phỏng và chỉ lo vẽ sprite, hoạt cảnh, UI.
- **Thời gian chạy theo nhịp (tick).** Khi người chơi quay lại, tiến trình lúc vắng mặt được tính bù, có giới hạn trần.
- **Lưu game:** lưu cục bộ, đồng bộ đám mây qua Game Center và Google Play Games.

### Dịch vụ

- Quảng cáo: chọn một trong AdMob mediation, AppLovin MAX hoặc LevelPlay ở giai đoạn prototype.
- Mua trong app: Unity IAP.
- Firebase Analytics, Crashlytics và Remote Config, để chỉnh giới hạn quảng cáo hay độ khó mà không cần ra bản cập nhật.

### Hạ tầng làm việc

- Code trên GitHub. Build tự động bằng GitHub Actions và GameCI, đẩy lên store bằng Fastlane.
- **Build iOS bắt buộc cần macOS và Xcode.** Nếu bạn không có Mac, có thể dùng dịch vụ build Mac trên đám mây như Codemagic hoặc runner macOS của GitHub, nhưng một chiếc Mac mini cũ sẽ giúp debug iOS dễ hơn nhiều.
- Thiết bị test thật tối thiểu: một iPhone tầm trung, một iPad, một Android tầm trung, một Android cấu hình yếu.

## Quy trình một người với các AI agent

Bạn đóng vai giám đốc sáng tạo và người duyệt cuối; tám agent chuyên trách làm phần lớn việc code, nội dung, cân bằng và kiểm thử. Các agent được định nghĩa thành file cấu hình ngay trong repo (ví dụ thư mục `.claude/agents/` khi dùng Claude Code), mỗi agent có vai trò, công cụ và quy tắc riêng.

### Các agent

| Agent | Việc chính | Đầu ra |
| --- | --- | --- |
| Producer | Chia kế hoạch thành task, giao việc, theo dõi tiến độ | Issue trên GitHub, báo cáo tuần |
| Game Designer | Viết spec từng hệ thống, quy tắc, schema dữ liệu nội dung | Tài liệu thiết kế, file schema |
| Simulation Programmer | Viết lõi mô phỏng C# thuần kèm unit test | Code lõi, test |
| Client Programmer | Scene Unity, UI, camera, hoạt cảnh, tích hợp quảng cáo và IAP | Code client, prefab |
| Content Writer | Sự kiện, tính cách, chủ đề, lời phê bình, theo hướng dẫn giọng văn | File JSON nội dung |
| Economy Balancer | Chạy mô phỏng hàng loạt, đề xuất chỉnh số | Báo cáo cân bằng, file tham số |
| QA Reviewer | Review code của agent khác, viết test, kiểm tra ngân sách hiệu năng | Nhận xét review, báo lỗi |
| Release | Build, Fastlane, mô tả store, nhãn quyền riêng tư | Bản build, bộ hồ sơ store |

### Một task đi qua quy trình thế nào

1. Producer tạo issue từ kế hoạch, có tiêu chí hoàn thành rõ ràng.
2. Game Designer viết hoặc cập nhật spec nếu task cần.
3. Agent phụ trách làm trên một nhánh riêng và mở pull request.
4. QA Reviewer review và chạy test. Agent review luôn khác agent viết, để không tự chấm bài mình.
5. Bạn chơi thử trên máy thật rồi quyết định merge.

### Việc vẫn cần bạn tự làm

- Quyết định sáng tạo và cảm nhận "game có vui không". Agent không chơi thử thay bạn được.
- Art pixel, hoạt cảnh và âm nhạc: mua asset, thuê freelancer và duyệt. Agent viết được brief chi tiết cho freelancer, nhưng không tự vẽ ra bộ sprite pixel đạt chất lượng thương mại.
- Một phần thao tác trong Unity Editor (dựng scene, chỉnh ánh sáng). Một Unity MCP server có thể giúp agent điều khiển Editor, nhưng cần thử trước.
- Tài khoản, thanh toán, hợp đồng, và các quyết định pháp lý.

### Nhịp làm việc

Chu kỳ một tuần: đầu tuần chọn mục tiêu, trong tuần các agent làm việc, cuối tuần bạn chơi bản build mới và ghi nhận xét. Mỗi agent đọc một file hướng dẫn chung của dự án (quy ước code, cấu trúc thư mục, ba trụ cột thiết kế), để mọi agent làm theo cùng một hướng.

## Lộ trình và milestones

Khoảng 12 tháng, chia sáu giai đoạn; "Tháng 1" là tháng bắt đầu sau khi bạn duyệt plan. Cổng quan trọng nhất là cuối Prototype: nếu người chơi thử không muốn chơi tiếp, sửa vòng chơi trước khi chi tiền cho art.

*Diagram: Mỗi giai đoạn chỉ bắt đầu khi qua cổng kiểm tra trước nó (lộ trình 12 tháng · 6 giai đoạn, 5 cổng)*

Mục tiêu tham khảo cho cổng soft launch: giữ chân ngày 1 khoảng 35–40% và ngày 7 khoảng 12–15%, sẽ chỉnh lại khi có số liệu thật. Vì Google Play bắt tài khoản cá nhân mới chạy closed test 14 ngày, giai đoạn beta đã chừa sẵn thời gian đó.

## Rủi ro, pháp lý và phát hành

Rủi ro lớn nhất không phải kỹ thuật mà là phạm vi phình to và vòng chơi chính không đủ vui. Cả hai được chặn bằng prototype sớm và kỷ luật cắt tính năng.

### Rủi ro chính

| Rủi ro | Cách giảm |
| --- | --- |
| Phạm vi phình to, không bao giờ ra mắt | Mỗi tính năng phải phục vụ một trong ba trụ cột; có ngày khóa tính năng cố định trước beta |
| Vòng chơi chính không vui | Làm prototype giao diện thô trước khi đầu tư art; cho 5–10 người chơi thử và quan sát |
| Art thiếu nhất quán hoặc tốn kém | Chốt style guide sớm; dùng asset pack + một freelancer chính cho toàn bộ bản sắc |
| Doanh thu quảng cáo thấp khi chỉ dùng quảng cáo có thưởng | Đo doanh thu mỗi người chơi mỗi ngày ở soft launch; có gói Studio Owner; cân nhắc thêm quảng cáo ở điểm nghỉ tự nhiên (xem phần Quyết định) |
| Game giật trên máy yếu | Đặt ngân sách hiệu năng từ đầu, test trên máy Android yếu ngay từ prototype |
| Không ai biết tới game | Đăng devlog ngắn trên TikTok, YouTube Shorts, Reddit từ giai đoạn prototype; chuẩn bị press kit và trailer |
| Bạn kiệt sức vì làm một mình | Nhịp tuần cố định, mốc thời gian thực tế, giữ ngày nghỉ |
| Code do AI viết khó bảo trì | Kiến trúc tách lớp, test tự động, agent review khác agent viết |

### Phát hành

- **Apple:** cần tài khoản Apple Developer Program (phí hằng năm), máy Mac để build, và điền nhãn quyền riêng tư (App Privacy) khai báo dữ liệu mà SDK quảng cáo thu thập.
- **Google Play:** tài khoản cá nhân mới phải chạy closed test với ít nhất 12 người, liên tục 14 ngày, trước khi được xin lên production ([Google Play Console Help](https://support.google.com/googleplay/android-developer/answer/14151465)). Tài khoản tổ chức (cần mã D-U-N-S) không phải làm bước này. Nên đưa vào lịch từ sớm.
- **Quyền riêng tư:** cần trang chính sách quyền riêng tư, form Data safety của Google, bảng xin đồng ý GDPR, và bảng ATT trên iOS.
- **Phân loại độ tuổi:** đặt 12+ / Teen và không nhắm trẻ em trong mô tả hay hình ảnh. Nếu game bị xếp vào nhóm dành cho trẻ em, quảng cáo cá nhân hóa sẽ bị hạn chế mạnh.

### Pháp lý

- Cơ chế gameplay thường không được bảo hộ bản quyền. Tên, hình ảnh, nhân vật, UI và văn bản của Kairosoft thì có, nên mọi thứ trong game phải là của riêng mình.
- Kiểm tra nhãn hiệu cho tên game trước khi công bố, và tránh tên console hay studio na ná nhãn hiệu thật.
- Hợp đồng với freelancer phải ghi rõ chuyển giao toàn bộ quyền sử dụng thương mại; giữ hóa đơn giấy phép cho asset và nhạc.
- Nhận tiền từ Apple và Google về Việt Nam và nghĩa vụ thuế: nên hỏi kế toán về việc đăng ký hộ kinh doanh hoặc công ty. Đăng ký công ty cũng mở đường cho tài khoản tổ chức trên Google Play.

Đây là thông tin tham khảo, không phải tư vấn pháp lý. Trước khi ra mắt nên hỏi ý kiến luật sư về sở hữu trí tuệ và hợp đồng.

## Ngân sách dự kiến

Năm đầu cần khoảng $3,500–5,300 ở mức khuyến nghị, hoặc khoảng $1,500–1,700 ở mức tối thiểu. Khoản lớn nhất là gói Claude để chạy agent; khoản quyết định chất lượng game là pixel artist. Giá art và nhạc là ước tính, cần lấy báo giá thật.

### Khởi động với gói Claude Pro (đang áp dụng)

Dự án bắt đầu chỉ với gói Claude Pro, $20/tháng ([bảng giá](https://claude.com/pricing)). Gói Pro đã có Claude Code và các model Opus, Sonnet, Haiku. Mọi khoản khác dời tới đúng lúc cần, nên ba tháng đầu gần như chỉ tốn tiền gói Pro.

| Khoản | Khi nào chi | Trong lúc chờ làm gì |
| --- | --- | --- |
| Claude Pro | Ngay bây giờ | — |
| Nâng lên Max | Khi lượt dùng của Pro thường xuyên hết và làm chậm tiến độ, thường từ Vertical slice | Chia việc nhỏ, dùng Sonnet làm mặc định |
| Công cụ vẽ pixel | Tháng 2–3 | Dùng công cụ miễn phí như Pixelorama hoặc LibreSprite |
| Asset pixel có sẵn | Tháng 2–3, chỉ khi bộ miễn phí không đủ | Prototype dùng sprite tạm do agent vẽ bằng code |
| Pixel artist | Vertical slice (tháng 4–5) | Prototype không cần art thật |
| Google Play Console ($25) | Khoảng tháng 9, trước closed test 14 ngày | Cài file APK trực tiếp lên máy Android của bạn để test |
| Apple Developer ($99/năm) và máy Mac | Khoảng tháng 9–10, khi cần TestFlight và đưa lên App Store | Phát triển và test trên Unity Editor và máy Android |

**Dùng gói Pro cho hiệu quả:**

- Sonnet là model mặc định của hầu hết agent. Opus chỉ dành cho Game Designer khi quyết định thiết kế lớn. Haiku cho việc đơn giản.
- Mỗi task một phiên, xong thì `/clear`. Mô tả task cụ thể để agent không phải quét cả repo.
- File hướng dẫn và định nghĩa agent viết bằng tiếng Anh, vì tốn ít token hơn tiếng Việt.
- Test và build chạy qua script in ra kết quả ngắn gọn, thay vì để agent đọc cả nghìn dòng log.

### Agent làm được gì, không làm được gì

- **Agent làm được:** toàn bộ code, tài liệu thiết kế, nội dung chữ, cân bằng economy, test, build, mô tả store, brief cho freelancer, và sprite tạm cho prototype.
- **Agent không làm được, phải trả tiền hoặc bạn tự làm:** art pixel và animation chất lượng thương mại, âm nhạc, thiết bị thật để chơi thử, tài khoản và phí của Apple và Google, ký hợp đồng.

### Chi phí 12 tháng (USD)

| Khoản | Tối thiểu | Khuyến nghị | Ghi chú |
| --- | --- | --- | --- |
| Gói Claude Max để chạy agent | 1,200 | 1,200 | $100/tháng, có Claude Code ([bảng giá](https://claude.com/pricing)); nâng lên Ultra $200 vào tháng làm nhiều |
| Apple Developer Program | 99 | 99 | Phí hằng năm |
| Google Play Console | 25 | 25 | Phí một lần |
| Build iOS | 0–50 | 400–600 | Tối thiểu: dịch vụ build trên đám mây; khuyến nghị: Mac mini cũ |
| Thiết bị test | 0 | 200–300 | Dùng máy sẵn có, hoặc mua thêm một Android yếu và một iPad cũ |
| Asset pixel có sẵn và Aseprite | 100–200 | 100–200 | Vài bộ isometric trên itch.io |
| Pixel artist freelance | 0 | 1,000–2,000 | Nhân vật ghép lớp, chân dung, đồ đặc trưng, icon, key art |
| Nhạc và hiệu ứng âm thanh | 50–100 | 200–400 | Thư viện có giấy phép, hoặc một nhạc sĩ freelance |
| Marketing soft launch | 0 | 300–500 | Trailer ngắn và một đợt quảng cáo thử |
| **Tổng** | **\~1,500–1,700** | **\~3,500–5,300** |  |

Chưa tính chi phí sinh hoạt của bạn, phí đăng ký nhãn hiệu, và quảng cáo trả phí sau khi ra mắt. Mức tối thiểu đổi tiền lấy thời gian của bạn: bạn sẽ tự chỉnh asset mua sẵn, và rủi ro hình ảnh thiếu nhất quán cao hơn.

## Các quyết định cần bạn review

Mười quyết định dưới đây khóa hướng đi của dự án. Bạn đổi cột Trạng thái hoặc để comment ngay trên dòng; khi tất cả là "Đồng ý", mình chuyển sang dựng repo và bộ agent.

| # | Quyết định | Đề xuất | Trạng thái |
| --- | --- | --- | --- |
| 1 | Ba trụ cột của bản 1.0 | Nhân viên có cá tính, đời sống sau ra mắt, văn phòng 3D | Đồng ý |
| 2 | Engine | Unity 6 với URP; Godot là phương án dự phòng | Đồng ý |
| 3 | Loại quảng cáo | Chỉ quảng cáo có thưởng. Chỉ thử quảng cáo ở điểm nghỉ (ví dụ tổng kết cuối năm) nếu doanh thu soft launch quá thấp | Đồng ý |
| 4 | Gói mua một lần | "Studio Owner" khoảng $4.99: nhận thưởng không cần xem quảng cáo, kèm đồ trang trí | Đồng ý |
| 5 | Hướng màn hình | Ngang cho cả phone và tablet | Đồng ý |
| 6 | Tên game | Chọn sau khi kiểm tra nhãn hiệu; vài hướng gợi ý: "Hit Factory", "Indie to Empire", "Studio Dreams" | Indie to Empire |
| 7 | Thời gian và phạm vi | 10–12 tháng tới bản 1.0; nhiều kịch bản và New Game+ để sau ra mắt | Đồng ý |
| 8 | Ngân sách art, âm thanh, thiết bị | Khuyến nghị khoảng $3,500–5,300 cho năm đầu, tối thiểu khoảng $1,500–1,700 (xem phần Ngân sách dự kiến) | Tôi chưa hiểu cái này bạn ko tự làm hết dc à, chúng ta sẽ chia nhiều skill do cá |
| 9 | Máy Mac để build iOS | Mua một máy Mac mini cũ, hoặc dùng dịch vụ build trên đám mây | Đồng ý |
| 10 | Thị trường soft launch | Một hoặc hai nước nói tiếng Anh, chi phí thấp, ví dụ Canada, Úc, New Zealand hoặc Philippines | Đồng ý |

### Sau khi duyệt

- [ ] Dựng repo Unity với cấu trúc thư mục, file hướng dẫn chung và tám file định nghĩa agent
- [ ] Viết spec chi tiết cho từng hệ thống, bắt đầu từ nhân viên và tạo game
- [ ] Viết style guide hình ảnh và brief tuyển pixel artist
- [ ] Lập bảng tính economy đầu tiên và script mô phỏng
