# HƯỚNG DẪN DỊCH THUẬT PATHFINDER: WRATH OF THE RIGHTEOUS (ENHANCED EDITION)

> **Phiên bản Việt hóa:** `v2.0.0` — Tương thích *Pathfinder: Wrath of the Righteous — Enhanced Edition* (`v2.7.0x`, `110.401` chuỗi văn bản trong `enGB.json`, `252.498` tệp cấu trúc `.jbp` trong `blueprints.zip`)  
> **Ngôn ngữ nguồn chính:** Tiếng Anh (`Wrath_Data/StreamingAssets/Localization/enGB.json`) đối chiếu ngữ pháp đa ngữ chỉ đọc (`deDE.json`, `ruRU.json`, `zhCN.json`) & đồ thị hội thoại hệ thống (`wotr_system.sqlite`)  
> **Cơ chế phân phối:** UnityDoorstop + Unity Mod Manager ngoại tuyến (`0` tệp `.exe`, không sửa tệp gốc, giữ nguyên nhãn ngôn ngữ mặc định trong Settings)  
> **Thư viện thuật ngữ đối chiếu:** `THU_VIEN_THUAT_NGU.json` & `Thu_vien_thuat_ngu_AI.json` (`2.077+` thuật ngữ song bản + `36` hồ sơ nhân vật khóa `canon_lock`)

---

## 1. Cấu trúc Không gian Làm việc & Quy tắc An toàn Tệp

1. **Thư mục game gốc (Tuyệt đối Chỉ đọc — Read-Only):**
   - Đường dẫn: `E:\Game\Pathfinder Wrath of the Righteous - Enhanced Edition`
   - Chỉ dùng để đọc dữ liệu gốc (`enGB.json`, `blueprints.zip`, `Bundles`, `Wrath_Data`). Tuyệt đối không ghi, chỉnh sửa hay xóa bất kỳ tệp gốc nào của game.
2. **Thư mục phát hành chuẩn 4 mục (`E:\Việt hóa\5 Pathfinder Wrath of the Righteous`):**
   - `README.md` & `.gitignore`: Hướng dẫn cài đặt trực quan trên PC & Steam Deck, lưu ý tương thích mod ngoài.
   - `Thư mục Việt Hóa\`: Gói cài đặt giải nén trực tiếp (`winhttp.dll`, `doorstop_config.ini`, `Wrath_Data\Managed\UnityModManager\`, `Mods\VietHoa_100\` và `Mods\VietHoa_50\`; `0` tệp `.exe`, `0` tệp nén lồng).
   - `Hướng dẫn\`: Từ điển JSON (`THU_VIEN_THUAT_NGU.json`, `Thu_vien_thuat_ngu_AI.json`), bảng tra cứu Excel (`TRA_CUU_THUAT_NGU_PATHFINDER_WOTR.xlsx`), tài liệu quy chuẩn dịch thuật và mã nguồn mở C# (`Ma_Nguon_CSharp\`).
3. **Cấu trúc tệp bên trong mỗi chế độ (`Mods\VietHoa_100` & `Mods\VietHoa_50`):**
   - `VietHoa_100.dll` / `VietHoa_50.dll` & `Info.json` (`v2.0.0`): Tự động loại trừ lẫn nhau ngay trong bảng điều khiển `Ctrl + F10`, giữ nguyên nhãn ngôn ngữ mặc định của game (`English`, `Español`...).
   - `Data\fonts_pack.bin` (`VIFN` v1): 7 bộ phông chữ SDF `2048×2048` tiếng Việt thẩm mỹ cao (*Lora* & *Chatelaine WF* trung cổ, *Arial*, *Segoe UI*).
   - `Data\vi_strings.bin` (`VIS1` v1): Toàn bộ `110.401` chuỗi tiếng Việt chuẩn UTF-8 NFC.
   - `Data\UI_Logo2.png`: Logo khởi động phong cách *Worldwound* tiếng Việt (tắt/bật được trong `Ctrl + F10`).

---

## 2. Triết lý Dịch thuật & Văn phong ("Tiêu chuẩn Người Việt 20 Tuổi")

### 2.1. Ba nguyên tắc vàng
1. **Lấy tiếng Anh (`enGB.json`) làm chuẩn nghĩa duy nhất:** Không dịch qua trung gian tiếng Tây Ban Nha hay tiếng Trung. Bám sát chính xác nghĩa gốc, sắc thái mỉa mai, hài hước hoặc bi tráng của văn bản tiếng Anh.
2. **Không rậm Hán Việt — Tự nhiên, sáng rõ ngay lần đọc đầu tiên:**
   - Mục tiêu: **Một người Việt Nam 20 tuổi đọc qua một lần là hiểu ngay**, không phải dừng lại đoán nghĩa chữ Hán cổ hay cấu trúc câu dịch máy lủng củng.
   - Tuyệt đối tránh văn phong kiếm hiệp / tu tiên Trung Quốc (*"bản tọa, các hạ, tiểu tử, vẫn lạc, thần thông, sát phạt, khế ước huyết mạch, hư không chi nhận..."*).
   - Chỉ dùng từ Hán Việt thông dụng của bối cảnh kỳ ảo phương Tây khi thật sự tự nhiên và quen thuộc với người Việt hiện đại (*Thập Tự Chinh, Hiệp sĩ, Thánh đường, Chúa quỷ, Lãnh chúa, Pháo đài, Phép thuật*).
3. **Đúng ngữ cảnh — Đúng vai vế — Đúng không khí:** Không bao giờ dịch một câu thoại khi chưa tra cứu cây hội thoại trong `blueprints.zip` để biết **ai nói, nói với ai, ở chương nào, trong hoàn cảnh nào**.

### 2.2. Bảng đối chiếu văn phong: Nên dùng vs. Tuyệt đối tránh

| Câu gốc tiếng Anh | Dịch rậm Hán Việt / Dịch máy (TRÁNH) | Dịch chuẩn tự nhiên (NÊN DÙNG) |
| :--- | :--- | :--- |
| *"You fought bravely, Commander."* | *"Các hạ đã chiến đấu vô cùng anh dũng, Chỉ huy quan."* | *"Ngài đã chiến đấu rất quả cảm, thưa Chỉ huy."* |
| *"Wait! Don't kill me! I'll tell you everything!"* | *"Khoan đã! Đừng sát hại tại hạ! Ta sẽ bẩm báo toàn bộ sự tình!"* | *"Khoan đã! Đừng giết tôi! Tôi sẽ khai hết mọi chuyện!"* |
| *"This creature is immune to mind-affecting effects."* | *"Sinh vật này miễn nhiễm với các hiệu ứng tác động tâm trí thể."* | *"Sinh vật này miễn nhiễm với các hiệu ứng tác động lên tâm trí."* |
| *"A swift action doesn't require any time to perform."* | *"Hành động thần tốc không tiêu hao thời gian thi triển."* | *"Hành động nhanh không tốn thời gian thực hiện."* |
| *"{n}She narrows her eyes suspiciously.{/n}"* | *"{n}Nàng ta nheo mục quang đầy nghi hoặc.{/n}"* | *"{n}Cô ấy nheo mắt đầy nghi ngờ.{/n}"* |

### 2.3. Phân tầng giọng văn theo 3 loại văn bản trong game
1. **Lời dẫn chuyện & Giao diện (`{n}...{/n}`, Sự kiện sách minh họa *Book Events*, Nhật ký nhiệm vụ, Hướng dẫn):**
   - Luôn gọi người chơi ở ngôi thứ hai trung tính là **`bạn`** (không dùng *"ngươi"* ở lời dẫn hệ thống ngoài dấu ngoặc kép).
   - Ví dụ: `{n}Seelah nhìn bạn đầy kinh ngạc.{/n} "Nhìn thanh kiếm kìa! Nó vừa phát sáng khi chạm vào tay cậu!"`
2. **Lời thoại nhân vật (trong dấu ngoặc kép `"..."`):**
   - Phản ánh đúng xuất thân, tuổi tác và tính cách (xem Mục 6): giọng lính đánh thuê bụi bặm của Greybor, giọng lém lỉnh đường phố của Woljif, giọng quý tộc châm biếm của Daeran, giọng lễ phép ngây thơ của Ember, giọng quân lệnh sắc lạnh của Regill.
3. **Mô tả kỹ năng, phép thuật, vật phẩm & cơ chế chiến đấu:**
   - Câu ngắn, rõ chủ ngữ – vị ngữ, thống nhất tuyệt đối từ khóa cơ chế với `THU_VIEN_THUAT_NGU.json`.
   - Ví dụ cấu trúc chuẩn: `Cú cứu Ý chí độ khó 16; nếu thất bại, mục tiêu bị Tê liệt vì sợ hãi trong 6 vòng đấu.`

---

## 3. Quy tắc Phân biệt Bản `1 Dich 50` và Bản `2 Dich 100`

Mọi thuật ngữ tra cứu đều được định nghĩa song song hai cột `"dich_50"` và `"dich_100"` trong `THU_VIEN_THUAT_NGU.json`:

| Nhóm nội dung | Quy tắc Bản `1 Dich 50` (Hỗ trợ tra cứu Wiki tiếng Anh) | Quy tắc Bản `2 Dich 100` (Đắm chìm tiếng Việt 100%) |
| :--- | :--- | :--- |
| **Tên riêng Nhân vật & Vị thần** (*Seelah, Daeran, Areelu, Iomedae, Deskari...*) | **Giữ nguyên tiếng Anh** (`Seelah`, `Iomedae`, `Deskari`) | **Giữ nguyên tên gốc**, dịch danh hiệu đi kèm (*Nữ thần Kế Thừa Iomedae*, *Chúa quỷ Châu Chấu Deskari*) |
| **Lớp nhân vật, Archetype & Prestige Class** (*Paladin, Rogue, Zen Archer, Hellknight...*) | **Giữ nguyên tiếng Anh** (`Paladin`, `Rogue`, `Zen Archer`, `Hellknight`) | **Dịch sang tiếng Việt dễ hiểu** (`Hiệp Sĩ Thánh Chiến`, `Đạo Tặc`, `Cung Thủ Thiền Định`, `Hiệp Sĩ Địa Ngục`) |
| **Con đường Thần Thoại** (*Angel, Demon, Azata, Lich, Trickster, Aeon...*) | **Giữ nguyên tiếng Anh** (`Angel`, `Demon`, `Azata`, `Lich`, `Trickster`, `Aeon`, `Swarm-That-Walks`, `Legend`) | **Dịch sang tiếng Việt (không kèm ngoặc tiếng Anh)** (`Thiên Thần`, `Ác Quỷ`, `Tinh Linh Tự Do`, `Chúa Tể Xác Sống`, `Kẻ Bỡn Cợt`, `Phán Quan Vũ Trụ`, `Bầy Côn Trùng Biết Đi`, `Huyền Thoại Phàm Nhân`) |
| **Kỹ năng (Skills), Điểm Tài Năng (Feats) & Phép thuật (Spells)** | **Giữ nguyên tên tiếng Anh** (`Persuasion`, `Trickery`, `Power Attack`, `Outflank`, `Fireball`, `Haste`), **dịch toàn bộ phần mô tả công dụng sang tiếng Việt** | **Dịch trọn vẹn cả tên lẫn mô tả sang tiếng Việt** (`Thuyết Phục`, `Mẹo Ngón`, `Đòn Đánh Uy Lực`, `Đánh Kẹp Sườn`, `Cầu Lửa`, `Tăng Tốc`) |
| **Tên Vật phẩm, Vũ khí & Trang bị** (*Longsword, Bag of Holding, Radiance...*) | **Giữ nguyên tên tiếng Anh** (`Cold Iron Longsword +1`, `Radiance`, `Bag of Holding`), **dịch toàn bộ dòng hiệu ứng & truyện kể của vật phẩm** | **Dịch toàn bộ tên & mô tả** (`Trường Kiếm Sắt Nguội +1`, `Quang Minh Kiếm`, `Túi Không Đáy`) |
| **Địa danh, Quốc gia & Công trình** (*Worldwound, Kenabres, Drezen, Lost Chapel, Gray Garrison...*) | **Giữ nguyên tiếng Anh** (`Worldwound`, `Kenabres`, `Drezen`, `Gray Garrison`, `Lost Chapel`, `Defender's Heart`, `Alushinyrra`) | Giữ tên thành/vùng phiên âm không dịch nghĩa (`Kenabres`, `Drezen`, `Mendev`, `Sarkoris`, `Alushinyrra`), **dịch toàn bộ địa danh có nghĩa** (`Vết Rách Thế Giới`, `Đồn Xám`, `Nhà Nguyện Thất Lạc`, `Quán Trái Tim Người Bảo Hộ`, `Đền Thờ Ngà`) |
| **Chỉ số & Thuật ngữ cơ chế chiến đấu** (*AC, DC, BAB, Saving Throw, Touch Attack, Morale...*) | Giữ ký hiệu & thuật ngữ cốt lõi tiếng Anh (`AC`, `DC`, `BAB`, `Will save`, `Fortitude save`, `Reflex save`, `Touch Attack`, `Sneak Attack`, `Attack of Opportunity`, `Morale`) | Dịch rõ nghĩa thuần Việt, tuyệt đối không kèm ngoặc tiếng Anh (`Chỉ số Giáp`, `Độ Khó`, `Điểm Tấn Công Cơ Bản`, `Cú Cứu Ý Chí / Chịu Đựng / Phản Xạ`, `Đòn Chạm`, `Đánh Lén`, `Đòn Đánh Cơ Hội`, `Nhuệ Khí` cho điểm cộng cá nhân / `Nhuệ Khí Quân Đội` cho Thập Tự Chinh, `Ưng Mã` cho *Hippogriff* phân biệt với `Điểu Sư` = *Griffon*, đơn vị khoảng cách thống nhất là `bộ`) |
| **Cốt truyện, Hội thoại, Sách, Nhiệm vụ, Giao diện hệ thống** | **Dịch 100% sang tiếng Việt tự nhiên** | **Dịch 100% sang tiếng Việt tự nhiên** |

---

## 4. Khai thác Ngữ cảnh từ `blueprints.zip` (Quy trình Chống Dịch Mù)

Trong `enGB.json`, các chuỗi văn bản nằm rời rạc theo UUID (`"m_Key"`). Trước khi dịch bất kỳ lô hội thoại nào, bắt buộc đối chiếu với kho `blueprints.zip` (`World/Dialogs/`) theo quy trình chuẩn của công cụ `OwlcatGames/LocalizationTool` và `BubblePrints`:

### 4.1. Cách đọc cấu trúc tệp `.jbp` hội thoại
1. **Liên kết khóa chuỗi (`UUID`):**
   - Trong tệp `.jbp`, mỗi `LocalizedString` liên kết tới `enGB.json` qua 1 trong 2 trường:
     - `Text.m_Key` (khóa trực tiếp), hoặc
     - `Text.Shared.stringkey` (khóa dùng chung).
2. **Xác định Ai nói (`Speaker`) và Nói với ai (`Listener`) trong `BlueprintCue`:**
   - `Speaker.m_Blueprint`: Chứa mã `!bp_<AssetId>` trỏ thẳng tới tệp nhân vật trong `Units/Companions/` hoặc `Units/NPC/` (ví dụ `Seelah_Companion`, `Daeran_Companion`, `QueenGalfrey`, `Areelu`).
   - `Speaker.NoSpeaker == true`: Câu dẫn thuần túy của người kể chuyện (dùng ngôi `bạn`).
   - `m_Listener`:
     - Nếu `m_Listener` có giá trị `!bp_<AssetId>`: Nhân vật đang quay sang **nói trực tiếp với NPC/bạn đồng hành đó** (ví dụ Lann nói với Wenduag, Seelah cãi nhau với Camellia) -> phải dùng cặp xưng hô giữa 2 NPC đó, **tuyệt đối không nhầm là đang nói với người chơi!**
     - Nếu `m_Listener == null`: Nhân vật đang nói trực tiếp với Nhân vật chính (hoặc cả nhóm trước mặt).
   - `Comment`: Ghi chú nội bộ của biên kịch Owlcat (thường ghi tên người nói hoặc sắc thái câu thoại).
3. **Xác định đối tượng giao tiếp cho lời đáp của Người chơi (`BlueprintAnswer`):**
   - Mọi `BlueprintAnswer` đều là lời nói/hành động của **Nhân vật chính**.
   - Tra ngược `ParentCue` (ai vừa đặt câu hỏi cho người chơi) và `NextCue.Cues[0]` (ai là người lên tiếng đáp lại ngay sau đó) để chọn đúng đại từ của Nhân vật chính:
     - Đáp lại *Nữ hoàng Galfrey*: `"Tâu Nữ hoàng, tôi..."` / `"Thưa Bệ hạ..."`
     - Đáp lại *Ember*: `"{mf|Anh|Chị} hiểu ý em rồi..."`
     - Đáp lại *Bạn đồng hành ngang hàng (Seelah, Lann, Sosiel)*: `"Tôi..."` — `"cậu / anh / cô"`
     - Đáp lại *Kẻ thù / Ác quỷ (Deskari, Baphomet, Minagho)*: `"Ta..."` — `"ngươi"`
   - Đọc thêm `MythicRequirement` (`Angel`, `Demon`, `Azata`, `Lich`, `Trickster`, `Aeon`...) và `AlignmentRequirement` (`Lawful`, `Chaotic`, `Good`, `Evil`) trên `BlueprintAnswer` để chỉnh sắc thái câu nói (uy nghiêm chính trực, cuồng nộ dữ dội, tinh nghịch trêu ngươi hay lạnh lùng vô cảm).

### 4.2. Bản đồ Thời gian – Địa điểm – Không khí theo Thư mục `World/Dialogs/`

| Thư mục con | Số tệp `.jbp` | Thời điểm, Địa điểm & Không khí cuộc hội thoại |
| :--- | :---: | :--- |
| **`c0`** | `719` | **Mở đầu (Prologue):** Lễ hội tại quảng trường Kenabres bị Chúa quỷ Deskari tấn công; nhân vật chính rơi xuống hang ngầm dưới lòng đất, gặp Seelah, Camellia, Anevia, Lann & Wenduag, khám phá *Mê Cung Khiên (Shield Maze)*. Không khí: khẩn cấp, hoang mang, sinh tồn. |
| **`c1`** | `2.919` | **Chương 1:** Thành Kenabres chìm trong biển lửa, lấy quán rượu *Defender's Heart* làm căn cứ, giải cứu thư viện *Blackwing*, chạm trán Hulrun, chiêu mộ Woljif, Ember, Daeran, Nenio, tổng tấn công *Đồn Xám (Gray Garrison)* bảo vệ *Đá Hộ Giới (Wardstone)* và thức tỉnh sức mạnh Thần Thoại đầu tiên. |
| **`c2_vs`** | `2.617` | **Chương 2:** Nữ hoàng Galfrey phong người chơi làm **Chỉ Huy Hiệp Sĩ (Knight Commander)** dẫn đầu cuộc Thập Tự Chinh Thứ Năm tiến về phương bắc; vượt qua hẻm núi côn trùng *Leper's Smile*, thảm kịch *Nhà Nguyện Thất Lạc (Lost Chapel)*, gặp Regill & Sosiel, công phá *Pháo đài Drezen* và treo lại ngọn cờ *Sword of Valor* (chọn Con đường Thần Thoại cấp 3). Không khí: quân sự, hào hùng xen lẫn khốc liệt. |
| **`c3`** | `8.641` | **Chương 3:** Đóng đô tại Drezen, điều hành hội đồng Thập Tự Chinh, chiêu mộ Arueshalae & Greybor, truy quét sào huyệt giáo phái ở *Đền Thờ Ngà (Ivory Sanctum)*, *Wintersun*, *Blackwater*, giải mật *Midnight Fane* ngay dưới chân Drezen. |
| **`c4`** | `7.648` | **Chương 4:** Tiến thẳng xuống **Vực Thẳm (The Abyss)** — thành phố quỷ *Alushinyrra* (Hạ Thành, Trung Thành, Thượng Thành), đấu trường *Battlebliss*, chợ nô lệ *Fleshmarkets*, diện kiến Nữ chúa *Nocticula* và *Areelu Vorlesh*, đánh chiếm mỏ *Colyphyr*. Không khí: u tối, quỷ quyệt, cạm bẫy chính trị của loài quỷ. |
| **`c5`** | `10.052` | **Chương 5:** Trở về Golarion sau 6 tháng biến động, giành lại Drezen, quyết định số phận quyền năng Thần Thoại (cấp 8: mở thêm *Legend, Gold Dragon, Swarm-That-Walks, Devil*), giải cứu/phán quyết thành cổ *Iz* và khám phá bí mật của Areelu. |
| **`c6`** | `1.239` | **Chương 6:** Đại chiến cuối cùng tại pháo đài *Threshold* ngay miệng *Vết Rách Thế Giới*, đối mặt trực diện Areelu Vorlesh và khép lại cuộc chiến trăm năm. |
| **`Companions`** | `13.012` | Toàn bộ chuỗi nhiệm vụ cá nhân, tâm sự tại doanh trại và tuyến tình cảm (Romance) của các bạn đồng hành. Cần đặc biệt chú ý sự chuyển biến độ thân thiết và thẻ `{mf|...|...}`. |
| **`Barkobanters`** | `1.156` | Các đoạn đối đáp ngắn (2–3 câu) giữa hai bạn đồng hành khi nghỉ ngơi tại lửa trại. Luôn là **NPC nói với NPC**, không nói với người chơi. |
| **`DLC1_Megaepic`** | `3.686` | *Inevitable Excess*: Chiến dịch hậu kỳ cấp 20/Mythic 10 tại vùng không-thời gian hỗn loạn *Axis / Threshold*. |
| **`DLC2` & `DLC5`** | `6.284` | *Through the Ashes* (`DLC2`) & *The Lord of Nothing* (`DLC5`): **Lưu ý cực kỳ quan trọng:** Nhân vật chính ở 2 DLC này là **một người dân thường sống sót ở Kenabres** (đi cùng Rekarth, Sendri, Penta), **KHÔNG PHẢI Chỉ Huy Hiệp Sĩ**! Tuyệt đối không dịch nhầm xưng hô thành *"Chỉ huy"* trong `DLC2` và `DLC5` (trừ nhánh phụ Chương 5 của `DLC5` khi Chỉ huy vào ngục băng). |
| **`DLC3_Roguelike`** | `675` | *The Treasure of the Midnight Isles*: Hành trình săn kho báu trên con tàu ma giữa đại dương Vực Thẳm. |
| **`DLC4_Shifter`** | `2.142` | *The Last Sarkorians*: Đồng hành cùng chiến binh cổ đại **Ulbrig Olesk** trở về vùng đất Sarkoris xưa (*Gundrun*). |
| **`DLC6_ADanceOfMasks`** | `5.314` | *A Dance of Masks*: Lễ hội mừng chiến thắng tại Kenabres sau Chương 5 — nhiều cảnh hẹn hò lãng mạn, tiệc tùng ấm áp cùng tất cả bạn đồng hành. |
| **`Test`** | `2.206` | Hội thoại thử nghiệm nội bộ của nhà phát triển (không xuất hiện khi chơi bình thường). |

---

## 5. Quy tắc Xử lý Xưng hô Động theo Giới tính (`{mf|Nam|Nữ}`)

Trong engine của game, thẻ `{mf|Văn_bản_Nam|Văn_bản_Nữ}` được `Kingmaker.TextTools.MaleFemaleTemplate` tự động chọn ở thời gian thực dựa trên giới tính của Nhân vật chính:
- Nếu người chơi tạo nhân vật **Nam** $\rightarrow$ hiển thị phần thứ nhất.
- Nếu người chơi tạo nhân vật **Nữ** $\rightarrow$ hiển thị phần thứ hai.

### 5.1. Ba quy tắc bắt buộc khi dịch thẻ `{mf|...|...}`
1. **Không bao giờ giữ kiểu cắt ghép nửa chữ của tiếng Anh:**
   - Sai: `h{mf|is|er}`, `{mf||s}he`, `L{mf|ord|ady}`
   - Đúng: `{mf|của anh ấy|của cô ấy}`, `{mf|anh ấy|cô ấy}`, `{mf|Chúa tể|Nữ chúa}` / `{mf|Lãnh chúa|Phu nhân}`.
2. **Chủ động cài `{mf|Nam|Nữ}` cho ngôi `"you"` / `"I"` ngay cả khi bản tiếng Anh không có thẻ `{mf}`:**
   - Trong tiếng Anh, từ `"you"` dùng chung cho cả nam lẫn nữ nên bản gốc `enGB.json` không gắn `{mf}`.
   - Sang tiếng Việt, ở mọi câu thoại mà NPC gọi Nhân vật chính bằng đại từ phân biệt giới tính (ví dụ Ember gọi `{mf|anh|chị}`, bạn đồng hành gọi `{mf|anh|cô}`, người yêu gọi `{mf|anh|em}` hoặc `{mf|chàng|nàng}`, kẻ xấu châm chọc gọi `{mf|thằng nhóc|con nhóc}` / `{mf|gã đẹp trai|cô em xinh đẹp}`), **bắt buộc chủ động bọc thẻ `{mf|Nam|Nữ}`**!
   - Ví dụ:
     - Bản gốc: `"Thank you! You saved me!"` (Ember nói với người chơi ở Chợ Kenabres)
     - Bản dịch chuẩn: `"Cảm ơn {mf|anh|chị}! {mf|Anh|Chị} đã cứu em!"`
3. **Khi nào dùng danh xưng trung tính (không cần `{mf}`):**
   - Trong bối cảnh quân sự trang trọng từ Chương 2 trở đi, cấp dưới và binh lính thường gọi người chơi là **`Chỉ huy`** hoặc **`Ngài`** (xưng `tôi` / `thuộc hạ`), và các thực thể thần thánh / ác quỷ gọi người chơi là **`ngươi`** (xưng `ta`). Những trường hợp này tự nhiên với cả hai giới tính nên giữ nguyên cho gọn.

---

## 6. Ma trận Hồ sơ Giọng điệu & Xưng hô Toàn bộ Nhân vật

### 6.1. Bảng xưng hô giữa Bạn đồng hành (Companions) và Chỉ huy Hiệp sĩ (MC)

| Nhân vật | Xuất thân & Giọng điệu đặc trưng | Gọi MC (Bình thường) | Tự xưng | Gọi MC khi Thân thiết / Hẹn hò (Romance) | MC gọi lại |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Seelah** | Hiệp sĩ Thánh chiến của Iomedae; hào sảng, thẳng thắn, giàu tình nghĩa như người bạn vào sinh ra tử. | `cậu` / `Chỉ huy` | `tôi` | *(Không có tuyến hẹn hò)* `bạn hiền` / `cậu` | `cậu` / `cô` (xưng `tôi`) |
| **Camellia** | Quý cô nhà Horgus, Pháp sư Tâm linh; bề ngoài thanh lịch kiêu kỳ, bên trong lạnh lùng tàn nhẫn. | `Chỉ huy` / `{mf|anh|cô}` | `tôi` | *(Chỉ hẹn hò MC Nam)* `anh` (xưng `em` ngọt ngào nhưng sắc lạnh) | `cô` / *(hẹn hò)* `em` (xưng `tôi` / `anh`) |
| **Lann** | Thợ săn tộc Mongrel dưới lòng đất; chân thành, tự trào, hay pha trò che giấu mặc cảm tuổi thọ ngắn. | `Chỉ huy` / `{mf|cậu|cô}` | `tôi` | *(Chỉ hẹn hò MC Nữ)* `em` / `cô` (xưng `tôi` -> `anh` khi đã thành đôi) | `cậu` / `anh` (xưng `tôi` / `em`) |
| **Wenduag** | Chiến binh tộc Mongrel tôn thờ kẻ mạnh; hoang dã, thực dụng, quy phục quyền lực tuyệt đối. | `Chỉ huy` / `{mf|Chủ nhân|Nữ chủ nhân}` (khi phục tùng) | `tôi` / `kẻ bề tôi này` | *(Hẹn hò cả Nam & Nữ)* `{mf|anh|cô}` / `Chỉ huy` (xưng `tôi` / `{mf|em|tôi}`) | `cô` / `ngươi` (xưng `ta` / `tôi`) |
| **Woljif** | Đạo tặc Tiefling đường phố; láu cá, mồm mép tép nhảy, sợ chết nhưng trọng nghĩa với người tốt với mình. | `sếp` / `Chỉ huy` / `{mf|ông anh|bà chị}` | `em` / `tôi` | *(Không có tuyến hẹn hò)* `sếp` / `{mf|đại ca|chị đại}` | `cậu` / `nhóc` (xưng `tôi` / `{mf|anh|chị}`) |
| **Ember** | Cô gái Tiên (Elf) mang tâm hồn trẻ thơ trong sáng giữa chiến trường; dịu dàng, thương xót cả kẻ ác. | `{mf|anh|chị}` | `em` | *(Không có tuyến hẹn hò — tuyệt đối giữ sự trong sáng)* | `em` / `Ember` (xưng `{mf|anh|chị}`) |
| **Nenio** | Pháp sư Kitsune cuồng khoa học bách khoa; tư duy lập dị, nói chuyện như đọc báo cáo học thuật, hay quên tên người khác. | `{mf|chàng trai|cô gái}` / `trợ lý` (người chơi luôn bị gọi là *"trợ lý"*!) | `tôi` | *(Không có tuyến hẹn hò)* `trợ lý của tôi` | `cô` / `Nenio` (xưng `tôi`) |
| **Daeran** | Bá tước trẻ nhà Arendae; quý tộc ăn chơi, sắc sảo, mỉa mai tao nhã, dùng lời lẽ hoa mỹ che đậy bi kịch. | `Chỉ huy` / `{mf|anh bạn quý mến|quý cô khả ái}` | `tôi` | *(Hẹn hò cả Nam & Nữ)* `{mf|anh|em}` / `Chỉ huy yêu dấu` (xưng `{mf|tôi|anh}`) | `anh` / `cậu` / `Bá tước` (xưng `tôi` / `{mf|tôi|em}`) |
| **Sosiel** | Giáo sĩ của nữ thần nghệ thuật Shelyn; ấm áp, điềm đạm, giàu lòng trắc ẩn nhưng đôi lúc nóng giận khi mất kiểm soát. | `Chỉ huy` / `{mf|anh|cô}` | `tôi` | *(Chỉ hẹn hò MC Nam)* `anh` (xưng `em` hoặc `tôi` chân thành, dịu dàng) | `anh` / `cậu` (xưng `tôi`) |
| **Regill** | Paralictor của Hiệp sĩ Địa Ngục (Order of the Godclaw); câu cú cực ngắn, đanh thép, lý trí tàn nhẫn, không bao giờ nói thừa. | `Chỉ huy` | `tôi` | *(Không có tuyến hẹn hò)* `Chỉ huy` | `ông` / `Paralictor` (xưng `tôi` / `ta`) |
| **Arueshalae** | Succubus được nữ thần Desna thức tỉnh, khát khao chuộc tội làm người lương thiện; giọng nhẹ nhàng, ngập ngừng, giàu cảm xúc. | `Chỉ huy` / `{mf|anh|chị}` | `tôi` / `em` | *(Hẹn hò cả Nam & Nữ)* `{mf|anh|chị}` (xưng `em` tha thiết, rụt rè) | `cô` / `em` (xưng `tôi` / `{mf|anh|chị}`) |
| **Greybor** | Sát thủ người Lùn chuyên nghiệp; điềm tĩnh, coi trọng hợp đồng và danh dự nghề nghiệp, giọng từng trải. | `Chỉ huy` / `thân chủ` | `tôi` | *(Không có tuyến hẹn hò)* `người anh em` / `chiến hữu` | `ông` / `anh` (xưng `tôi`) |
| **Ulbrig** *(DLC4)* | Chiến binh hóa Điểu Sư (Shifter) từ thời Sarkoris cổ đại; bộc trực, kiêu hãnh, ngỡ ngàng trước thế giới sau 100 năm. | `Chỉ huy` / `{mf|anh|cô}` | `tôi` / `ta` | *(Hẹn hò cả Nam & Nữ)* `{mf|anh|em}` (xưng `{mf|tôi|anh}`) | `anh` / `ông` (xưng `tôi`) |
| **Trever** | Anh trai thất lạc của Sosiel, cựu Hiệp sĩ từng gục ngã ở đấu trường quỷ; giọng nặng trĩu mặc cảm tội lỗi, kiệm lời. | `Chỉ huy` | `tôi` | *(Không có tuyến hẹn hò)* | `anh` (xưng `tôi`) |
| **Finnean** | Linh hồn hiệp sĩ bị phong ấn trong thanh vũ khí biết nói; nhiệt thành, hơi ngây ngô vì mất ký ức. | `Chỉ huy` / `{mf|anh|chị}` | `tôi` | *(Không có tuyến hẹn hò)* | `cậu` / `Finnean` (xưng `tôi`) |
| **Aivu** *(Azata)* | Cô rồng Hạo Nhiên (Havoc Dragon) nhỏ tuổi trên đường Azata; nhí nhảnh, mê bánh quy, nói liến thoắng. | `{mf|anh|chị} Chỉ huy` | `em` | *(Bạn nhỏ đồng hành)* | `em` / `nhóc` (xưng `{mf|anh|chị}`) |
| **Rekarth, Sendri, Penta** *(DLC2/5)* | Nhóm sống sót bình dân: Rekarth (cộc cằn từng trải: `tôi - cậu/cô`), Sendri (Gnome hồn nhiên: `tớ/em - cậu/{mf|anh|chị}`), Penta (Android logic máy móc: `tôi - bạn`). | `{mf|anh|cô}` / `bạn` | `tôi` / `em` | *(Không gọi là Chỉ huy!)* | `anh / cậu / cô` (xưng `tôi`) |

### 6.2. Bảng xưng hô của các NPC & Thế lực Trọng tâm

| Nhân vật | Vai trò & Không khí đối thoại | Gọi MC | Tự xưng | MC gọi lại |
| :--- | :--- | :--- | :--- | :--- |
| **Areelu Vorlesh** | Kiến trúc sư tạo ra Vết Rách Thế Giới; giọng điềm tĩnh, thâm sâu, bề trên nhưng ẩn chứa tình cảm phức tạp dành cho "đứa con thí nghiệm" là MC. | `ngươi` / *(khi bộc lộ tình mẫu tử cuối game)* `con` | `ta` / `mẹ` *(tùy nhánh)* | `bà` / `ngươi` (xưng `ta` / `tôi`) |
| **Nữ hoàng Galfrey** | Nữ hoàng trị vì Mendev hơn một thế kỷ; uy nghi, lịch thiệp hoàng gia nhưng mang nặng gánh mệt mỏi và đôi chút chạnh lòng trước hào quang của MC. | `Chỉ huy` / `{mf|Khanh|Khanh}` -> `Ngài` / *(khi hẹn hò)* `{mf|anh|em}` | `ta` (với tư cách Nữ hoàng) / `tôi` - `em` *(riêng tư)* | `Bệ hạ` / `Nữ hoàng` (xưng `tôi` / `thần`) |
| **Hand of the Inheritor** | Sứ giả Thiên Thần của Iomedae; giọng trang trọng, chính trực, sùng kính ánh sáng, hết lòng tin tưởng MC ở Chương 3–4. | `Chỉ huy` / `người bạn phàm trần` | `ta` | `Ngài` / `Sứ giả` (xưng `tôi`) |
| **Irabeth & Anevia** | Cặp vợ chồng chỉ huy Đội Cảnh Vệ Đại Bàng (*Eagle Watch*); Irabeth nghiêm túc quân kỷ (`Chỉ huy - tôi`), Anevia thân mật đời thường hơn (`sếp / Chỉ huy - tôi`). | `Chỉ huy` / `sếp` | `tôi` | `cô` / `Irabeth` / `Anevia` (xưng `tôi`) |
| **Storyteller (Người Kể Chuyện)** | Đại pháp sư Tiên mù sống hàng ngàn năm; giọng trầm mặc, cổ kính, uyên bác. | `Chỉ huy` / `{mf|chàng trai trẻ|cô gái trẻ}` | `lão` / `ta` | `cụ` / `Ngài` (xưng `tôi`) |
| **Hulrun** | Quan Thanh Tra già đa nghi, cực đoan ở Kenabres; giọng gắt gỏng, buộc tội. | `ngươi` / `Chỉ huy` | `ta` / `tôi` | `ông` / `Ngài Thanh tra` (xưng `tôi` / `ta`) |
| **Nocticula** | Nữ chúa Bóng Đêm cai trị Alushinyrra; quyến rũ, sắc sảo, mỉa mai bề trên, luôn nắm thế chủ động. | `Chỉ huy` / `kẻ phàm trần` / `cưng` *(khi trêu đùa)* | `ta` | `bà` / `Nữ chúa` / `ngươi` (xưng `ta` / `tôi`) |
| **Deskari, Baphomet, Minagho, Zacharius** | Các Chúa quỷ, Ác quỷ cấp cao & Đại tử linh sư; ngạo mạn, khinh miệt loài người. | `ngươi` / `sâu bọ` | `ta` | `ngươi` (xưng `ta`) |

---

## 7. Quy chuẩn Kỹ thuật về Thẻ Hệ thống (Engine Tags) & Kiểm lỗi Tự động

Toàn bộ các thẻ dưới đây được bộ xử lý `Kingmaker.TextTools.TextTemplateEngine` của game biên dịch trực tiếp. **Sai lệch dù chỉ 1 dấu ngoặc nhọn `{` hay dấu gạch đứng `|` sẽ làm hỏng hiển thị câu văn trong game!**

### 7.1. Danh mục các thẻ bắt buộc bảo toàn cú pháp

| Cú pháp thẻ trong `enGB.json` | Số lần xuất hiện | Chức năng trong Engine | Quy tắc xử lý khi dịch sang tiếng Việt |
| :--- | :---: | :--- | :--- |
| `{g\|Mã_Tra_Cứu}Văn bản{/g}` | `41.307` | Mở khung giải thích Bách khoa / Trạng thái khi rê chuột (ví dụ `{g\|Encyclopedia:DC}DC{/g}`). | **Tuyệt đối giữ nguyên `g\|Mã_Tra_Cứu`**, chỉ dịch phần `Văn bản` nằm giữa `}` và `{/g}` (tuân theo quy tắc `50%` hoặc `100%`). |
| `{n}Lời dẫn{/n}` | `18.522` | Lời người dẫn chuyện / hành động biểu cảm chữ nghiêng xám (`NarratorTemplate`). | Dịch phần `Lời dẫn` sang tiếng Việt tự nhiên (ngôi thứ hai gọi người chơi là `bạn`), giữ nguyên cặp `{n}...{/n}`. |
| `{mf\|Nam\|Nữ}` | `3.333+` | Chọn từ theo giới tính Nam / Nữ của Nhân vật chính (`MaleFemaleTemplate`). | Luôn có đúng **1 dấu gạch đứng `\|` phân cách 2 nhánh** bên trong (`mf\|Nam\|Nữ`). Cho phép rỗng 1 vế nếu cần (`{mf\|\|nữ}`). |
| `{d\|Mã_Lịch_Sử}Văn bản{/d}` | `419` | Nhắc lại quyết định ở chương trước khi rê chuột (`{d\|c0 paladin radiance}...{/d}`). | **Tuyệt đối giữ nguyên `d\|Mã_Lịch_Sử`**, chỉ dịch phần `Văn bản` bên trong. |
| `{name}` / `{Name}` | `855` | Chèn tên của Nhân vật chính (`{Name}` viết hoa chữ đầu). | Giữ nguyên y hệt `{name}` hoặc `{Name}`, đặt đúng vị trí ngữ pháp tiếng Việt. |
| `{race}` | `7` | Chèn chủng tộc của Nhân vật chính. | Giữ nguyên `{race}` (chẳng hạn `"chủng tộc {race}"`). |
| `{br}` và `\n` | `136+` | Xuống dòng cứng (`LineBreakTemplate`). | Giữ nguyên đúng số lần ngắt dòng để khung hội thoại / mô tả không bị dồn cục. |
| `{t\|Mã}`, `{ui\|Mã}`, `{flag\|Mã}` | `251` | Biến dữ liệu hướng dẫn, giao diện và cờ trạng thái. | **Giữ nguyên toàn bộ thẻ không dịch bất kỳ ký tự nào bên trong.** |
| `{bind\|Phím}`, `{console_bind\|Phím}` | `140` | Hiển thị phím tắt người chơi đang cài đặt (ví dụ `[{bind\|Pause}]`). | **Giữ nguyên toàn bộ thẻ.** |
| `{0}`, `{1}`, `{2}`, `{count}`, `{source}`, `{target}`, `{text}`, `{roll}`, `{d20}`, `{dc}`, `{mod}`... | `650+` | Biến truyền động trong nhật ký chiến đấu (Combat Log) & hệ thống. | **Giữ nguyên tên biến**, sắp xếp lại trật tự câu tiếng Việt cho xuôi tai (ví dụ: `<b>{source}</b> tấn công <b>{target}</b> bằng <b>{text}</b>.`). |
| `{count_form\|số_ít\|số_nhiều}` | `4` | Chia danh từ số ít / số nhiều tiếng Anh theo biến `{count}`. | Danh từ tiếng Việt không biến đổi hình thái số nhiều $\rightarrow$ điền cùng 1 từ vào cả 2 vế: `{count_form\|cấp\|cấp}`. |
| `<b>...</b>`, `<i>...</i>`, `<u>...</u>`, `<color=...>`, `<size=...>`, `<align=...>`, `<sprite ...>`, `<link=...>` | `800+` | Thẻ định dạng Rich Text của Unity TextMeshPro. | Bảo toàn đầy đủ thẻ mở và thẻ đóng tương ứng. |

### 7.2. Bộ kiểm tra chất lượng tự động (QA Checklist) trước khi xuất `esES.json`
Mọi lô bản dịch trước khi ghi vào `1 Dich 50` và `2 Dich 100` phải vượt qua 6 bước kiểm tra tự động bằng script:
1. **Đủ khóa 100%:** Đúng `110.401` khóa UUID khớp 1:1 với `enGB.json`, định dạng UTF-8 (không BOM), JSON hợp lệ.
2. **Cân bằng thẻ đóng/mở:** Số lượng `{g|...}` == `{/g}`, `{n}` == `{/n}`, `{d|...}` == `{/d}`, `<b>` == `</b>`, `<color...>` == `</color>`.
3. **Bảo toàn mã định danh thẻ:** Tập hợp toàn bộ mã `Encyclopedia:...` / `Condition...` sau `{g|` và mã sau `{d|`, `{bind|`, `{flag|`, `{t|` trong bản dịch phải **trùng khớp 100%** với câu gốc trong `enGB.json`.
4. **Cú pháp `{mf|...|...}` hợp lệ:** Mọi thẻ `{mf|...}` có đúng 2 nhánh phân tách bằng `|`, không còn sót tiền tố tiếng Anh dính sát trước `{mf` (như `h{mf|...}` hay `L{mf|...}`).
5. **Bảo toàn biến động:** Mọi biến `{0}`, `{1}`, `{name}`, `{source}`, `{target}`, `{count}`, `{dc}`, `{d20}` có mặt ở câu gốc đều phải có mặt đầy đủ ở câu dịch.
6. **Kiểm tra nhất quán thuật ngữ:** Đối chiếu tự động với `THU_VIEN_THUAT_NGU.json` theo đúng chế độ `dich_50` và `dich_100`.
