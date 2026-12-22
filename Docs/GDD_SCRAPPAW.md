# SCRAPPAW — Game Design Document (Chiến Khu Hẻm Cấm)

## 1. Tổng quan
- **Thể loại:** Top-down 3D PvE Extraction Shooter / Survival RPG (lấy cảm hứng từ *Escape from Duckov*).
- **Engine:** Unity `6000.3.11f1` (URP, New Input System, `Unity.AI.Navigation` NavMesh).

## 2. Hệ thống Vũ khí Thực Tế (Real-World Arsenal)
- **13 Súng ngoài đời thật:**
  - *Pistol:* `Glock 19`, `Desert Eagle .50 AE`
  - *SMG:* `HK MP5A3`, `FN P90`, `KRISS Vector .45`
  - *Shotgun:* `Remington M870`, `Saiga-12K`
  - *Assault Rifle:* `AK-74M`, `Colt M4A1`, `FN SCAR-H 7.62`
  - *DMR / Sniper:* `SVD Dragunov`, `AWM .338 Lapua`
  - *Special:* `Súng Xung Điện Taser X26`
- **Phụ kiện Độ Súng 3D (5 Slot):** `Ống Giảm Thanh PBS/Osprey`, `Phanh Đầu Nòng DTK-1`, `Kính EOTech Holo`, `Ống Ngắm ACOG 4x`, `Đèn Pin SureFire X300`, `Mô-đun Laser AN/PEQ-15`, `Băng Đạn STANAG`, `Băng Đạn Kép Magpul`, `Băng Trống Drum 50–75v`, `Đạn FMJ / Lõi Thép AP / Đầu Rỗng JHP`.
- **7 Vũ khí Cận chiến:** `Xà Beng Thép`, `Dao Găm M9 Bayonet`, `Gậy Bóng Chày Louisville`, `Chảo Gang Đúc` (đỡ đạn bắn sau lưng), `Rìu Cứu Hỏa`, `Dùi Cui Điện Stun Baton`, `Kiếm Katana Thép Rèn` (tụ lực lướt chém *Iai Dash*).
- **7 Lựu đạn / Đồ ném:** `Lựu Đạn Nổ M67`, `Lựu Đạn Khói M18`, `Lựu Đạn Choáng M84`, `Bom Xăng Molotov`, `Pháo Đánh Lạc Hướng`, `Lựu Đạn Xung Điện EMP`, `Lựu Đạn Khí Gây Mê`.

## 3. Bản đồ 1 Hoàn Thiện — Khu Hẻm Chợ Cũ (180 × 180m)
Gồm **Hầm Trú Ẩn Bunker** phía Nam (ngăn cách bằng **Cửa Chống Nổ `BunkerGate`**) và **7 Phân khu chi tiết** nối bởi hệ thống đường đại lộ, vạch sang đường, trạm xe buýt & vật chắn chiến thuật:
1. **Sân Cổng & Trạm Gác Cũ:** Chốt barie, bốt gác có kính quan sát, bao cát đôi, biển chỉ dẫn phân khu, kiện gỗ tiếp tế.
2. **Chợ Đêm Trung Tâm:** 10 sạp hàng mái bạt có khay trưng bày & bảng hiệu, tháp đồng hồ 2 mặt phát sáng, quầy thu ngân khóa, xe đẩy hàng, bình gas nổ.
3. **Quán Ăn Đêm & Tạp Hóa Phía Tây:** Cổng biển hiệu Neon phát sáng, quầy bếp, quầy thu ngân, kệ hàng tạp hóa, bàn ăn trong nhà & ngoài hiên, máy bán nước tự động, tủ mát & tủ thuốc.
4. **Bãi Đỗ Xe & Xưởng Cơ Khí Tây Bắc:** Xưởng mái tôn, cầu nâng thủy lực 2 trụ, chồng lốp xe chắn đạn, 7 phương tiện (ô tô, xe van, xe tải thùng lớn), bàn nguội cơ khí (nguồn Cầu chì, Can xăng, Ắc quy 12V).
5. **Kho Hàng Sau Chợ & Phòng Két VIP:** Tổ hợp kho gạch nhiều lối tiếp cận, xe nâng hàng, kệ công nghiệp cao, Boss **Đại Ca Sẹo** + lính gác, và **Phòng Két VIP khóa bằng `LockedDoor`** (mở êm bằng Chìa khóa hoặc giữ `[E]` cạy bằng Xà Beng/Rìu gây tiếng động lớn).
6. **Phố Điện Tử & Phòng Máy Chủ Đông Bắc:** Tòa nhà kỹ thuật với 4 dãy Server phát sáng, bàn sửa mạch 2 màn hình, Robot tuần tra, và **Trạm Biến Áp + Máy Phát Điện (`PowerGenerator`)** cần lắp Cầu chì / Can xăng / Ắc quy và trụ vững qua 9 giây khởi động ồn ào để cấp điện cho cổng rút lui `E4`.
7. **Bãi Container Đông Nam:** Mê cung container hàng hải chồng tầng, gồm cả **Container mở hai đầu đi xuyên vào trong** chứa hòm hàng lậu, kiện pallet và hành lang bắn tỉa.

### Cơ chế Chiến thuật & Sự kiện Động trên Map 1
- **4 Điểm Rút Lui (`E1–E4`) có Cột Đèn Hiệu Đổi Màu:**
  - `E1` (Cổng Bắc) & `E3` (Bến Xe Tải Tây Bắc): Luân phiên đóng/mở ngẫu nhiên mỗi lượt Raid (luôn đảm bảo ít nhất 1 cổng mở).
  - `E2` (Hầm Cống Đông Bắc - 5s): Luôn mở nhưng yêu cầu trang bị **Xà Beng / Rìu Cứu Hỏa**.
  - `E4` (Cổng Điện Bãi Container - 7s): Yêu cầu bật **Máy Phát Điện Trạm Biến Áp** để mở khóa.
- **Sự kiện Thùng Tiếp Tế Quân Sự Thả Dù (`AirdropDirector`):** Giữa mỗi lượt Raid, máy bay thả 1 thùng quân nhu dù cam kèm cột khói & pháo sáng đỏ xuống 1 trong 6 bãi trống ngẫu nhiên, thu hút cả người chơi lẫn AI lân cận.
- **AI Tuần Tra `NavMesh`:** 15 kẻ địch thuộc 6 chủng loại di chuyển theo lộ trình tuần tra trên `NavMesh` đã bake sẵn, biết vòng qua tường/container/xe cộ, gọi đồng đội gần đó cảnh giác và không vượt vào vùng Bunker.
- **Bản đồ Chiến thuật `[M]` & Mini-Map:** Hiển thị toàn cảnh 8 phân khu, trạng thái `E1–E4`, vị trí Máy phát, Cửa két, Pháo sáng tiếp tế, Rùa Mai Két và cho phép click chuột trái đặt **Điểm đánh dấu đường đi `◆`** hiện khoảng cách trực tiếp trên màn hình.
- **28 Hòm Đồ Chuyên Biệt + 36 Điểm Vật Phẩm Rời** (tự động thay đổi tỉ lệ xuất hiện & chủng loại theo phân khu ở các lượt xuất kích tiếp theo) cùng **11 Nhiệm Vụ Cư Dân Bunker**.
