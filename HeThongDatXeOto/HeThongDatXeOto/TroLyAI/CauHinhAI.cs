using System.Collections.Generic;

namespace HeThongDatXeOto.TroLyAI
{
    public class MucFAQ
    {
        public string MaChuDe { get; set; }
        public string TieuDe { get; set; }
        public string[] TuKhoaChinh { get; set; }
        public string[] TuDongNghia { get; set; }
        public string NoiDungTraLoi { get; set; }
        public string[] GoiYTiepTheo { get; set; }
    }

    /// <summary>
    /// Lớp cấu hình tập trung duy nhất cho toàn bộ thông tin kinh doanh, giới hạn bảo mật
    /// và 11 nhóm câu hỏi thường gặp (FAQ) của Trợ lý AI DKD.
    /// Khi đổi địa chỉ, hotline hoặc tài khoản ngân hàng chỉ cần cập nhật tại đây.
    /// </summary>
    public static class CauHinhAI
    {
        // 1. Thông tin kinh doanh thực tế của hệ thống DKD
        public const string TenThuongHieu = "DKD";
        public const string DiaChiBaiXe = "254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng";
        public const string Hotline = "1900 6868";
        public const string SoDienThoaiHoTro = "0912 345 678";
        public const string EmailHoTro = "hotro@dkdcar.vn";
        public const string GioLamViec = "07:00 – 21:00 tất cả các ngày trong tuần (kể cả Thứ 7, Chủ nhật)";

        // 2. Thông tin thanh toán (đồng bộ 100% với trang KH/ThanhToan.aspx)
        public const string NganHangVietQR = "BIDV";
        public const string SoTaiKhoan = "5650539990";
        public const string ChuTaiKhoan = "LÊ TRẦN CÔNG ĐẠT";
        public const string HinhThucThanhToan = "Quét mã VietQR (BIDV), thẻ ngân hàng, ví điện tử (MoMo/ZaloPay) hoặc tiền mặt khi nhận xe";

        // 3. Chính sách thuê xe (đồng bộ với KH/ChinhSach.aspx và KH/LichSuThue.aspx)
        public const string GiayToCanMang = "CCCD gắn chip bản gốc còn hiệu lực + Giấy phép lái xe ô tô hạng B1/B2 trở lên khớp thông tin đăng ký";
        public const string ChinhSachTienCoc = "Không bắt buộc cọc tiền mặt với khách có CCCD gắn chip chính chủ; một số dòng xe hạng sang (Mercedes) cọc giữ chỗ 3.000.000đ và hoàn lại 100% khi trả xe";
        public const string ChinhSachHuyDon = "Miễn phí tự hủy ngay trong mục \"Đơn của tôi\" khi đơn đang ở trạng thái Chờ thanh toán. Đơn đã xác nhận vui lòng báo trước 12 giờ qua hotline để được hỗ trợ";
        public const string ChinhSachPhiTreGio = "Phụ thu 100.000đ/giờ nếu trả trễ sau giờ hẹn; trễ quá 4 giờ sẽ tính tròn thành 1 ngày thuê tiếp theo";

        // 4. Giới hạn bảo mật & chống spam (P1 #1)
        public const int DoDaiTinNhanToiDa = 300;
        public const double KhoangCachGuiToiThieuGiay = 1.5;
        public const int SoTinToiDaMoiPhut = 20;

        // 5. Danh sách 11 chủ đề FAQ mở rộng (P3 #11)
        public static readonly List<MucFAQ> DanhSachFAQ = new List<MucFAQ>
        {
            new MucFAQ
            {
                MaChuDe = "BAO_HIEM",
                TieuDe = "Bảo hiểm xe",
                TuKhoaChinh = new[] { "bao hiem", "bao hiem than vo", "tnds", "boi thuong" },
                TuDongNghia = new[] { "insurance", "va cham co sao khong", "den bu" },
                NoiDungTraLoi = "Chính sách bảo hiểm tại DKD:\n"
                              + "• 100% xe DKD đều có đầy đủ Bảo hiểm Trách nhiệm dân sự bắt buộc và Bảo hiểm vật chất (thân vỏ).\n"
                              + "• Khi phát sinh sự cố ngoài ý muốn, khách hàng được hỗ trợ xử lý theo quy định bảo hiểm (mức khấu trừ cơ bản 500.000đ/vụ theo quy tắc bảo hiểm).",
                GoiYTiepTheo = new[] { "Sự cố tai nạn xử lý sao?", "Thủ tục thuê xe", "Xe nào đang sẵn sàng?" }
            },
            new MucFAQ
            {
                MaChuDe = "NHIEN_LIEU",
                TieuDe = "Nhiên liệu xăng / điện",
                TuKhoaChinh = new[] { "nhien lieu", "xang", "do xang", "sac pin", "tien xang", "bao xang" },
                TuDongNghia = new[] { "fuel", "pin xe dien", "muc xang", "het xang" },
                NoiDungTraLoi = "Quy định nhiên liệu tại DKD:\n"
                              + "• Giá thuê chưa bao gồm xăng/điện tiêu thụ trong chuyến đi.\n"
                              + "• Khi giao xe, nhân viên ghi rõ vạch xăng (hoặc % pin với VinFast VF 8) trên biên bản; khi trả xe bạn chỉ cần trả lại đúng mức tương đương.",
                GoiYTiepTheo = new[] { "Có giới hạn số km không?", "Xe điện VinFast VF 8", "Phí trễ giờ bao nhiêu?" }
            },
            new MucFAQ
            {
                MaChuDe = "GIOI_HAN_KM",
                TieuDe = "Giới hạn số km",
                TuKhoaChinh = new[] { "gioi han km", "so km", "bao nhieu km", "vuot km", "phu thu km" },
                TuDongNghia = new[] { "quang duong", "mileage", "khong gioi han km", "di xa" },
                NoiDungTraLoi = "Quy định quãng đường di chuyển:\n"
                              + "• Định mức tiêu chuẩn: tối đa 300 km/ngày (tính cộng dồn cho toàn chuyến, VD thuê 3 ngày được 900 km).\n"
                              + "• Vượt định mức phụ thu nhẹ 3.000đ/km.",
                GoiYTiepTheo = new[] { "Khuyến mãi thuê dài ngày", "Nhiên liệu tính sao?", "Xe 7 chỗ đi đường dài" }
            },
            new MucFAQ
            {
                MaChuDe = "CO_TAI_XE",
                TieuDe = "Thuê xe có tài xế",
                TuKhoaChinh = new[] { "co tai xe", "thue tai xe", "kem tai xe", "lai xe ho", "khong tu lai" },
                TuDongNghia = new[] { "driver", "tai xe rieng", "co nguoi lai" },
                NoiDungTraLoi = "Dịch vụ thuê xe có tài xế:\n"
                              + "• Website DKD hiện tập trung đặt xe tự lái trực tuyến.\n"
                              + "• Nếu bạn cần thuê kèm tài xế riêng (đón sân bay, công tác, du lịch Đà Nẵng – Hội An – Huế), vui lòng gọi Hotline " + Hotline + " hoặc để lại SĐT để nhân viên sắp xếp tài xế kèm báo giá trọn gói.",
                GoiYTiepTheo = new[] { "Gặp nhân viên tư vấn", "Giao xe sân bay Đà Nẵng", "Bảng giá tất cả xe" }
            },
            new MucFAQ
            {
                MaChuDe = "GIAO_TAN_NOI",
                TieuDe = "Giao xe tận nơi & Sân bay Đà Nẵng",
                TuKhoaChinh = new[] { "giao tan noi", "giao xe tan noi", "giao san bay", "san bay da nang", "ship xe", "giao khach san" },
                TuDongNghia = new[] { "airport", "delivery", "giao nha", "nhan tai san bay" },
                NoiDungTraLoi = "Dịch vụ giao nhận xe tận nơi tại Đà Nẵng:\n"
                              + "• Nhận trực tiếp miễn phí tại bãi xe trung tâm: " + DiaChiBaiXe + " (chỉ cách Sân bay Đà Nẵng ~5 phút).\n"
                              + "• Hỗ trợ giao/nhận tận nơi tại Sân bay Đà Nẵng và khách sạn nội thành (phí giao nhận từ 80.000đ – 150.000đ tùy khoảng cách, miễn phí cho đơn từ 3 ngày trở lên).",
                GoiYTiepTheo = new[] { "Địa chỉ nhận xe ở đâu?", "Khuyến mãi thuê dài ngày", "Thủ tục thuê xe" }
            },
            new MucFAQ
            {
                MaChuDe = "DO_TUOI",
                TieuDe = "Độ tuổi tối thiểu thuê xe",
                TuKhoaChinh = new[] { "do tuoi", "bao nhieu tuoi", "du tuoi", "tuoi toi thieu", "sinh vien thue duoc khong" },
                TuDongNghia = new[] { "18 tuoi", "20 tuoi", "21 tuoi", "minimum age" },
                NoiDungTraLoi = "Điều kiện độ tuổi & kinh nghiệm lái:\n"
                              + "• Khách thuê xe tự lái cần từ đủ 21 tuổi trở lên, có CCCD hợp lệ và Giấy phép lái xe ô tô (B1/B2 trở lên) đã cấp tối thiểu 6–12 tháng.",
                GoiYTiepTheo = new[] { "Thủ tục thuê xe", "GPLX quốc tế có dùng được không?", "Xe dưới 1 triệu" }
            },
            new MucFAQ
            {
                MaChuDe = "GPLX_QUOC_TE",
                TieuDe = "Bằng lái quốc tế (IDP)",
                TuKhoaChinh = new[] { "bang lai quoc te", "gplx quoc te", "idp", "nguoi nuoc ngoai", "ho chieu", "passport" },
                TuDongNghia = new[] { "international license", "foreigner", "bang nuoc ngoai" },
                NoiDungTraLoi = "Quy định với khách sử dụng bằng lái quốc tế:\n"
                              + "• DKD chấp nhận Giấy phép lái xe quốc tế (IDP chuẩn Công ước Vienna 1968) kèm bản gốc GPLX quốc gia và Hộ chiếu còn hạn.\n"
                              + "• Vui lòng liên hệ trước qua Hotline " + Hotline + " để nhân viên chuẩn bị hợp đồng song ngữ.",
                GoiYTiepTheo = new[] { "Giao xe sân bay Đà Nẵng", "Gặp nhân viên tư vấn", "Bảng giá tất cả xe" }
            },
            new MucFAQ
            {
                MaChuDe = "KHUYEN_MAI",
                TieuDe = "Khuyến mãi & Thuê dài ngày",
                TuKhoaChinh = new[] { "khuyen mai", "giam gia", "uu dai", "voucher", "ma giam gia", "thue dai ngay", "thue theo thang", "thue theo tuan" },
                TuDongNghia = new[] { "discount", "promo", "chiet khau", "re hon" },
                NoiDungTraLoi = "Ưu đãi thuê xe dài ngày tại DKD:\n"
                              + "• Thuê từ 3 ngày trở lên: Miễn phí giao xe tại Sân bay & nội thành Đà Nẵng.\n"
                              + "• Thuê từ 7 ngày (1 tuần) trở lên: Giảm trực tiếp 10% tổng giá trị hợp đồng.\n"
                              + "• Thuê theo tháng / doanh nghiệp: Liên hệ Hotline " + Hotline + " để nhận báo giá riêng tốt nhất.",
                GoiYTiepTheo = new[] { "Xe 7 chỗ đi 7 ngày bao nhiêu?", "Xe dưới 1 triệu", "Gặp nhân viên tư vấn" }
            },
            new MucFAQ
            {
                MaChuDe = "SU_CO_TAI_NAN",
                TieuDe = "Xử lý sự cố & Tai nạn",
                TuKhoaChinh = new[] { "su co", "tai nan", "hong xe", "hu xe", "be lop", "no lop", "cuu ho", "va quet" },
                TuDongNghia = new[] { "accident", "breakdown", "chet may", "trầy xuoc", "tray xuoc" },
                NoiDungTraLoi = "Hướng dẫn khi gặp sự cố kỹ thuật hoặc va chạm:\n"
                              + "1. Giữ bình tĩnh, đảm bảo an toàn cho người trên xe và bật đèn cảnh báo.\n"
                              + "2. Gọi ngay Hotline cứu hộ 24/7 của DKD: " + Hotline + " (hoặc " + SoDienThoaiHoTro + ").\n"
                              + "3. Chụp ảnh hiện trường, không tự ý sửa chữa khi chưa trao đổi với DKD để đảm bảo quyền lợi bảo hiểm.",
                GoiYTiepTheo = new[] { "Bảo hiểm xe như thế nào?", "Gặp nhân viên tư vấn", "Địa chỉ nhận xe ở đâu?" }
            },
            new MucFAQ
            {
                MaChuDe = "HOAN_TIEN",
                TieuDe = "Chính sách hoàn tiền & hoàn cọc",
                TuKhoaChinh = new[] { "hoan tien", "hoan coc", "tra lai tien", "lay lai coc", "refund" },
                TuDongNghia = new[] { "huy co duoc hoan tien", "bao lau nhan lai tien" },
                NoiDungTraLoi = "Chính sách hoàn tiền & hoàn cọc tại DKD:\n"
                              + "• Tiền cọc (nếu có) được hoàn 100% ngay khi nghiệm thu trả xe không phát sinh vi phạm.\n"
                              + "• Đơn đã thanh toán chuyển khoản nhưng báo hủy trước 12 giờ nhận xe sẽ được hoàn tiền về tài khoản trong vòng 24 giờ làm việc.",
                GoiYTiepTheo = new[] { "Chính sách hủy đơn", "Phí trễ giờ bao nhiêu?", "Đơn của tôi" }
            },
            new MucFAQ
            {
                MaChuDe = "PHI_TRE_GIO",
                TieuDe = "Phí trả xe trễ giờ",
                TuKhoaChinh = new[] { "phi tre gio", "tra tre", "tre gio", "qua gio", "gia han", "muon tra muon" },
                TuDongNghia = new[] { "late fee", "phat tre", "them gio" },
                NoiDungTraLoi = "Quy định trả xe trễ giờ & gia hạn:\n"
                              + "• " + ChinhSachPhiTreGio + ".\n"
                              + "• Nếu cần gia hạn thêm thời gian, bạn vui lòng báo trước ít nhất 2 giờ qua Hotline " + Hotline + " để DKD kiểm tra lịch xe kế tiếp.",
                GoiYTiepTheo = new[] { "Chính sách hủy đơn", "Cách tính tiền thuê xe", "Gặp nhân viên tư vấn" }
            }
        };
    }
}
