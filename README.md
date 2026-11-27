<<<<<<< HEAD
# Việt Hóa Pathfinder: Wrath of the Righteous — Enhanced Edition (50% & 100%)

> **Dịch bởi AI - Hiệu chỉnh bởi VNT93.**  
> **Bản dịch này là miễn phí, nếu bạn trả tiền cho bản dịch này, bạn đã bị lừa.**

---

## 1. Giới thiệu tổng quan
Đây là bộ Việt hóa hoàn chỉnh (**110.401 / 110.401** chuỗi văn bản, bao gồm toàn bộ cốt truyện chính, tất cả các bản mở rộng DLC, giao diện và bách khoa toàn thư) dành cho tựa game nhập vai kinh điển ***Pathfinder: Wrath of the Righteous — Enhanced Edition***.

### Điểm nổi bật của kiến trúc Giải nén trực tiếp (Không dùng file `.exe`):
- **An toàn tuyệt đối — Không chứa bất kỳ tệp `.exe` nào:** Sử dụng cơ chế nạp đường dẫn tương đối (*Relative Path*) có sẵn của **UnityDoorstop** (`winhttp.dll` + `doorstop_config.ini`) kết hợp thư viện **Unity Mod Manager** bản giao diện tiếng Việt ngoại tuyến. Windows Defender / SmartScreen không bao giờ cảnh báo nhầm, hoàn toàn sạch sẽ khi đăng tải lên NexusMods.
- **Tương thích mọi phiên bản game (`2.x` trên Steam, GOG, Epic Games):** Nạp trực tiếp vào RAM qua Harmony, **không chỉnh sửa hay ghi đè bất kỳ tệp gốc nào của game** (`UnityEngine.UIModule.dll`, `sharedassets0.assets`, `Bundles` đều giữ nguyên bản gốc 100%).
- **Tách bạch 2 thư mục Mod độc lập trong `Mods/` (tự động chống xung đột):**
  - **`Mods/VietHoa_100/` (Bản Dịch 100% - Mặc định kích hoạt):** Việt hóa trọn vẹn cốt truyện, hội thoại, địa danh, kỹ năng và vật phẩm sang văn phong kỳ ảo dễ hiểu.
  - **`Mods/VietHoa_50/` (Bản Dịch 50%):** Việt hóa cốt truyện & hội thoại, giữ nguyên tên lớp nhân vật, kỹ năng, phép thuật và vật phẩm tiếng Anh để tiện tra cứu hướng dẫn xây dựng nhân vật (*build*).
  - **Cơ chế tự động loại trừ thông minh:** Mặc định khi có cả 2 thư mục, game tự bật `VietHoa_100` (không nạp `VietHoa_50` vào RAM). Nếu bạn tích bật `VietHoa_50` trong menu `Ctrl + F10`, `VietHoa_100` sẽ tự động bỏ tích ngay lập tức; hoặc nếu bạn xóa hẳn thư mục `Mods/VietHoa_100/`, game sẽ tự động kích hoạt `VietHoa_50` ngay từ lúc khởi động!
- **Tự động kích hoạt ngay trên ngôn ngữ mặc định (English):** Không cần vào *Settings* chuyển đổi sang *Español*.
- **Trọn vẹn hình ảnh & phông chữ:** Tự động đồng bộ **7 bộ phông chữ SDF tiếng Việt** độ phân giải cao (`2048x2048`), Logo khởi động phong cách *Worldwound* và thông điệp chào mừng trên giấy da ở Menu chính.

---

## 2. Cấu trúc thư mục
- 📄 **`README.md`**: Tài liệu hướng dẫn cài đặt & thông tin bản quyền bạn đang đọc.
- 📁 **`Viet_Hoa_UMM/`**:
  - 📦 **`PathfinderWotR_VietHoa_GiaiNenVaoGame.zip`**: Gói trọn bộ **không chứa `.exe`** (gồm Doorstop + UMM tiếng Việt + cả 2 mod `VietHoa_100` & `VietHoa_50`) — chỉ cần giải nén thẳng vào thư mục gốc của game là chơi ngay.
  - 📁 **`Giai_Nen_Thang_Vao_Thu_Muc_Game/`**: Thư mục đã giải nén sẵn của gói trên để bạn có thể copy toàn bộ dán thẳng vào thư mục chứa `Wrath.exe`.
  - 📁 **`Mods_Roi_Cho_Nguoi_Da_Co_UMM/`**: Chứa `VietHoa_100.zip` và `VietHoa_50.zip` dành riêng cho người chơi **đã cài sẵn UMM từ trước** (ví dụ đang dùng *ToyBox*, *BubbleBuffs*...).
- 📁 **`Tai_Lieu_Tra_Cuu/`**: Chứa bảng tra cứu đối chiếu thuật ngữ Anh - Việt (`TRA_CUU_THUAT_NGU_PATHFINDER_WOTR.xlsx`), từ điển JSON và tài liệu quy chuẩn dịch thuật.

---

## 3. Hướng dẫn cài đặt (Siêu đơn giản — Không cần chạy `.exe`)

### Cách 1: Giải nén trực tiếp vào thư mục Game (Khuyên dùng cho mọi người chơi)
1. Mở thư mục gốc cài đặt game ***Pathfinder: Wrath of the Righteous*** (thư mục có chứa tệp **`Wrath.exe`** và thư mục **`Wrath_Data`**).
2. Giải nén toàn bộ nội dung bên trong **`Viet_Hoa_UMM/PathfinderWotR_VietHoa_GiaiNenVaoGame.zip`** *(hoặc copy toàn bộ các tệp/thư mục bên trong **`Viet_Hoa_UMM/Giai_Nen_Thang_Vao_Thu_Muc_Game/`**)* dán thẳng vào cạnh tệp **`Wrath.exe`**.
   - Cấu trúc sau khi dán sẽ có: `winhttp.dll`, `doorstop_config.ini`, `Wrath_Data/Managed/UnityModManager/...`, `Mods/VietHoa_100/` và `Mods/VietHoa_50/`.
3. Mở **`Wrath.exe`** (hoặc bấm *Play* trên Steam / GOG / Epic) và thưởng thức ngay!
   - *(Mẹo tùy chọn)*: Nếu bạn chỉ muốn dùng cố định **Bản 50%** ngay từ đầu, chỉ cần xóa thư mục `Mods/VietHoa_100/` đi (hoặc đổi ngay trong game bằng phím **`Ctrl + F10`**).

### Cách 2: Dành cho người chơi đã cài sẵn Unity Mod Manager từ trước
- Giải nén `VietHoa_100.zip` và/hoặc `VietHoa_50.zip` trong thư mục **`Viet_Hoa_UMM/Mods_Roi_Cho_Nguoi_Da_Co_UMM/`** vào thư mục `<Thư mục game>/Mods/` (hoặc kéo-thả vào thẻ *Mods* của UMM).

### Cách gỡ bỏ (nếu muốn về nguyên bản 100%)
- Chỉ cần xóa `winhttp.dll`, `doorstop_config.ini`, thư mục `Wrath_Data/Managed/UnityModManager` và `Mods/VietHoa_100`, `Mods/VietHoa_50` — game trở về nguyên gốc ngay lập tức vì không có bất kỳ tệp gốc nào của game bị chỉnh sửa.

---

## 4. Phím tắt tùy chỉnh trong Game (`Ctrl + F10`)
Khi đang ở trong game (tại Menu chính hoặc bất kỳ lúc nào đang chơi):
- Nhấn tổ hợp phím **`Ctrl + F10`** để mở bảng điều khiển **Unity Mod Manager** (giao diện tiếng Việt).
- Bạn sẽ thấy 2 mục rõ ràng trên danh sách Mod:
  - **`Việt Hóa Pathfinder: WotR - Bản 100% (Thuần Việt trọn vẹn - VNT93)`**
  - **`Việt Hóa Pathfinder: WotR - Bản 50% (Giữ thuật ngữ tiếng Anh - VNT93)`**
- Tích bật bản nào thì bản còn lại sẽ **tự động tắt** để tránh xung đột, sau đó bấm **`Lưu cài đặt`** để game ghi nhớ cho những lần mở sau.

---

## 5. Thông tin Bản quyền Mã nguồn mở & Ghi công (Credits / Attribution)
- **Bản dịch tiếng Việt & Tùy biến kỹ thuật:** Dịch bởi **AI** — Hiệu chỉnh bởi **VNT93**.
- **Unity Mod Manager (MIT License):** Bao gồm thư viện runtime **Unity Mod Manager** (`Copyright (c) 2018 newman55`, nguồn gốc: `https://github.com/newman55/unity-mod-manager`) đã được tùy biến giao diện tiếng Việt và tắt hoàn toàn kết nối mạng ngoại tuyến, phân phối hợp lệ theo **Giấy phép MIT** (kèm nguyên vẹn tệp `LICENSE` của `newman55` và `THIRD_PARTY_NOTICES.txt` trong gói nén).
- **UnityDoorstop (CC0 / Public Domain):** Bao gồm thư viện nạp `winhttp.dll` từ dự án mã nguồn mở **UnityDoorstop** của **NeighTools** (`https://github.com/NeighTools/UnityDoorstop`).
- **Harmony (MIT License) & dnlib (MIT License):** Bởi Andreas Pardeike (`pardeike/Harmony`) và `0xd4d/dnlib`.

### Mẫu thông tin Credit để dán lên trang mô tả NexusMods (Description / Credits):
> **Credits & Open-Source License Notice:**
> - **Vietnamese Localization:** Translated with AI assistance, edited and curated by **VNT93** (100% Free Localization).
> - **Drop-in Runtime Loader (No `.exe` Executables / 100% Offline):** Includes **UnityDoorstop** (`winhttp.dll` by NeighTools, Public Domain / CC0) and a Vietnamese-localized runtime library of **Unity Mod Manager** by **newman55** (`https://github.com/newman55/unity-mod-manager`), distributed under the **MIT License** (original `LICENSE` and `THIRD_PARTY_NOTICES.txt` included inside the archive). Contains zero `.exe` executables and zero external network/auto-update connections.
=======
Hướng dẫn cài đặt

Giải nén ra và sao chép vào thư mục gốc của game.

Dùng thư mục "Dịch 50" để chơi game với kỹ năng và danh từ giữ nguyên như bản tiếng Anh.

Dùng thư mục "Dịch 100" để chơi game Việt hóa trọn vẹn nhất.

Sử dụng "TRA_CUU_THUAT_NGU_PATHFINDER_WOTR.xlsx" đính kèm theo file zip để tra cứu game khi chơi, lưu ý việc tra cứu sẽ làm lộ cốt truyện, trực tiếp làm giảm trải nghiệm game.
>>>>>>> 81a6e344297651e2fbc654b34a1bfd14a5ca9731
