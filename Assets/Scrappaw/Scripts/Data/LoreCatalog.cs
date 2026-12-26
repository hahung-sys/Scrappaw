using System.Collections.Generic;

namespace Scrappaw.Data
{
    public class LoreText
    {
        public string kind;   // after "Đọc"
        public string title, body, signed;
    }

    /// <summary>What the papers around the market, in the forest and in the town say. Several tell where to look, none is needed to go on.</summary>
    public static class LoreCatalog
    {
        private static readonly Dictionary<string, LoreText> Texts = new Dictionary<string, LoreText>
        {
            ["station_log"] = new LoreText
            {
                kind = "sổ trực", title = "Sổ trực Trạm Xăng",
                body = "Ca đêm. Hai trụ bơm gần đường lại rỉ xăng, đã dặn đừng bắn nhau quanh đó.\n\nKhách trọ bên Nhà Trọ Mèo Hoang gửi tôi giữ một gói nhỏ. Tôi chôn sau bồn dầu, chỗ nhựa đường vỡ, rồi lấp đất lại. Ai cầm xà beng thì đào giúp.",
                signed = "Bác Mun, ca ba"
            },
            ["bus_ticket"] = new LoreText
            {
                kind = "tấm vé", title = "Vé xe chuyến cuối",
                body = "Chuyến 22 giờ, ghế 14. Không ai lái.\n\nMặt sau có chữ viết vội: \"Đường nào cũng rào rồi. Tao quay lại nhà trọ, giấu đồ dưới bồn đất góc sân phía bắc. Mày đến sau thì đào lên mà tiêu.\"",
                signed = "Không ký tên"
            },
            ["motel_ledger"] = new LoreText
            {
                kind = "sổ khách", title = "Sổ khách Nhà Trọ Mèo Hoang",
                body = "Phòng 201, 203: trả rồi. Phòng 202: đi vội, bỏ quên cả chìa khóa phòng 204 của người khác.\n\nKho sau quầy: chủ cũ xây bít lại, vữa còn ướt đã nứt một đường. Thợ bảo gõ không ăn thua, phải cho nổ. Hộp M67 của lính gác gửi vẫn nằm cạnh quầy, tôi không dám đụng vào.",
                signed = "Lễ tân Bông"
            },
            ["motel_guest"] = new LoreText
            {
                kind = "lá thư", title = "Thư viết dở",
                body = "Đêm nào cũng nghe tiếng kéo thùng bên phòng 205. Sáng ra thì không còn phòng 205 nữa, chỉ có mảng tường gạch mới.\n\nTôi áp tai vào vách phía bắc phòng 206, nghe trống rỗng. Vách nứt từ sàn lên quá đầu. Nếu tôi có một quả lựu đạn...",
                signed = "Khách phòng 203"
            },
            ["smith_order"] = new LoreText
            {
                kind = "đơn hàng", title = "Đơn hàng của Lão Thợ Rèn",
                body = "Gọt nòng ba khẩu. Vá áo giáp hai bộ. Lõi robot thu được thì để trên bàn, tao tự tháo.\n\nNhắc đám lính gác: đừng lại gần lúc tao đang giơ búa. Tao vung chậm, nhưng đứa nào không chịu né thì tao không chịu trách nhiệm.",
                signed = "Lão Thợ Rèn"
            },
            ["lookout_log"] = new LoreText
            {
                kind = "nhật ký gác", title = "Nhật ký Chốt Đồi",
                body = "Từ đây thấy hết ngã tư phía đông. Đất cạnh mép gò lại tơi lên, chắc có đứa chôn của lúc đổi ca.\n\nĐêm qua có người lội xuống Kênh Nước Đen rồi không lên nữa. Hai cây cầu đều gãy. Dưới kho ngầm bên kia bờ vẫn sáng đèn.",
                signed = "Mắt Cú số 2"
            },
            ["canal_bridge"] = new LoreText
            {
                kind = "phiếu sửa cầu", title = "Phiếu sửa cầu Kênh Nước Đen",
                body = "Cầu công vụ cần hai miếng gỗ. Tôi để ván hai bên lối vào đầu cầu phía tây. Cầu thép cần thêm hai ống thép ngoài hai miếng gỗ; vật tư nằm cạnh đầu cầu phía Bãi Container.\n\nĐường tới E5 đang bị chặn. Vá xong một nhịp thì men theo bờ kè sang sân cống.",
                signed = "Tổ bảo trì bờ kè"
            },
            ["depot_log"] = new LoreText
            {
                kind = "nhật ký kho", title = "Biên bản bàn giao Hầm Kho Ngầm",
                body = "Hai hòm đã chuyển vào kho phụ. Cửa cũ bị xây bít bằng gạch. Nhìn vách phía đông từ lối dốc nam sẽ thấy mạch vữa nứt.\n\nĐừng gõ thử. Đội gác nghe thấy cả tiếng khay ốc rơi. Hộp M67 vẫn ở đầu dãy bàn phân loại.",
                signed = "Mun, tổ phân loại"
            },
            ["forest_ranger_cabin"] = new LoreText
            {
                kind = "sổ trực", title = "Sổ trực Lán Kiểm Lâm",
                body = "Thợ Săn Chột đã kéo người chiếm Xưởng Cưa Hoang, vác theo cả khẩu súng máy. Hắn từng đi rừng chung với tôi, giờ lại xua quân lùng khắp lối mòn.\n\nTôi bỏ lán này, rút lên phía bắc giữ chòi canh. Ai định đi qua lối F3 thì nhớ mang theo xà beng hoặc rìu, tay không đừng tốn công ra đó.",
                signed = "Kiểm lâm Vằn"
            },
            ["forest_lake_stilt"] = new LoreText
            {
                kind = "giấy nhắn", title = "Giấy nhắn Nhà Sàn",
                body = "Hôm qua bác Vằn kiểm lâm có ghé qua đây lấy ít đồ rồi đi ngay. Bác bảo đám lính của Thợ Săn Chột đang sục quanh Hồ Nước Lặng, ở lại nhà sàn không yên đâu.\n\nBác dặn nếu chạm mặt tuần tra thì cứ đi ngồi vào bụi rậm, bụi cây che được mình. Tôi nghe lời bác, dọn đi khỏi đây luôn.",
                signed = "Bà Tam, chủ nhà sàn"
            },
            ["forest_watchtower"] = new LoreText
            {
                kind = "nhật ký chòi", title = "Nhật ký Chòi Đồi Trung Tâm",
                body = "Đứng trên chòi nhìn rõ cả mái Xưởng Cưa Hoang. Lão Chột vẫn ngồi lì trong đó với khẩu súng máy, chẳng tự ra mặt mà toàn sai lính đi lùng.\n\nTôi không cần ống nhòm cũng biết chúng ở đâu: cứ thấy đàn quạ bay lên là có người chạy gần đó. Lát nữa tôi sẽ cắt qua đường đèo sang tháp viễn thông.",
                signed = "Kiểm lâm Vằn"
            },
            ["forest_pass_camp"] = new LoreText
            {
                kind = "sổ đổi ca", title = "Sổ đổi ca Trại Phỉ",
                body = "Ca trực yên ắng mãi mới nghe loảng xoảng một tiếng rồi im bặt. Mấy đứa mới cứ hay chủ quan: dây lon ở Trại Phỉ chỉ kêu một lần thôi, không chạy ra ngay là mất hút.\n\nRa tới nơi chẳng thấy bóng ai, chỉ thấy mấy cái lon nằm im trên lối sang tháp viễn thông. Lại là lão kiểm lâm lẻn qua rồi.",
                signed = "Mèo Xám, gác đèo"
            },
            ["forest_radio_tower"] = new LoreText
            {
                kind = "ghi chú", title = "Ghi chú chân Tháp Rỉ Sét",
                body = "Đã tới được chân tháp nhưng nghe tiếng lính của lão Chột kéo lên từ phía đèo nên chưa kịp làm xong. Ai đến sau nhớ bật tháp lên: bật được thì F4 có điện và có thêm tiếp tế.\n\nXưa tôi với lão Chột cùng dựng trạm này, giờ hắn chiếm Xưởng Cưa Hoang còn tôi phải vòng lại tháo bẫy của hắn.",
                signed = "Kiểm lâm Vằn"
            },
            ["forest_sawmill"] = new LoreText
            {
                kind = "tờ lệnh", title = "Lệnh của Thợ Săn Chột",
                body = "Ba cái bẫy kẹp quanh xưởng lại bị tháo gọn. Mấy đứa mới tưởng đặt xong là yên, bẫy kẹp gỡ được chứ có khóa chết đâu. Rừng này chỉ có lão Vằn quen tay kiểu đó.\n\nTao chột một mắt chứ không mù. Tụi bay kéo ra canh bờ suối, chặn lão lại. Mặt xưởng này để tao với khẩu súng máy giữ.",
                signed = "Thợ Săn Chột"
            },
            ["forest_stream_ford"] = new LoreText
            {
                kind = "trang sổ ướt", title = "Trang sổ nhét khe đá",
                body = "Lính của lão Chột đã đứng kín trên bờ, chĩa súng xuống khe. Đi trên cầu lúc này là lộ mình ngay. Tôi nhét lại trang sổ kiểm lâm ở bãi đá rồi men theo lòng suối: lội suối chậm nhưng khuất sau bờ đất.\n\nKhông biết có qua nổi khúc ngoặt phía trước không. Nếu thoát được, tôi sẽ quay lại tìm sổ.",
                signed = "Không ký tên"
            },
            ["forest_cellar_trader"] = new LoreText
            {
                kind = "bảng giá", title = "Luật quầy hầm ngầm",
                body = "Ba điều rõ ràng trước khi hỏi mua: chỉ nhận Túi Xu trong ba lô, tuyệt đối không ghi nợ, và đừng nổ súng trong quầy kẻo sập trần. À, hôm rồi ta có thấy một ông kiểm lâm già lặng lẽ đi qua lối cống ngầm này.",
                signed = "Ông Ba Mũ Trùm"
            },
            ["forest_cellar_log"] = new LoreText
            {
                kind = "sổ trực hầm", title = "Báo cáo rò khí kho ngầm",
                body = "Ống hóa chất bên hành lang phía đông vừa nứt toác, khí xanh xì ra mù mịt, đứng gần thôi đã muốn rớt phổi. Mấy chiếc Mặt Nạ Phòng Độc lại bị dời hết lên kho mặt đất từ sáng. Ai muốn băng qua thì nhớ lên lấy mặt nạ trước. Hết đoạn khí độc là phòng sạch, bên trong có nắp cống ngầm rút thẳng ra ngoài.",
                signed = "Lính kho ca đêm"
            },
            ["town_station"] = new LoreText
            {
                kind = "giấy nhắn", title = "Giấy nhắn trong phòng chờ",
                body = "Tôi bám vệt xe tải của lão Chột từ Rừng Cấm xuống tận đây. Xe không dừng ở ga mà chạy thẳng lên phía tây bắc, qua Trạm Gác rồi mất hút trong Chợ Ngầm.\n\nNhà nào có người bị đưa đi thì cửa bị quét dấu X đỏ. Hỏi khắp phố không ai dám nói. Tôi sẽ ghé Trường Học Cũ, cô giáo ở đó từng đếm từng chuyến xe.",
                signed = "Kiểm lâm Vằn"
            },
            ["town_school"] = new LoreText
            {
                kind = "trang vở", title = "Trang vở của cô giáo",
                body = "Mười một chuyến xe trong một tháng, chuyến nào cũng đi đêm. Bác kiểm lâm chép lại hết rồi hỏi về căn nhà có dấu X ở cuối Khu Nhà Ống.\n\nCăn đó khóa cửa sắt, rìu cũng không ăn thua. Chìa thì lính ở Trạm Gác phía bắc giữ, hay vứt trên bàn trực. Tôi đã can, bác vẫn đi.",
                signed = "Cô Mướp, lớp 1A"
            },
            ["town_power"] = new LoreText
            {
                kind = "sổ vận hành", title = "Sổ vận hành Nhà Máy Điện",
                body = "Cáp dự phòng đứt giữa gian tua-bin, nước đọng thành vũng. Điện giật theo nhịp: hết tia lửa mới được chạy qua. Chắc ăn thì vòng ra sau hai tổ máy, hoặc đi qua phòng điều khiển.\n\nCầu Dao Tổng cháy cầu chì, có ắc quy cũng tạm đóng được. Đóng xong là hết rò, và cổng chỗ Xe Tải tây bắc có điện trở lại.",
                signed = "Thợ điện Khoang"
            },
            ["town_redhouse"] = new LoreText
            {
                kind = "sổ tay", title = "Sổ tay kiểm lâm, trang cuối",
                body = "Đây không phải nhà ở. Họ đưa người tới đây, lấy máu, ghi số, rồi chở đi trước khi trời sáng. Trên mọi tờ giấy đều đóng một dấu: K-09.\n\nXe tải chở họ xuống một cửa hầm bên dưới Chợ Ngầm. Tôi chưa mở được, nhưng tôi biết ai giữ chìa. Nếu cậu đọc được trang này thì tôi đã xuống dưới đó rồi.",
                signed = "Kiểm lâm Vằn"
            },
            ["k09_market"] = new LoreText
            {
                kind = "giấy nợ", title = "Giấy nợ kẹp sau quầy tiền",
                body = "Phòng thép góc đông bắc là chỗ người ta thuê, cấm hỏi. Đêm nào xe về là nắp hầm trong đó lại mở.\n\nChìa chỉ có một chiếc, Đại Tá Sắt giữ bên mình ở Nhà Máy Điện. Đừng mang rìu tới, cửa đó dày hơn cả két của tôi.",
                signed = "Chủ quầy đổi tiền"
            },
            ["k09_watch"] = new LoreText
            {
                kind = "lệnh trực", title = "Lệnh trực phòng camera",
                body = "Camera quét hết phòng rồi quay lại, ai đứng trong quầng sáng là còi hú. Còi hú thì cả tổ phải chạy tới.\n\nHàng rào thép và mấy tủ máy che khuất được ống kính, nhớ dọn đi. Tuần trước có kẻ bắn vỡ camera mà không ai hay.",
                signed = "Tổ trưởng trực, K-09"
            },
            ["k09_ranger"] = new LoreText
            {
                kind = "mẩu giấy", title = "Mẩu giấy trước Cửa Áp Suất",
                body = "Họ dẫn từng nhóm qua cánh cửa này. Mỗi lần mở là một luồng gió lạnh và mùi thuốc sát trùng. Tôi nghe có tiếng mèo gọi ở bên trong.\n\nTôi đi theo nhóm cuối cùng trong đêm nay. Nếu cậu tới được đây thì quay về trước đã, qua cống G5 phía nam, và nhớ lấy chỗ này.",
                signed = "Kiểm lâm Vằn"
            },
        };

        public static IEnumerable<string> Ids => Texts.Keys;
        public static LoreText Get(string id) => id != null && Texts.TryGetValue(id, out LoreText t) ? t : new LoreText { kind = "mảnh giấy", title = "Mảnh giấy", body = "Mực đã nhòe hết.", signed = "" };
    }
}
