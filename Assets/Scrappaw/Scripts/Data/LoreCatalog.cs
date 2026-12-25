using System.Collections.Generic;

namespace Scrappaw.Data
{
    public class LoreText
    {
        public string kind;   // after "Đọc"
        public string title, body, signed;
    }

    /// <summary>What the papers around the market say. Several tell where to look, none is needed to go on.</summary>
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
        };

        public static IEnumerable<string> Ids => Texts.Keys;
        public static LoreText Get(string id) => id != null && Texts.TryGetValue(id, out LoreText t) ? t : new LoreText { kind = "mảnh giấy", title = "Mảnh giấy", body = "Mực đã nhòe hết.", signed = "" };
    }
}
