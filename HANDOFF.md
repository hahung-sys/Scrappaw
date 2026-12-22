# HANDOFF — SCRAPPAW (Unity 6000.3.11f1 URP)
## Thay đổi gần nhất
- `Assets/Scrappaw/Scripts/Gameplay/HemChoCuLayout.cs` & `EnemyAI.cs`: Tách dữ liệu 8 phân khu, tuyến tuần tra và tọa độ thả dù của Map 1 (`180x180m`); sửa lỗi crash tag `"Enemy"` chưa khai báo; tích hợp dẫn đường `NavMesh` + `NavMeshObstacle` thông minh và gọi hội đồng đội gần đó.
- `Assets/Scrappaw/Scripts/Gameplay/MapInteractables.cs`, `LootCrate.cs`, `PlayerController.cs`: Thêm tương tác giữ phím `[E]` có thanh tiến trình cho **Cửa Thép Phòng Két VIP** (`LockedDoor` — mở bằng chìa hoặc cạy bằng Xà Beng/Rìu gây ồn), **Máy Phát Điện Trạm Biến Áp** (`PowerGenerator` — lắp Cầu chì / Can xăng / Ắc quy để cấp điện mở cổng `E4`), **Cửa Hầm Bunker** (`BunkerGate` — tách biệt hoàn toàn vùng an toàn và vùng chiến đấu), và **Thùng Tiếp Tế Quân Sự Thả Dù** (`AirdropDirector` — pháo sáng đỏ giữa trận).
- `Assets/Scrappaw/Scripts/Core/GameManager.cs` & `Inventory/InventorySystem.cs`: Luân phiên điểm rút lui mở theo từng lượt Raid (`E1–E4` kèm cột đèn hiệu đổi màu theo trạng thái), làm mới ngẫu nhiên vật phẩm rời theo phân khu, dùng được chìa khóa ngay trong trận nhặt được, dọn sạch túi đồ rơi của lượt cũ (`RaidSpawned`), mở rộng chuỗi nhiệm vụ Map 1 lên **11 nhiệm vụ**.
- `Assets/Scrappaw/Scripts/UI/ScrappawHUD.cs`: Thêm **Bản Đồ Chiến Thuật Toàn Màn Hình `[M]`** (xem trạng thái trực tiếp của `E1–E4`, Máy phát, Cửa két, Thùng thả dù; click chuột trái đặt điểm đánh dấu `◆` hiển thị khoảng cách ngoài màn hình), nâng cấp Mini-Map và Banner thông báo khi bước vào phân khu mới.
- `Assets/Scrappaw/Scripts/Editor/ScrappawSetupEditor.cs` & `Scenes/HemChoCu.unity`: Nâng cấp kiến trúc chi tiết cho cả 8 khu của Map 1 (vạch sang đường, trạm xe buýt, rào bê tông, thùng rác, xe tải thùng, xe nâng, cầu nâng gara, biển hiệu phát sáng, container mở đi xuyên qua, 28 hòm đồ + 36 điểm nhặt đồ rời, 10 bình gas nổ) và tự động bake `NavMeshSurface` thẳng vào scene `HemChoCu.unity`.
## Quyết định & Quy ước cần giữ
- Chỉ dùng `UnityEngine.InputSystem` (`activeInputHandler: 1`); toàn bộ màu lấy từ `Palette.cs` (không dùng `Color.*` trực tiếp); kiểm tra kẻ địch qua `EnemyAI.IsEnemyObject(...)` (không phụ thuộc Unity Tag).
- Vũ khí giữ tên thực tế; AI vừa sức kiểu *Duckov* (`Chill` mặc định) và không bao giờ vượt qua vách hầm Bunker (`Z < -62.5`); Rùa Mai Két bỏ qua cân nặng và bảo toàn đồ 100% khi chết.
## Lỗi tồn đọng
- Không có lỗi compile/warning C#; scene `Assets/Scrappaw/Scenes/HemChoCu.unity` đã được build và bake NavMesh sẵn sàng bấm Play. Tiến trình người chơi hiện lưu trong RAM (mất khi tắt Play).
## Bước tiếp theo
- Làm hệ thống Save/Load JSON (lưu Xu, kho Stash, Rùa Mai Két, súng/phụ kiện đã mở, chìa khóa đã quét, tiến độ 11 Quest).
- Chuyển HUD từ `OnGUI` sang `uGUI` Canvas, thêm Main Menu và xây dựng Bản đồ 2 (*Siêu Thị Đóng Cửa*).
