# SCRAPPAW — Game Design Document (Chiến Khu Hẻm Cấm)

## 1. Tổng quan
- **Thể loại:** Top-down 3D PvE Extraction Shooter / Survival RPG (lấy cảm hứng từ *Escape from Duckov*).
- **Engine:** Unity `6000.3.11f1` (URP, New Input System, `Unity.AI.Navigation` NavMesh).

- **Màn hình vào game:** chạy ngay trong Căn cứ, camera thấp nhìn mèo và Rùa Mai Két. *Tiếp tục* / *Chơi mới* (3 độ khó) / *Điều khiển* / *Âm lượng* / *Thoát*; vào chơi thì camera lướt lên góc top-down trong 0,8 giây.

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

## 3. Bản đồ 1 — Hẻm Chợ Cũ (250 × 215 m)
Gồm **Hầm Trú Ẩn Bunker** phía Nam (ngăn cách bằng **Cửa Chống Nổ `BunkerGate`**) và **11 phân khu** nối bởi hệ thống đường đại lộ, vạch sang đường, trạm xe buýt & vật chắn chiến thuật:
1. **Sân Cổng & Trạm Gác Cũ:** Chốt barie, bốt gác có kính quan sát, bao cát đôi, biển chỉ dẫn phân khu, kiện gỗ tiếp tế.
2. **Chợ Đêm Trung Tâm:** 10 sạp hàng mái bạt có khay trưng bày & bảng hiệu, tháp đồng hồ 2 mặt phát sáng, quầy thu ngân khóa, xe đẩy hàng, bình gas nổ.
3. **Quán Ăn Đêm & Tạp Hóa Phía Tây:** Cổng biển hiệu Neon phát sáng, quầy bếp, quầy thu ngân, kệ hàng tạp hóa, bàn ăn trong nhà & ngoài hiên, máy bán nước tự động, tủ mát & tủ thuốc.
4. **Bãi Đỗ Xe & Xưởng Cơ Khí Tây Bắc:** Xưởng mái tôn, cầu nâng thủy lực 2 trụ, chồng lốp xe chắn đạn, 7 phương tiện (ô tô, xe van, xe tải thùng lớn), bàn nguội cơ khí (nguồn Cầu chì, Can xăng, Ắc quy 12V).
5. **Kho Hàng Sau Chợ & Phòng Két VIP:** Tổ hợp kho gạch nhiều lối tiếp cận, xe nâng hàng, kệ công nghiệp cao, Boss **Đại Ca Sẹo** + lính gác, và **Phòng Két VIP khóa bằng `LockedDoor`** (mở êm bằng Chìa khóa hoặc giữ `[E]` phá bằng Rìu Cứu Hỏa gây tiếng động lớn).
6. **Phố Điện Tử & Phòng Máy Chủ Đông Bắc:** Tòa nhà kỹ thuật với 4 dãy Server phát sáng, bàn sửa mạch 2 màn hình, Robot tuần tra, và **Trạm Biến Áp + Máy Phát Điện (`PowerGenerator`)** cần lắp Cầu chì / Can xăng / Ắc quy và trụ vững qua 9 giây khởi động ồn ào để cấp điện cho cổng rút lui `E4`.
7. **Bãi Container Đông Nam:** Mê cung container hàng hải chồng tầng, gồm cả **Container mở hai đầu đi xuyên vào trong** chứa hòm hàng lậu, kiện pallet và hành lang bắn tỉa.
8. **Trạm Xăng & Bến Xe Cũ (Tây, nguy hiểm ☠☠):** Vào bằng hai lối rộng 12m trên tường tây cũ (`z = 19` và `z = -31`). Mái che 4 trụ bơm (nổ như bình gas, hai đảo cách nhau nên không nổ lây), quầy thu ngân, **kho khóa** (mở êm bằng `Chìa Khóa Kho Trạm Xăng` hay nằm ở ghế chờ bến xe, hoặc phá bằng Rìu Cứu Hỏa) chứa 2 tủ phụ tùng và 1 thùng hàng, xe khách hỏng và phòng vé có tủ thuốc.

9. **Nhà Trọ Mèo Hoang:** Phòng 204 chỉ mở bằng chìa. Phòng 205 và kho sau quầy lễ tân có tường nứt. Hộp M67 sau quầy đầy lại ở mỗi lượt.
10. **Bãi Phế Liệu & Chốt Đồi:** Hai dốc lên gò, cầu thang lên chốt quan sát. Lão Thợ Rèn báo đòn trước khi quét búa hoặc lao tới, rơi Vi Xử Lý Lidar AI và có thể rơi GPU.
11. **Kênh Nước Đen & Hầm Kho Ngầm:** Bờ kè không cho lội xuống. Sửa Cầu công vụ bằng 2 Gỗ hoặc Cầu thép bằng 2 Gỗ và 2 Ống kim loại. Cầu đã sửa dùng được đến hết lượt. Hai dốc dẫn xuống kho, nơi có hòm linh kiện và hòm khóa có thể chứa Bitcoin.

### Cơ chế Chiến thuật & Sự kiện Động trên Map 1
- **5 Điểm Rút Lui (`E1–E5`) có Cột Đèn Hiệu Đổi Màu:**
  - `E1` (Cổng Bắc) & `E3` (Bến Xe Tải Tây Bắc): Luân phiên đóng/mở ngẫu nhiên mỗi lượt Raid (luôn đảm bảo ít nhất 1 cổng mở).
  - `E2` (Hầm Cống Đông Bắc - 5s): Luôn mở nhưng yêu cầu trang bị **Xà Beng / Rìu Cứu Hỏa**.
  - `E4` (Cổng Điện Bãi Container - 7s): Yêu cầu bật **Máy Phát Điện Trạm Biến Áp** để mở khóa.
  - `E5` (Cửa Cống Thoát Nước, 10 giây): Luôn mở. Bảng rút lui, bản đồ và HUD báo đường bị chặn cho tới khi sửa một trong hai cầu.
- **Sự kiện Thùng Tiếp Tế Quân Sự Thả Dù (`AirdropDirector`):** Giữa mỗi lượt Raid, máy bay thả 1 thùng quân nhu dù cam kèm cột khói & pháo sáng đỏ xuống 1 trong 9 bãi trống ngẫu nhiên, thu hút cả người chơi lẫn AI lân cận.
- **AI Tuần Tra `NavMesh`:** 23 kẻ địch (có Lão Thợ Rèn) di chuyển theo lộ trình tuần tra trên `NavMesh` đã bake sẵn, biết vòng qua tường/container/xe cộ, gọi đồng đội gần đó cảnh giác và không vượt vào vùng Bunker.
- **Bản đồ Chiến thuật `[M]` & Mini-Map:** Hiển thị toàn cảnh các phân khu, bờ kênh, cầu và trạng thái `E1–E5`, vị trí Máy phát, Cửa két, Pháo sáng tiếp tế, Rùa Mai Két và cho phép click chuột trái đặt **Điểm đánh dấu đường đi `◆`** hiện khoảng cách trực tiếp trên màn hình.
- **Khám phá:** M67 hoặc M32 phá được tường nứt. Giữ `[E]` với Xà Beng hoặc Rìu Cứu Hỏa để đào mỗi chỗ một lần trong lượt. Đồ chưa vừa ba lô vẫn nằm dưới hố. Ghi chú, chỗ đào và tường nứt đã tìm thấy được lưu và hiện trên bản đồ lớn `[M]`.
- **Nhiệm vụ:** Sau khi hạ Đại Ca Sẹo, nhận thêm nhiệm vụ 17–21: phá 1 tường nứt, đào 2 chỗ giấu đồ, sửa 1 cầu sang Hầm Kho Ngầm, hạ Lão Thợ Rèn và rút lui qua E5. Tiền thưởng theo thứ tự là 450, 360, 420, 1.200 và 500 Xu.

## 4. Bản đồ 2 — Rừng Cấm Ngoại Ô (250 × 250m)
Đi từ bảng Xuất Kích ở Căn cứ (`Q` đổi khu). Địa hình cao thấp: đồi 1.75m, đài quan sát 3.2m, lòng suối −1.1m; vách đất chắn đạn và tầm nhìn, nhảy xuống được nhưng không trèo ngược lên.
1. **Miệng Cống Xả & Bìa Rừng Nam:** nơi bắt đầu, lán kiểm lâm.
2. **Rừng Già & Khe Suối:** 3 cầu gỗ, lòng suối lội được.
3. **Hồ Nước Lặng & Nhà Sàn:** đồ ăn, thuốc.
4. **Đồi Trung Tâm & Chòi Canh:** lính bắn tỉa, hòm trinh sát.
5. **Trại Phỉ Đường Đèo:** hòm đạn, ắc quy, can xăng.
6. **Tháp Viễn Thông Rỉ Sét:** linh kiện, cầu chì, tháp phát sóng.
7. **Xưởng Cưa Hoang:** trùm *Thợ Săn Chột* và Phòng Két Quân Nhu.
8. **Trạm Xăng & Gara Rừng (Đông Nam):** 2 trụ bơm nổ được, Cột Tín Hiệu thứ ba.
9. **Kho Quân Nhu & Sân Cửa Hầm (Đông Bắc):** xạ thủ dắt hai chó săn; nắp hầm dẫn xuống **Hầm Quân Nhu**.
10. **Bãi Gỗ & Hang Thú (Tây Bắc):** trùm nhỏ *Cáo Chớp*; Phỉ và Thú Hoang đánh nhau.
11. **Bến Thuyền Cũ (Tây Nam):** chìa Kho Y Tế hay nằm trên bàn ở lán.
12. **Hầm Quân Nhu:** phòng thang và quầy *Ông Ba Mũ Trùm*, kho có 2 lính, hành lang khí độc, phòng sạch với lối ra `F5`. Bốn phòng dựng cạnh bản đồ (tâm 260, 110) chứ không nằm chồng bên dưới, nên tiếng động, đạn và mưa không lọt qua lại giữa hai tầng.

### Cơ chế riêng
- **Cầu gãy (`BrokenBridge`):** cả 3 cầu sập nhịp giữa lúc vào trận. Tốn 2 Gỗ, giữ `[E]` 4 giây (2.4 giây với Xà Beng hoặc Rìu), tiếng búa vang 14m. Sửa xong thì địch cũng đi qua được.
- **Bụi rậm (`StealthBush`):** ngồi trong bụi, tầm nhìn của địch chưa giao chiến còn 42%, nhưng không dưới 3m.
- **Bãi cành khô (`TwigPatch`):** chạy qua kêu xa 11m (bước thường 5.5m); đi ngồi thì êm. **Lội suối** chậm 14%.
- **Tháp Viễn Thông (`SignalTower`):** cần Cầu chì hoặc Ắc quy, trụ 9 giây ồn ào. Xong thì mở `F4`, hiện mọi hòm chưa mở trên bản đồ và gọi thêm một thùng tiếp tế gần tháp. Trước đó bản đồ chỉ hiện các hòm ở gần.
- **Bẫy kẹp (`ForestTrap`, `LaidTrap`):** 6 cái. Đạp trúng bị giữ chân 1.2 giây, mất ít máu, kêu xa 12m. Giữ `[E]` để gỡ và lấy bẫy, giữ `[T]` để đặt lại. Bẫy của mình giữ địch 4,5 giây, giữ trùm 0,9 giây, dùng một lần.
- **Đàn quạ (`CrowFlock`):** 6 cây. Chạy hoặc bắn gần cây thì quạ bay lên và địch tới xem; đi khẽ thì không. Địch chạy ngang cũng làm quạ bay, người chơi được báo hướng. Khoảng 3 phút sau quạ mới đậu lại.
- **Dây lon (`TinCanLine`):** 2 dây ở lối vào Trại Phỉ, kêu một lần mỗi lượt. Gỡ được trong im lặng, hoặc bắn cho kêu để dụ lính.
- **Cổng chốt (`OneWayGate`):** cổng sau Trại Phỉ chỉ rút then được từ phía trong, mở tới hết lượt.
- **Khám phá:** 1 lô cốt có tường nứt, 3 chỗ đào, 9 ghi chú (7 của người kiểm lâm, 2 dưới hầm).
- **Khí độc (`ToxicZone`):** mất 15 máu mỗi giây nhân theo độ khó, giáp không đỡ. Nhịp thở đầu 0,7 giây không mất máu. Bấm `[X]` đeo Mặt Nạ Phòng Độc; đeo vào thì thể lực hồi chậm hơn và rìa màn hình tối đi.
- **Thương nhân (`RaidMerchant`):** chỉ nhận Túi Xu có trong ba lô (100 Xu một túi, đổi ở bảng Xuất Kích). Hàng có hạn mỗi lượt, đắt nhất là 1 Lông Vũ giá 8 túi.
- **Phòng Két Quân Nhu:** chỉ mở bằng chìa khóa rơi từ Thợ Săn Chột, không phá được.
- **Rút lui:** `F1` và `F2` thay phiên mở; `F3` (Cửa Cống Bến Thuyền, góc tây nam) luôn mở nhưng cần Xà Beng/Rìu; `F4` (tời cáp ở Bãi Gỗ, tây bắc) cần Tháp Viễn Thông; `F5` (Cống Ngầm, 8 giây) luôn mở nhưng nằm sau hành lang khí độc dưới hầm. Mỗi góc bản đồ một lối ra, hai lối gần nhất cách nhau hơn 100 m.
- **Thời tiết Bão Rừng (cả ba khu):** địch chỉ thấy người chơi ở khoảng 60% tầm thường, bước chân nhỏ hơn, người chơi cũng nhìn gần và khó nghe. Sét lóe thì trong chớp mắt ai cũng thấy xa như ban chiều. Dưới hầm không có bão.

### Địch (34)
Địch ở khu này cầm súng thật và rơi đúng loại đạn của súng đó (`EnemyGun.cs`).

| Loại | Vũ khí |
|---|---|
| Thú Hoang (`Feral`) | Khựng lại gầm gừ rồi vồ; né sang bên là trượt |
| Mèo Mướp | Glock 19 hoặc shotgun hai nòng cưa ngắn |
| Mèo Côn Đồ | Gậy bóng chày hoặc Uzi |
| Mèo Canh Gác | AK-74M, loạt 3 viên |
| Trinh Sát Rừng (`ForestScout`), Mèo Mắt Cú | Súng ngắm, có tia laser báo trước |
| Xạ thủ (`Marksman`) và chó săn (`Hound`) | Mosin bắn từ xa; hai chó đuổi cắn nhưng không rời chủ quá 26m |
| Trùm nhỏ Cáo Chớp (`BossFox`) | Lướt thẳng theo vạch báo trước, hoặc phóng điện quanh mình; dưới 45% máu thì lướt hai lần |
| Trùm Thợ Săn Chột (`BossHunter`) | PKM khi ở xa, shotgun M870 khi áp sát; vùng đỏ báo trước mỗi loạt |

Phỉ và Thú Hoang ở Bãi Gỗ đánh nhau khi người chơi tới gần khu đó. Địch tự hạ nhau thì không rơi đồ và không tính nhiệm vụ, trừ khi người chơi đã gây ít nhất 1/3 sát thương.

### Nhiệm vụ 12–16
Hiện ra sau khi hạ Đại Ca Sẹo: lấy đồ ăn ở nhà sàn, sửa một cây cầu, bật tháp, mở phòng két, hạ Thợ Săn Chột.

## 5. Bản đồ 3 — Thị Trấn Bến Sắt (270 × 272 m)
Mở sau khi hạ Đại Ca Sẹo (Khu 1), rồi Thợ Săn Chột (Khu 2, nhiệm vụ 16), chọn ở bảng Xuất Kích (`Q` đổi khu, bỏ qua khu chưa mở). Ba phố ngang và ba ngõ dọc chia thị trấn thành các khối, ga tàu nằm ở phía nam. Người chơi bắt đầu ở đầu tây sân ga. Mỗi trận 16 phút.
1. **Ga Tàu Nam:** phòng chờ, quầy vé, kho hành lý, sân ga có mái che, một toa khách đi xuyên qua được.
2. **Quảng Trường Ga:** tượng mèo, trạm xe buýt, bãi xe máy.
3. **Phố Thuốc & Tạp Hóa:** hiệu thuốc và tiệm tạp hóa, vào trong được.
4. **Dãy Kim Khí & Quán Ăn:** đồ nghề, phụ tùng, đồ ăn.
5. **Kho Hàng Ga (☠☠☠):** 2 hòm súng, 1 tủ linh kiện, lính gác và robot.
6. **Bãi Hàng Ga:** container, cần trục, lối ra `G1`.
7. **Siêu Thị Mèo Vàng (☠☠):** bãi xe trống có lính bắn tỉa; bên trong có dãy kệ, quầy hàng và kho sau.
8. **Đường Ray Nhánh (☠☠):** toa hàng bỏ lại, đường ray chạy lên Xưởng.
9. **Trường Học Cũ:** lớp học, thư viện, phòng giáo viên, sân trường.
10. **Khu Nhà Ống & Dấu X Đỏ (☠☠):** hẻm nhỏ, năm căn nhà ống vào được, Nhà Dấu X Đỏ khóa kín.
11. **Công Trường (☠☠):** sàn bê tông cao 1,8 m, giàn giáo 3,4 m có lính bắn tỉa, cần cẩu.
12. **Mỏ Đá Lộ Thiên (☠☠):** hố hai tầng sâu 1,1 m và 2,2 m, Kho Mìn xây kín, lối ra `G3`.
13. **Nhà Máy Điện (☠☠☠):** gian tua-bin có Cầu Dao Tổng, phòng điều khiển, trạm biến áp, bãi than.
14. **Xưởng & Bãi Toa Tàu (☠☠):** nhà xưởng, toa hỏng, lối ra `G2`.
15. **Trạm Gác & Chợ Ngầm (☠☠☠):** chốt chặn, sạp hàng lậu trong nhà kho, xe tải ở lối ra `G4`.

### Cơ chế riêng
- **Điều kiện mở (`GameManager.CanGoTo`):** khu chưa mở hiện hình ổ khóa và cách mở trên bảng Xuất Kích. Xong nhiệm vụ 16 thì có thông báo. Bản lưu nào đã xong nhiệm vụ này thì vào được ngay.
- **Đường ray:** thấp hơn sân ga 0,8 m, bờ sân ga che được người. Đi lên lại bằng 3 dốc: hai đầu sân ga và cạnh Bãi Hàng Ga.
- **Tầng cao thấp:** Công Trường và Mỏ Đá có dốc đi bộ lên xuống, tầng nào cũng quay lại được.
- **Đồ đạc:** 66 hòm cố định và 77 chỗ đồ rời, kể cả trong hầm.
- **Rút lui:** `G1` (Cống Bãi Hàng Ga, đông nam) và `G2` (Cống Đường Ray Đông Bắc), mỗi lối 10 giây. Hai lối bốc thăm mỗi lượt, luôn có ít nhất một lối mở, có khi cả hai. `G3` (Cống Đáy Mỏ Đá, tây nam) mở mỗi lượt, 7 giây, phải cầm Xà Beng hoặc Rìu. `G4` (Xe Tải, tây bắc), 9 giây, chỉ dùng được sau khi đóng Cầu Dao Tổng. `G5` (Cống Tiền Sảnh, trong hầm) luôn mở, 8 giây, không cần đi qua khí độc.
- **Cầu Dao Tổng (`MasterBreaker`):** ở gian tua-bin, cần Cầu Chì hoặc Ắc Quy, chờ 9 giây. Có điện thì mở `G4`, gian tua-bin sáng đèn và đoạn cáp rò hết điện.
- **Cáp rò điện (`LiveWire`):** vũng nước trên lối ngắn tới cầu dao. Tắt 1,9 giây, lóe báo 0,6 giây, có điện 1,5 giây (16 máu mỗi nửa giây). Chạy qua ngay lúc vừa tắt thì không sao; có hai đường vòng. Địch tự đi vòng.
- **Nhà Dấu X Đỏ:** 3 hòm (bảng đồ `redx`, có GPU và Bitcoin), chỉ mở bằng *Chìa X Đỏ*. Chìa nằm ở chốt gác hoặc dưới chỗ đào; mang về căn cứ thì được giữ vĩnh viễn.
- **Hầm Tiền Sảnh K-09:** phòng thép ở góc Chợ Ngầm, mở bằng *Chìa Tiền Sảnh K-09* do Đại Tá Sắt giữ; mang về căn cứ thì được giữ vĩnh viễn. Dưới hầm có sảnh thang, phòng camera, đại sảnh, hành lang khí độc (cần Mặt Nạ) dẫn tới Kho Mẫu, và phòng cống có `G5`. Dựng lệch ở tâm (280, 110) như Hầm Quân Nhu. Cửa Áp Suất chưa mở được.
- **Camera báo động (`SecurityCamera`):** quét qua lại, vùng sáng trên sàn là vùng nhìn. Đứng trong đó khoảng 0,9 giây thì còi hú và lính trong hầm kéo tới. Tủ, giá máy và khói che được. Bắn, lựu đạn hoặc EMP làm hỏng camera đến hết trận.
- **Cò Mũ Phớt (`RaidMerchant`):** thương nhân dưới chân thang, nhận Túi Xu như Ông Ba Mũ Trùm.
- **Nhiệm vụ 22–24:** mở Nhà Dấu X Đỏ, hạ Đại Tá Sắt, xuống hầm rồi rút lui qua `G5`.
- **Khám phá:** Kho Mìn có tường nứt (phá bằng M67 hoặc M32), 3 chỗ đào, 7 ghi chú kể tiếp chuyện Kiểm lâm Vằn, 3 Cột Tín Hiệu cho Cổng Dịch Chuyển.
- **Thùng tiếp tế:** mỗi lượt một thùng thả dù xuống 1 trong 11 bãi trống.
- **Thời tiết:** dùng được cả bốn loại: Chiều Tạnh Mưa, Đêm Khuya, Mưa Rào, Bão Rừng.

### Địch (43)
Súng giao theo mã trong danh mục vũ khí (`EnemySpawnDef.With`), địch rơi đúng loại đạn của súng đó. Cách đánh của các loại mới nằm ở `EnemyAI.Town.cs`, ngoại hình ở `TownFoeModels.cs`, đòn báo trước trên mặt đất ở `GroundStrike.cs`.

| Loại | Số lượng | Vũ khí, cách đánh |
|---|---|---|
| Mèo Mướp | 10 | 5 con cầm Glock 19, 5 con cầm shotgun hai nòng cưa ngắn |
| Mèo Côn Đồ | 6 | 4 con cầm Uzi, 2 con cầm gậy bóng chày |
| Mèo Canh Gác | 7 | 5 con cầm AK-74M, 1 con cầm shotgun M870, 1 con cầm Uzi |
| Mèo Mắt Cú | 2 | Mosin, có tia laser báo trước |
| Robot Hút Bụi Mk-II | 2 | Không cầm súng, đuổi áp sát |
| Đội Tốc Độ (`Speeder`) | 3 | Uzi; trượt vòng quanh mèo, chỉ bắn khi dừng lại |
| Lính Khiên (`Shielder`) | 4 | Glock 19; khiên chặn đạn phía trước, quay chậm. Vòng ra sau, hoặc bắn vỡ khiên thì nó choáng |
| Đội Thu Hồi K-09 (`Recovery`) | 5 | AK-74M, Uzi, M870; phe thứ ba, 3 con đi dọc phố bắc, 2 con canh hầm; đánh cả Phỉ lẫn người chơi |

**Bốn trùm**, mỗi trùm có bảng đồ rơi riêng:

| Trùm | Nơi ở | Cách đánh |
|---|---|---|
| Đại Tá Sắt (`BossColonel`, 460 máu) | Nhà Máy Điện, đi cùng Đội Tốc Độ | AK-74M xen kẽ loạt pháo có vòng đỏ báo trước; dưới nửa máu thì rơi giáp và thêm một quả mỗi loạt |
| Lão Pháo Dây (`BossCrackers`, 280 máu) | Công Trường | Dây pháo chạy thẳng tới mèo, ném bó pháo, thả pháo dưới chân khi bị áp sát |
| Quản Đốc Mỏ (`BossForeman`, 340 máu) | Mỏ Đá | Quét cuốc khi gần, bổ đất tạo ba vết nứt; dưới 40% máu thì đánh hai lần liền |
| Đầu Gấu Trường Cũ (`BossBully`, 250 máu) | Trường Học | Ba đòn gậy, lao thẳng theo vạch báo trước; đâm vào tường thì choáng |

