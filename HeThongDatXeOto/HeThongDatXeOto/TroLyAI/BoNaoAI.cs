using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace HeThongDatXeOto.TroLyAI
{
    public class TheXeGoiY
    {
        public int maXe { get; set; }
        public string tenXe { get; set; }
        public string gia { get; set; }
        public string thongSo { get; set; }
        public string trangThai { get; set; }
        public bool sanSang { get; set; }
        public string ngayNhanIso { get; set; }
        public string ngayTraIso { get; set; }
    }

    public class PhanHoiAI
    {
        public string NoiDung { get; set; }
        public List<TheXeGoiY> TheXe { get; set; }
        public List<string> GoiY { get; set; }
        public bool ChuaTraLoiDuoc { get; set; }
        public bool HienFormGoiLai { get; set; }

        public PhanHoiAI()
        {
            TheXe = new List<TheXeGoiY>();
            GoiY = new List<string>();
        }
    }

    /// <summary>
    /// Bộ xử lý chatbot C# thuần nâng cấp đầy đủ P1-P2-P3:
    /// - Chấm điểm ý định (Intent Scoring) theo nhóm từ khóa/đồng nghĩa, hỗ trợ viết tắt & không dấu
    /// - Khớp tên xe thông minh loại bỏ từ nhiễu + so khớp gần đúng Levenshtein cho lỗi chính tả nhẹ
    /// - Hiểu giá tự nhiên (1tr5, 1 triệu rưỡi, 800k, ngân sách tổng), khoảng ngày (từ..đến, cuối tuần, thứ 7, tuần sau)
    /// - Kiểm tra lịch trống theo cả khoảng nhận-trả & gợi ý xe thay thế khi xe kín lịch
    /// - Nhớ ngữ cảnh đa lượt trong Session, hỏi lại từng thông tin thiếu, hiểu câu nối tiếp ("rẻ hơn", "xe đó 5 ngày")
    /// - 11 chủ đề FAQ đọc từ CauHinhAI, hỗ trợ gặp nhân viên/để lại SĐT và câu hỏi tiếng Anh cơ bản
    /// </summary>
    public class BoNaoAI
    {
        private readonly XuLy xuLy = new XuLy();

        // Từ nhiễu loại bỏ khi so khớp tên xe (P2 #6)
        private static readonly HashSet<string> TuNhieuTenXe = new HashSet<string>
        {
            "premium", "signature", "luxury", "plus", "sport", "hybrid", "titanium",
            "cross", "line", "gt", "rs", "at", "amg", "cao", "cap", "ban", "doi",
            "moi", "xe", "oto", "tu", "lai", "cho", "2.5q", "1.5g", "2.5", "1.5", "2.0"
        };

        private enum YDinh
        {
            KhongRo = 0,
            ChaoHoi,
            CamOnTamBiet,
            GapNhanVien,
            TiengAnh,
            TraCuuDon,
            HuongDanDatXe,
            HoTroTaiKhoan,
            DiaChiLienHe,
            ThuTucThanhToan,
            FAQMoRong,
            SoSanhXe,
            DanhGiaXe,
            XeThueNhieu,
            KiemTraLich,
            ReHonHoacDatHon,
            TrangThaiKhoXe,
            BangGiaTatCa,
            TimXeTheoTieuChi
        }

        public PhanHoiAI XuLyTinNhan(string tinNhanGoc, int? maNguoiDung, int? maXeDangXem, NguCanhChatAI nguCanh)
        {
            if (nguCanh == null) nguCanh = new NguCanhChatAI();
            if (maXeDangXem.HasValue && maXeDangXem.Value > 0)
            {
                nguCanh.MaXeDangBan = maXeDangXem.Value;
            }

            PhanHoiAI kq = new PhanHoiAI();
            if (string.IsNullOrWhiteSpace(tinNhanGoc))
            {
                kq.NoiDung = "Xin chào! Bạn cần DKD tư vấn mẫu xe, kiểm tra lịch trống hay báo giá thuê xe ạ?";
                kq.GoiY = GoiYMacDinh(nguCanh);
                return kq;
            }

            string chuanHoa = ChuanHoaVietTat(BoDauTiengViet(tinNhanGoc).ToLowerInvariant().Trim());
            DataTable dtXe = xuLy.LayDanhSachXeChoAI();
            List<DataRow> tatCaXe = dtXe.Rows.Cast<DataRow>().ToList();

            // 1. Trích xuất toàn bộ thực thể (xe, số chỗ/người, số ngày, khoảng ngày, khoảng giá, ngân sách tổng, mục đích)
            List<DataRow> xeNhacTen = TimXeThongMinh(tatCaXe, chuanHoa);
            int? soNguoiMoi;
            int? soChoMoi = TrichXuatSoChoHoacSoNguoi(chuanHoa, out soNguoiMoi);
            int? soNgayMoi = TrichXuatSoNgay(chuanHoa);
            DateTime? ngayBDMoi, ngayKTMoi;
            bool coNhacNgay = TrichXuatKhoangNgay(chuanHoa, soNgayMoi, out ngayBDMoi, out ngayKTMoi);

            if (coNhacNgay && !soNgayMoi.HasValue && ngayBDMoi.HasValue && ngayKTMoi.HasValue)
            {
                soNgayMoi = Math.Max(1, (int)Math.Ceiling((ngayKTMoi.Value - ngayBDMoi.Value).TotalDays));
            }

            decimal? giaTuMoi, giaDenMoi, nganSachTongMoi;
            TrichXuatGiaVaNganSach(chuanHoa, soNgayMoi ?? nguCanh.SoNgay, out giaTuMoi, out giaDenMoi, out nganSachTongMoi);
            string mucDichMoi = TrichXuatMucDich(chuanHoa);

            // Cập nhật ngữ cảnh Session
            if (soNguoiMoi.HasValue) nguCanh.SoNguoi = soNguoiMoi;
            if (soChoMoi.HasValue) nguCanh.SoCho = soChoMoi;
            if (soNgayMoi.HasValue) nguCanh.SoNgay = soNgayMoi;
            if (coNhacNgay && ngayBDMoi.HasValue && ngayKTMoi.HasValue)
            {
                nguCanh.NgayBatDau = ngayBDMoi;
                nguCanh.NgayKetThuc = ngayKTMoi;
            }
            if (giaTuMoi.HasValue || giaDenMoi.HasValue)
            {
                nguCanh.GiaTu = giaTuMoi;
                nguCanh.GiaDen = giaDenMoi;
                nguCanh.NganSachTong = nganSachTongMoi;
            }
            if (!string.IsNullOrEmpty(mucDichMoi)) nguCanh.MucDich = mucDichMoi;
            if (xeNhacTen.Count == 1) nguCanh.MaXeDangBan = Convert.ToInt32(xeNhacTen[0]["maXe"]);

            // 2. Nếu chatbot vừa hỏi bổ sung thông tin (mỗi lần 1 câu) và khách trả lời ngắn gọn (VD: "6 người", "3 ngày")
            if (!string.IsNullOrEmpty(nguCanh.DangHoiBoSung))
            {
                if (nguCanh.DangHoiBoSung == "SO_NGUOI" && (soChoMoi.HasValue || soNguoiMoi.HasValue))
                {
                    nguCanh.DangHoiBoSung = "";
                    if (!nguCanh.SoNgay.HasValue && !nguCanh.NgayBatDau.HasValue)
                    {
                        nguCanh.DangHoiBoSung = "SO_NGAY";
                        kq.NoiDung = string.Format("Tôi đã ghi nhận nhu cầu {0}{1}. Bạn dự định thuê mấy ngày (hoặc từ ngày nào đến ngày nào) để tôi kiểm tra lịch trống và tính tổng chi phí luôn nhé?",
                            nguCanh.SoNguoi.HasValue ? nguCanh.SoNguoi.Value + " người" : nguCanh.SoCho + " chỗ",
                            string.IsNullOrEmpty(nguCanh.MucDich) ? "" : " đi " + nguCanh.MucDich);
                        kq.GoiY = new List<string> { "Thuê 2 ngày cuối tuần này", "Thuê 3 ngày", "Từ ngày mai 2 ngày", "Xem luôn xe phù hợp" };
                        return kq;
                    }
                    return TraLoiTimXeTongHop(tatCaXe, nguCanh, nganSachTongMoi);
                }

                if (nguCanh.DangHoiBoSung == "SO_NGAY" && (soNgayMoi.HasValue || coNhacNgay))
                {
                    nguCanh.DangHoiBoSung = "";
                    return TraLoiTimXeTongHop(tatCaXe, nguCanh, nganSachTongMoi);
                }

                // Nếu khách đổi sang hỏi chủ đề khác thì hủy trạng thái chờ hỏi bổ sung
                nguCanh.DangHoiBoSung = "";
            }

            // 3. Chấm điểm ý định theo nhóm từ khóa + từ đồng nghĩa + ngữ cảnh (P2 #5)
            MucFAQ faqKhop;
            YDinh yDinh = XacDinhYDinh(chuanHoa, xeNhacTen, soChoMoi, soNgayMoi, coNhacNgay, giaTuMoi, giaDenMoi, mucDichMoi, nguCanh, out faqKhop);

            switch (yDinh)
            {
                case YDinh.TiengAnh:
                    return TraLoiTiengAnh(chuanHoa, tatCaXe, nguCanh);

                case YDinh.GapNhanVien:
                    kq.NoiDung = string.Format("Bạn có thể gọi trực tiếp Hotline {0} (hoặc {1}) để gặp tư vấn viên DKD ngay, hoặc để lại số điện thoại bên dưới để nhân viên gọi lại trong vài phút nhé!",
                        CauHinhAI.Hotline, CauHinhAI.SoDienThoaiHoTro);
                    kq.HienFormGoiLai = true;
                    kq.ChuaTraLoiDuoc = true;
                    kq.GoiY = new List<string> { "Địa chỉ nhận xe ở đâu?", "Bảng giá tất cả xe", "Thủ tục thuê xe" };
                    return kq;

                case YDinh.ChaoHoi:
                    kq.NoiDung = "Chào bạn đến với " + CauHinhAI.TenThuongHieu + "! Tôi có thể hỗ trợ bạn:\n"
                               + "• Tìm xe theo số người, hãng xe, mức giá hoặc ngân sách tổng (VD: \"Có 3 triệu thuê 2 ngày\")\n"
                               + "• So sánh 2 dòng xe & xem đánh giá thực tế từ khách thuê\n"
                               + "• Kiểm tra lịch trống theo khoảng ngày (VD: \"từ 20/12 đến 25/12\", \"cuối tuần này\")\n"
                               + "• Tra cứu \"Đơn của tôi\" và giải đáp đầy đủ thủ tục, bảo hiểm, giao xe sân bay.";
                    kq.GoiY = GoiYMacDinh(nguCanh);
                    return kq;

                case YDinh.CamOnTamBiet:
                    kq.NoiDung = ChuaTuKhoa(chuanHoa, "tam biet", "bye", "hen gap lai")
                        ? "Chào tạm biệt bạn! Chúc bạn có những chuyến đi an toàn và thoải mái cùng DKD Đà Nẵng."
                        : "Rất vui được hỗ trợ bạn! Nếu cần kiểm tra thêm xe hoặc đặt lịch, cứ nhắn cho Trợ lý DKD bất cứ lúc nào nhé.";
                    kq.GoiY = new List<string> { "Xe nào đang sẵn sàng?", "Xe được thuê nhiều nhất", "Đơn của tôi" };
                    return kq;

                case YDinh.TraCuuDon:
                    return TraLoiDonCuaKhach(maNguoiDung);

                case YDinh.HuongDanDatXe:
                    kq.NoiDung = "Cách đặt xe trực tuyến tại DKD rất nhanh gọn:\n"
                               + "1. Chọn xe trên Trang chủ → bấm \"Xem chi tiết\" → nhấn \"Đặt xe ngay\".\n"
                               + "2. Chọn ngày giờ nhận/trả (hệ thống tự tính số ngày và tổng tiền).\n"
                               + "3. Thanh toán qua " + CauHinhAI.HinhThucThanhToan + ".";
                    kq.GoiY = new List<string> { "Thủ tục cần giấy tờ gì?", "Xe nào đang sẵn sàng?", "Địa chỉ nhận xe ở đâu?" };
                    return kq;

                case YDinh.HoTroTaiKhoan:
                    kq.NoiDung = "Hỗ trợ tài khoản khách hàng DKD:\n"
                               + "• Đổi mật khẩu / cập nhật CCCD, bằng lái: Bấm tên tài khoản ở góc trên phải để vào \"Hồ sơ cá nhân\".\n"
                               + "• Tài khoản bị khóa: Gọi Hotline " + CauHinhAI.Hotline + " hoặc đến " + CauHinhAI.DiaChiBaiXe + " để xác minh mở khóa.";
                    kq.GoiY = new List<string> { "Gặp nhân viên tư vấn", "Địa chỉ nhận xe ở đâu?", "Xe nào đang sẵn sàng?" };
                    return kq;

                case YDinh.DiaChiLienHe:
                    kq.NoiDung = "Thông tin liên hệ & điểm giao nhận xe " + CauHinhAI.TenThuongHieu + ":\n"
                               + "• Địa chỉ: " + CauHinhAI.DiaChiBaiXe + "\n"
                               + "• Giờ làm việc: " + CauHinhAI.GioLamViec + "\n"
                               + "• Hotline: " + CauHinhAI.Hotline + " (" + CauHinhAI.SoDienThoaiHoTro + ") • Email: " + CauHinhAI.EmailHoTro;
                    kq.GoiY = new List<string> { "Giao xe sân bay Đà Nẵng", "Thủ tục thuê xe", "Bảng giá tất cả xe" };
                    return kq;

                case YDinh.ThuTucThanhToan:
                    kq.NoiDung = "Thủ tục, thanh toán & chính sách cơ bản tại " + CauHinhAI.TenThuongHieu + ":\n"
                               + "• Giấy tờ: " + CauHinhAI.GiayToCanMang + ".\n"
                               + "• Tiền cọc: " + CauHinhAI.ChinhSachTienCoc + ".\n"
                               + "• Thanh toán: " + CauHinhAI.HinhThucThanhToan + ".\n"
                               + "• Hủy đơn: " + CauHinhAI.ChinhSachHuyDon + ".";
                    kq.GoiY = new List<string> { "Phí trễ giờ bao nhiêu?", "Bảo hiểm xe như thế nào?", "Chính sách hoàn tiền" };
                    return kq;

                case YDinh.FAQMoRong:
                    kq.NoiDung = faqKhop.NoiDungTraLoi;
                    kq.GoiY = faqKhop.GoiYTiepTheo.ToList();
                    if (faqKhop.MaChuDe == "CO_TAI_XE" || faqKhop.MaChuDe == "SU_CO_TAI_NAN")
                    {
                        kq.HienFormGoiLai = true;
                    }
                    return kq;

                case YDinh.SoSanhXe:
                    return TraLoiSoSanhXe(tatCaXe, xeNhacTen, nguCanh);

                case YDinh.DanhGiaXe:
                    return TraLoiDanhGia(tatCaXe, xeNhacTen, nguCanh);

                case YDinh.XeThueNhieu:
                    List<DataRow> topThue = tatCaXe
                        .OrderByDescending(r => Convert.ToInt32(r["soLuotThue"]))
                        .ThenByDescending(r => Convert.ToDouble(r["diemTB"]))
                        .Take(3).ToList();
                    return TraLoiTopXe(topThue, "Top xe được khách hàng thuê nhiều nhất tại DKD:", false, nguCanh);

                case YDinh.KiemTraLich:
                    return TraLoiKiemTraLichKhoang(tatCaXe, xeNhacTen, nguCanh);

                case YDinh.ReHonHoacDatHon:
                    bool timReHon = ChuaTuKhoa(chuanHoa, "re hon", "thap hon", "tiet kiem hon", "it tien hon");
                    return TraLoiXeReHoacDatHon(tatCaXe, timReHon, nguCanh);

                case YDinh.TrangThaiKhoXe:
                    return TraLoiTheoTrangThaiKho(tatCaXe, chuanHoa, nguCanh);

                case YDinh.BangGiaTatCa:
                    return TraLoiBangGiaTongHop(tatCaXe, nguCanh);

                case YDinh.TimXeTheoTieuChi:
                    // Nếu khách chỉ nêu mục đích chung ("thuê xe đi Huế") mà thiếu cả số người & số ngày -> hỏi lại 1 câu
                    if (xeNhacTen.Count == 0 && !nguCanh.SoCho.HasValue && !nguCanh.GiaDen.HasValue && !nguCanh.GiaTu.HasValue
                        && !string.IsNullOrEmpty(mucDichMoi) && !ChuaTuKhoa(chuanHoa, "xem luon", "tat ca", "re nhat", "xe dien", "sang trong"))
                    {
                        nguCanh.DangHoiBoSung = "SO_NGUOI";
                        kq.NoiDung = string.Format("Chuyến đi {0} rất tuyệt! Để tôi lọc đúng xe phù hợp nhất, bạn cho biết đoàn mình đi mấy người (hoặc muốn xe 5 chỗ / 7 chỗ) ạ?", mucDichMoi);
                        kq.GoiY = new List<string> { "Đi 4 người", "Đi 6 người", "Xe 5 chỗ", "Xe 7 chỗ" };
                        return kq;
                    }

                    if (xeNhacTen.Count == 1)
                    {
                        return TraLoiChiTietMotXe(xeNhacTen[0], nguCanh);
                    }
                    if (xeNhacTen.Count > 1)
                    {
                        return TraLoiDanhSachXe(xeNhacTen, nguCanh, "Các mẫu xe phù hợp tại DKD:");
                    }
                    return TraLoiTimXeTongHop(tatCaXe, nguCanh, nganSachTongMoi);

                default:
                    // P3 #13: Câu AI không hiểu -> đánh dấu chuaTraLoiDuoc = true + hiện hotline & form để lại SĐT
                    kq.ChuaTraLoiDuoc = true;
                    kq.HienFormGoiLai = true;
                    kq.NoiDung = string.Format(
                        "Xin lỗi, tôi chưa hiểu rõ yêu cầu này của bạn. Bạn có thể gọi Hotline {0} hoặc để lại số điện thoại bên dưới để nhân viên DKD hỗ trợ trực tiếp nhé!\n"
                        + "Hoặc thử hỏi tôi về: bảng giá xe, so sánh 2 xe, lịch trống cuối tuần này, thủ tục/bảo hiểm.",
                        CauHinhAI.Hotline);
                    kq.GoiY = GoiYMacDinh(nguCanh);
                    return kq;
            }
        }

        // =====================================================================
        // BỘ CHẤM ĐIỂM Ý ĐỊNH (INTENT SCORING - P2 #5)
        // =====================================================================

        private YDinh XacDinhYDinh(
            string text,
            List<DataRow> xeNhacTen,
            int? soChoMoi,
            int? soNgayMoi,
            bool coNhacNgay,
            decimal? giaTuMoi,
            decimal? giaDenMoi,
            string mucDichMoi,
            NguCanhChatAI nguCanh,
            out MucFAQ faqKhop)
        {
            faqKhop = null;

            // Phát hiện câu tiếng Anh cơ bản (P3 #14)
            if (LaCauTiengAnh(text))
            {
                return YDinh.TiengAnh;
            }

            Dictionary<YDinh, int> diem = new Dictionary<YDinh, int>();

            CongDiem(diem, YDinh.GapNhanVien, text,
                new[] { "gap nhan vien", "tu van vien", "goi lai cho toi", "nguoi that", "lien he truc tiep", "ho tro truc tiep" },
                new[] { "cho toi gap", "noi chuyen voi nhan vien", "tong dai vien" });

            CongDiem(diem, YDinh.TraCuuDon, text,
                new[] { "don cua toi", "don hang cua toi", "don dat xe cua toi", "lich su thue", "kiem tra don", "trang thai don" },
                new[] { "don chua thanh toan", "xem don dat" });

            CongDiem(diem, YDinh.HuongDanDatXe, text,
                new[] { "cach dat xe", "huong dan dat", "lam sao dat", "dat xe nhu the nao" },
                new[] { "quy trinh dat xe", "cac buoc dat xe" });

            CongDiem(diem, YDinh.HoTroTaiKhoan, text,
                new[] { "bi khoa", "mo khoa", "quen mat khau", "doi mat khau", "ho so ca nhan" },
                new[] { "sua thong tin tai khoan", "khong dang nhap duoc" });

            CongDiem(diem, YDinh.DiaChiLienHe, text,
                new[] { "dia chi", "o dau", "nhan xe o dau", "ban do", "bai xe", "gio lam viec", "mo cua", "hotline", "lien he" },
                new[] { "so dien thoai", "email", "van phong" });

            CongDiem(diem, YDinh.ThuTucThanhToan, text,
                new[] { "thu tuc", "giay to", "cccd", "bang lai", "chinh sach", "huy don", "thanh toan", "vietqr", "chuyen khoan", "tien mat", "tien coc", "dat coc" },
                new[] { "bidv", "mb bank", "can mang gi", "cach tinh tien" });

            CongDiem(diem, YDinh.SoSanhXe, text,
                new[] { "so sanh", "khac nhau", "nen chon xe nao", "tot hon" },
                new[] { " hay ", " voi ", " vs " });
            if (xeNhacTen.Count >= 2 && diem.ContainsKey(YDinh.SoSanhXe)) diem[YDinh.SoSanhXe] += 4;
            if (ChuaTuKhoa(text, "so sanh 2 xe", "so sanh hai xe") && nguCanh.DanhSachMaXeVuaGoiY.Count >= 2)
            {
                diem[YDinh.SoSanhXe] = 9;
            }

            CongDiem(diem, YDinh.DanhGiaXe, text,
                new[] { "danh gia", "review", "nhan xet", "may sao", "diem danh gia" },
                new[] { "tot nhat", "chat luong xe", "co tot khong" });

            CongDiem(diem, YDinh.XeThueNhieu, text,
                new[] { "thue nhieu nhat", "xe hot", "pho bien nhat", "ban chay", "ua chuong" },
                new[] { "nhieu nguoi thue", "noi bat nhat" });

            CongDiem(diem, YDinh.KiemTraLich, text,
                new[] { "con trong", "trong lich", "ranh khong", "dat duoc khong", "co trong khong", "kiem tra lich" },
                new[] { "con xe ngay", "lich trong" });
            if (coNhacNgay)
            {
                diem[YDinh.KiemTraLich] = (diem.ContainsKey(YDinh.KiemTraLich) ? diem[YDinh.KiemTraLich] : 0) + (xeNhacTen.Count > 0 || nguCanh.MaXeDangBan.HasValue ? 4 : 3);
            }

            CongDiem(diem, YDinh.ReHonHoacDatHon, text,
                new[] { "re hon", "thap hon", "tiet kiem hon", "dat hon", "sang hon", "xin hon" },
                new[] { "con xe nao re", "gia mem hon" });

            CongDiem(diem, YDinh.TrangThaiKhoXe, text,
                new[] { "bao tri", "dang thue", "dang duoc thue", "san sang", "co san" },
                new[] { "xe nao dang trong", "con xe nao trong" });

            CongDiem(diem, YDinh.BangGiaTatCa, text,
                new[] { "bang gia", "tat ca xe", "bao nhieu xe", "danh sach xe", "co nhung xe nao" },
                new[] { "xem tat ca", "liet ke xe" });

            // Chấm điểm 11 nhóm FAQ mở rộng trong CauHinhAI (P3 #11)
            int maxDiemFaq = 0;
            foreach (MucFAQ faq in CauHinhAI.DanhSachFAQ)
            {
                int d = 0;
                foreach (string tk in faq.TuKhoaChinh) if (text.Contains(tk)) d += 4;
                foreach (string dn in faq.TuDongNghia) if (text.Contains(dn)) d += 2;
                if (d > maxDiemFaq)
                {
                    maxDiemFaq = d;
                    faqKhop = faq;
                }
            }
            if (maxDiemFaq > 0) diem[YDinh.FAQMoRong] = maxDiemFaq;

            // Tín hiệu tìm xe / báo giá / ngữ cảnh xe cụ thể
            int diemTimXe = 0;
            if (xeNhacTen.Count > 0) diemTimXe += 4;
            if (soChoMoi.HasValue) diemTimXe += 3;
            if (giaTuMoi.HasValue || giaDenMoi.HasValue) diemTimXe += 3;
            if (soNgayMoi.HasValue) diemTimXe += 2;
            if (!string.IsNullOrEmpty(mucDichMoi)) diemTimXe += 3;
            if (ChuaTuKhoa(text, "bao nhieu", "gia", "thue xe", "goi y", "tu van", "xe nao", "re nhat", "dat nhat", "xe dien", "xe nay", "xe do")) diemTimXe += 2;
            if (diemTimXe > 0) diem[YDinh.TimXeTheoTieuChi] = diemTimXe;

            // Chào hỏi / cảm ơn chỉ ưu tiên khi không có ý định nghiệp vụ rõ ràng
            if (Regex.IsMatch(text, @"^(xin chao|chao|hello|hi|alo|hey)\b") && text.Length <= 35)
                diem[YDinh.ChaoHoi] = 5;
            if (ChuaTuKhoa(text, "cam on", "thank", "tam biet", "bye", "hen gap lai"))
                diem[YDinh.CamOnTamBiet] = 4;

            if (diem.Count == 0) return YDinh.KhongRo;

            // Chọn ý định điểm cao nhất; nếu hòa điểm thì theo thứ tự ưu tiên rõ ràng
            YDinh[] thuTuUuTien =
            {
                YDinh.GapNhanVien, YDinh.TraCuuDon, YDinh.FAQMoRong, YDinh.SoSanhXe,
                YDinh.KiemTraLich, YDinh.DanhGiaXe, YDinh.ReHonHoacDatHon, YDinh.XeThueNhieu,
                YDinh.HuongDanDatXe, YDinh.HoTroTaiKhoan, YDinh.DiaChiLienHe, YDinh.ThuTucThanhToan,
                YDinh.BangGiaTatCa, YDinh.TrangThaiKhoXe, YDinh.TimXeTheoTieuChi,
                YDinh.ChaoHoi, YDinh.CamOnTamBiet
            };

            YDinh totNhat = YDinh.KhongRo;
            int diemCaoNhat = 0;
            foreach (YDinh yd in thuTuUuTien)
            {
                int d;
                if (diem.TryGetValue(yd, out d) && d > diemCaoNhat)
                {
                    diemCaoNhat = d;
                    totNhat = yd;
                }
            }

            return diemCaoNhat >= 2 ? totNhat : YDinh.KhongRo;
        }

        private void CongDiem(Dictionary<YDinh, int> bang, YDinh yDinh, string text, string[] chinh, string[] dongNghia)
        {
            int d = 0;
            foreach (string tk in chinh) if (text.Contains(tk)) d += 3;
            foreach (string dn in dongNghia) if (text.Contains(dn)) d += 2;
            if (d > 0)
            {
                bang[yDinh] = (bang.ContainsKey(yDinh) ? bang[yDinh] : 0) + d;
            }
        }

        // =====================================================================
        // CÁC HÀM TRẢ LỜI NGHIỆP VỤ CHI TIẾT
        // =====================================================================

        private PhanHoiAI TraLoiTimXeTongHop(List<DataRow> tatCaXe, NguCanhChatAI nguCanh, decimal? nganSachTongMoi)
        {
            PhanHoiAI kq = new PhanHoiAI();
            StringBuilder ghiChu = new StringBuilder();

            // Kiểm tra trường hợp số người > 7 (8–9 người, 16 chỗ - P2 #7)
            if ((nguCanh.SoNguoi.HasValue && nguCanh.SoNguoi.Value >= 8) || (nguCanh.SoCho.HasValue && nguCanh.SoCho.Value >= 9))
            {
                List<DataRow> xe7Cho = tatCaXe.Where(r => r["soCho"] != DBNull.Value && Convert.ToInt32(r["soCho"]) >= 7).ToList();
                kq.NoiDung = string.Format(
                    "Hiện tại kho xe tự lái DKD có dòng xe lớn nhất là 7 chỗ (chưa có xe 9–16 chỗ). Với đoàn {0}, bạn có thể thuê 2 xe hoặc gọi Hotline {1} để được tư vấn xe hợp đồng lớn hơn. Dưới đây là các dòng 7 chỗ rộng nhất của DKD:",
                    nguCanh.SoNguoi.HasValue ? nguCanh.SoNguoi.Value + " người" : nguCanh.SoCho + " chỗ",
                    CauHinhAI.Hotline);
                kq.TheXe = ChuyenSangTheXe(xe7Cho.Take(3).ToList(), nguCanh);
                kq.HienFormGoiLai = true;
                kq.GoiY = new List<string> { "Gặp nhân viên tư vấn", "Thuê xe có tài xế", "Bảng giá tất cả xe" };
                return kq;
            }

            // Nếu đang có khoảng ngày thì lọc luôn xe rảnh trong khoảng ngày đó
            HashSet<int> xeBan = (nguCanh.NgayBatDau.HasValue && nguCanh.NgayKetThuc.HasValue)
                ? xuLy.LayTapMaXeBanTrongKhoang(nguCanh.NgayBatDau.Value, nguCanh.NgayKetThuc.Value)
                : new HashSet<int>();

            List<DataRow> ketQua = LocXeThongMinh(tatCaXe, nguCanh, xeBan, false);

            // P2 #7: Nếu lọc đúng số chỗ (VD 7 chỗ) ra 0, tự nới sang >= số chỗ
            if (ketQua.Count == 0 && nguCanh.SoCho.HasValue)
            {
                ketQua = LocXeThongMinh(tatCaXe, nguCanh, xeBan, true);
            }

            // Sắp xếp ưu tiên theo mục đích
            if (!string.IsNullOrEmpty(nguCanh.MucDich))
            {
                if (nguCanh.MucDich.Contains("sang") || nguCanh.MucDich.Contains("đối tác") || nguCanh.MucDich.Contains("xe hoa"))
                    ketQua = ketQua.OrderByDescending(r => Convert.ToDecimal(r["giaThue"])).ToList();
                else if (nguCanh.MucDich.Contains("xe điện"))
                    ketQua = ketQua.OrderByDescending(r => BoDauTiengViet(Convert.ToString(r["hangXe"])).ToLowerInvariant().Contains("vinfast")).ToList();
            }

            if (nganSachTongMoi.HasValue && nguCanh.SoNgay.HasValue && nguCanh.GiaDen.HasValue)
            {
                ghiChu.AppendFormat("Với ngân sách {0} cho {1} ngày (≈ tối đa {2}/ngày), ",
                    XuLy.DinhDangTien(nganSachTongMoi.Value), nguCanh.SoNgay.Value, XuLy.DinhDangTien(nguCanh.GiaDen.Value));
            }

            if (ketQua.Count > 0)
            {
                string tieuDe = ghiChu.Length > 0
                    ? ghiChu.ToString() + "DKD gợi ý các xe phù hợp:"
                    : "Gợi ý xe phù hợp tại DKD" + MoTaDieuKienLoc(nguCanh) + ":";
                return TraLoiDanhSachXe(ketQua, nguCanh, tieuDe);
            }

            // Không có xe khớp hoàn toàn -> gợi ý xe gần nhất còn sẵn sàng
            List<DataRow> thayThe = tatCaXe
                .Where(r => Convert.ToString(r["trangThai"]) != "BAO_TRI" && !xeBan.Contains(Convert.ToInt32(r["maXe"])))
                .OrderBy(r => nguCanh.GiaDen.HasValue ? Math.Abs(Convert.ToDecimal(r["giaThue"]) - nguCanh.GiaDen.Value) : Convert.ToDecimal(r["giaThue"]))
                .Take(3).ToList();

            kq.NoiDung = ghiChu.ToString() + "Hiện chưa có xe khớp 100% mọi điều kiện bạn chọn. Bạn tham khảo các mẫu gần tầm giá & đang trống dưới đây nhé:";
            kq.TheXe = ChuyenSangTheXe(thayThe, nguCanh);
            CapNhatXeVuaGoiY(nguCanh, thayThe);
            kq.GoiY = new List<string> { "Bảng giá tất cả xe", "Xe dưới 1 triệu", "Gặp nhân viên tư vấn" };
            return kq;
        }

        private PhanHoiAI TraLoiKiemTraLichKhoang(List<DataRow> tatCaXe, List<DataRow> xeNhacTen, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            DateTime bd = nguCanh.NgayBatDau ?? DateTime.Today.AddHours(8);
            DateTime kt = nguCanh.NgayKetThuc ?? bd.AddDays(nguCanh.SoNgay ?? 1);
            nguCanh.NgayBatDau = bd;
            nguCanh.NgayKetThuc = kt;
            int soNgay = Math.Max(1, (int)Math.Ceiling((kt - bd).TotalDays));

            List<DataRow> dsKiemTra = xeNhacTen;
            if (dsKiemTra.Count == 0 && nguCanh.MaXeDangBan.HasValue)
            {
                DataRow xeCu = tatCaXe.FirstOrDefault(r => Convert.ToInt32(r["maXe"]) == nguCanh.MaXeDangBan.Value);
                if (xeCu != null) dsKiemTra = new List<DataRow> { xeCu };
            }
            if (dsKiemTra.Count == 0)
            {
                dsKiemTra = LocXeThongMinh(tatCaXe, nguCanh, new HashSet<int>(), true).Take(4).ToList();
            }

            HashSet<int> tatCaXeBan = xuLy.LayTapMaXeBanTrongKhoang(bd, kt);
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("Kiểm tra lịch trống từ {0:dd/MM/yyyy HH:mm} đến {1:dd/MM/yyyy HH:mm} ({2} ngày):\n", bd, kt, soNgay);

            List<DataRow> xeTrong = new List<DataRow>();
            DataRow xeBiBanDauTien = null;

            foreach (DataRow r in dsKiemTra.Take(4))
            {
                int maXe = Convert.ToInt32(r["maXe"]);
                string tenXe = Convert.ToString(r["mauXe"]);
                string tt = Convert.ToString(r["trangThai"]);
                decimal gia = Convert.ToDecimal(r["giaThue"]);

                if (tt == "BAO_TRI")
                {
                    sb.AppendFormat("• {0}: Đang bảo trì, tạm ngưng nhận lịch.\n", tenXe);
                    if (xeBiBanDauTien == null) xeBiBanDauTien = r;
                }
                else if (tatCaXeBan.Contains(maXe))
                {
                    DataTable dtTrung = xuLy.LayLichDatXeTheoKhoang(maXe, bd, kt);
                    if (dtTrung.Rows.Count > 0)
                    {
                        DateTime lbd = Convert.ToDateTime(dtTrung.Rows[0]["ngayBatDau"]);
                        DateTime lkt = Convert.ToDateTime(dtTrung.Rows[0]["ngayKetThuc"]);
                        sb.AppendFormat("• {0}: Đã kín lịch ({1:dd/MM HH:mm} – {2:dd/MM HH:mm}).\n", tenXe, lbd, lkt);
                    }
                    else
                    {
                        sb.AppendFormat("• {0}: Đã kín lịch trong khoảng thời gian này.\n", tenXe);
                    }
                    if (xeBiBanDauTien == null) xeBiBanDauTien = r;
                }
                else
                {
                    sb.AppendFormat("• {0}: Còn trống! Giá {1}/ngày → {2} ngày ≈ {3}.\n",
                        tenXe, XuLy.DinhDangTien(gia), soNgay, XuLy.DinhDangTien(gia * soNgay));
                    xeTrong.Add(r);
                }
            }

            // P2 #8: Nếu xe khách hỏi đã kín lịch -> tự gợi ý xe thay thế còn trống cùng số chỗ / tầm giá
            if (xeTrong.Count == 0 && xeBiBanDauTien != null)
            {
                int? choGoc = xeBiBanDauTien["soCho"] == DBNull.Value ? (int?)null : Convert.ToInt32(xeBiBanDauTien["soCho"]);
                decimal giaGoc = Convert.ToDecimal(xeBiBanDauTien["giaThue"]);
                int maBiBan = Convert.ToInt32(xeBiBanDauTien["maXe"]);

                List<DataRow> xeThayThe = tatCaXe
                    .Where(r => Convert.ToInt32(r["maXe"]) != maBiBan
                             && Convert.ToString(r["trangThai"]) != "BAO_TRI"
                             && !tatCaXeBan.Contains(Convert.ToInt32(r["maXe"])))
                    .OrderByDescending(r => choGoc.HasValue && r["soCho"] != DBNull.Value && Convert.ToInt32(r["soCho"]) == choGoc.Value ? 1 : 0)
                    .ThenBy(r => Math.Abs(Convert.ToDecimal(r["giaThue"]) - giaGoc))
                    .Take(3).ToList();

                if (xeThayThe.Count > 0)
                {
                    sb.AppendLine("\nGợi ý xe thay thế còn trống cùng tầm giá / số chỗ trong khoảng ngày này:");
                    foreach (DataRow ttRow in xeThayThe)
                    {
                        decimal g = Convert.ToDecimal(ttRow["giaThue"]);
                        sb.AppendFormat("• {0} ({1} chỗ): {2}/ngày → {3} ngày ≈ {4}\n",
                            ttRow["mauXe"], ttRow["soCho"], XuLy.DinhDangTien(g), soNgay, XuLy.DinhDangTien(g * soNgay));
                    }
                    xeTrong = xeThayThe;
                }
            }

            kq.NoiDung = sb.ToString().TrimEnd();
            kq.TheXe = ChuyenSangTheXe(xeTrong.Take(3).ToList(), nguCanh);
            CapNhatXeVuaGoiY(nguCanh, xeTrong);
            kq.GoiY = new List<string> { "Còn xe nào rẻ hơn không?", "Thủ tục thuê xe", "Giao xe sân bay Đà Nẵng" };
            return kq;
        }

        private PhanHoiAI TraLoiXeReHoacDatHon(List<DataRow> tatCaXe, bool timReHon, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            decimal? giaMoc = null;
            string tenMoc = "";

            if (nguCanh.MaXeDangBan.HasValue)
            {
                DataRow r = tatCaXe.FirstOrDefault(x => Convert.ToInt32(x["maXe"]) == nguCanh.MaXeDangBan.Value);
                if (r != null)
                {
                    giaMoc = Convert.ToDecimal(r["giaThue"]);
                    tenMoc = Convert.ToString(r["mauXe"]);
                }
            }
            if (!giaMoc.HasValue && nguCanh.DanhSachMaXeVuaGoiY.Count > 0)
            {
                List<DataRow> dsCu = tatCaXe.Where(x => nguCanh.DanhSachMaXeVuaGoiY.Contains(Convert.ToInt32(x["maXe"]))).ToList();
                if (dsCu.Count > 0)
                {
                    DataRow moc = timReHon ? dsCu.OrderBy(x => Convert.ToDecimal(x["giaThue"])).First() : dsCu.OrderByDescending(x => Convert.ToDecimal(x["giaThue"])).First();
                    giaMoc = Convert.ToDecimal(moc["giaThue"]);
                    tenMoc = Convert.ToString(moc["mauXe"]);
                }
            }

            if (!giaMoc.HasValue)
            {
                List<DataRow> macDinh = timReHon
                    ? tatCaXe.OrderBy(r => Convert.ToDecimal(r["giaThue"])).Take(3).ToList()
                    : tatCaXe.OrderByDescending(r => Convert.ToDecimal(r["giaThue"])).Take(3).ToList();
                return TraLoiDanhSachXe(macDinh, nguCanh, timReHon ? "Các mẫu xe giá tiết kiệm nhất tại DKD:" : "Các dòng xe cao cấp nhất tại DKD:");
            }

            List<DataRow> dsLoc = tatCaXe
                .Where(r => timReHon ? Convert.ToDecimal(r["giaThue"]) < giaMoc.Value : Convert.ToDecimal(r["giaThue"]) > giaMoc.Value)
                .OrderBy(r => timReHon ? -Convert.ToDecimal(r["giaThue"]) : Convert.ToDecimal(r["giaThue"]))
                .ToList();

            if (dsLoc.Count == 0)
            {
                kq.NoiDung = string.Format("{0} ({1}/ngày) hiện đã là mẫu xe {2} trong kho DKD rồi ạ.",
                    tenMoc, XuLy.DinhDangTien(giaMoc.Value), timReHon ? "giá tốt nhất" : "cao cấp nhất");
                kq.GoiY = new List<string> { "Bảng giá tất cả xe", "Khuyến mãi thuê dài ngày", "Xe được thuê nhiều nhất" };
                return kq;
            }

            string tieuDe = string.Format("Các mẫu xe {0} {1} ({2}/ngày):",
                timReHon ? "rẻ hơn" : "cao cấp hơn", tenMoc, XuLy.DinhDangTien(giaMoc.Value));
            return TraLoiDanhSachXe(dsLoc.Take(3).ToList(), nguCanh, tieuDe);
        }

        private PhanHoiAI TraLoiChiTietMotXe(DataRow r, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            int maXe = Convert.ToInt32(r["maXe"]);
            string tenXe = Convert.ToString(r["mauXe"]);
            decimal gia = Convert.ToDecimal(r["giaThue"]);
            string cho = r["soCho"] == DBNull.Value ? "Tiêu chuẩn" : r["soCho"] + " chỗ";
            string tt = XuLy.TenTrangThaiXe(Convert.ToString(r["trangThai"]));
            double diem = Convert.ToDouble(r["diemTB"]);
            int soDG = Convert.ToInt32(r["soDanhGia"]);

            nguCanh.MaXeDangBan = maXe;
            nguCanh.DanhSachMaXeVuaGoiY = new List<int> { maXe };

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0} ({1} • Biển số {2}):\n", tenXe, cho, r["bienSoXe"]);
            sb.AppendFormat("• Giá thuê: {0}/ngày [{1}]\n", XuLy.DinhDangTien(gia), tt);
            if (nguCanh.SoNgay.HasValue && nguCanh.SoNgay.Value > 0)
            {
                sb.AppendFormat("• Ước tính {0} ngày: {1}\n", nguCanh.SoNgay.Value, XuLy.DinhDangTien(gia * nguCanh.SoNgay.Value));
            }
            if (soDG > 0) sb.AppendFormat("• Đánh giá: ★ {0:0.0}/5 ({1} nhận xét)\n", diem, soDG);
            if (!string.IsNullOrWhiteSpace(Convert.ToString(r["moTa"]))) sb.Append("• Mô tả: " + r["moTa"]);

            kq.NoiDung = sb.ToString().TrimEnd();
            kq.TheXe = ChuyenSangTheXe(new List<DataRow> { r }, nguCanh);
            kq.GoiY = new List<string>
            {
                "Xe này còn trống cuối tuần này không?",
                "Xe này thuê 3 ngày bao nhiêu?",
                "Còn xe nào rẻ hơn không?",
                "Đánh giá xe này"
            };
            return kq;
        }

        private PhanHoiAI TraLoiSoSanhXe(List<DataRow> tatCaXe, List<DataRow> xeNhacTen, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            List<DataRow> haiXe = xeNhacTen.Take(2).ToList();

            if (haiXe.Count < 2 && nguCanh.DanhSachMaXeVuaGoiY.Count >= 2)
            {
                haiXe = tatCaXe.Where(r => nguCanh.DanhSachMaXeVuaGoiY.Take(2).Contains(Convert.ToInt32(r["maXe"]))).Take(2).ToList();
            }

            if (haiXe.Count < 2)
            {
                kq.NoiDung = "Bạn vui lòng nêu tên 2 mẫu xe muốn so sánh nhé (VD: \"So sánh Toyota Camry và Mazda 3\" hoặc \"Everest hay SantaFe\").";
                kq.GoiY = new List<string> { "So sánh Camry và Mazda 3", "So sánh Everest và SantaFe", "Bảng giá tất cả xe" };
                return kq;
            }

            DataRow a = haiXe[0];
            DataRow b = haiXe[1];
            decimal giaA = Convert.ToDecimal(a["giaThue"]);
            decimal giaB = Convert.ToDecimal(b["giaThue"]);
            decimal chenh = Math.Abs(giaA - giaB);

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("So sánh chi tiết {0} và {1}:\n", a["mauXe"], b["mauXe"]);
            sb.AppendFormat("1. {0}: {1} chỗ • {2}/ngày • {3} (★{4:0.0})\n",
                a["mauXe"], a["soCho"], XuLy.DinhDangTien(giaA), XuLy.TenTrangThaiXe(Convert.ToString(a["trangThai"])), Convert.ToDouble(a["diemTB"]));
            sb.AppendFormat("2. {0}: {1} chỗ • {2}/ngày • {3} (★{4:0.0})\n",
                b["mauXe"], b["soCho"], XuLy.DinhDangTien(giaB), XuLy.TenTrangThaiXe(Convert.ToString(b["trangThai"])), Convert.ToDouble(b["diemTB"]));

            if (chenh > 0)
            {
                DataRow reHon = giaA < giaB ? a : b;
                sb.AppendFormat("→ {0} tiết kiệm hơn {1}/ngày", reHon["mauXe"], XuLy.DinhDangTien(chenh));
                if (nguCanh.SoNgay.HasValue)
                    sb.AppendFormat(" (chênh {0} cho {1} ngày)", XuLy.DinhDangTien(chenh * nguCanh.SoNgay.Value), nguCanh.SoNgay.Value);
                sb.AppendLine(".");
            }

            kq.NoiDung = sb.ToString().TrimEnd();
            kq.TheXe = ChuyenSangTheXe(haiXe, nguCanh);
            CapNhatXeVuaGoiY(nguCanh, haiXe);
            kq.GoiY = new List<string>
            {
                "Kiểm tra lịch trống cuối tuần này",
                "Còn xe nào rẻ hơn không?",
                "Thủ tục thuê xe"
            };
            return kq;
        }

        private PhanHoiAI TraLoiDanhGia(List<DataRow> tatCaXe, List<DataRow> xeNhacTen, NguCanhChatAI nguCanh)
        {
            DataRow xeCanXem = xeNhacTen.Count == 1
                ? xeNhacTen[0]
                : (nguCanh.MaXeDangBan.HasValue ? tatCaXe.FirstOrDefault(r => Convert.ToInt32(r["maXe"]) == nguCanh.MaXeDangBan.Value) : null);

            if (xeCanXem != null)
            {
                PhanHoiAI kq = new PhanHoiAI();
                int maXe = Convert.ToInt32(xeCanXem["maXe"]);
                string tenXe = Convert.ToString(xeCanXem["mauXe"]);
                DataTable dtDG = xuLy.LayDanhGiaCuaXe(maXe);
                kq.TheXe = ChuyenSangTheXe(new List<DataRow> { xeCanXem }, nguCanh);

                if (dtDG.Rows.Count == 0)
                {
                    kq.NoiDung = string.Format("Xe {0} hiện chưa có nhận xét nào từ khách hàng.", tenXe);
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendFormat("Đánh giá về {0}: ★ {1:0.0}/5 ({2} nhận xét)\n", tenXe, Convert.ToDouble(xeCanXem["diemTB"]), dtDG.Rows.Count);
                    int dem = 0;
                    foreach (DataRow r in dtDG.Rows)
                    {
                        if (dem >= 2) break;
                        // Làm sạch mọi thẻ HTML từ bình luận DB trước khi đưa vào phản hồi (P1 #1)
                        string tenKH = LamSachVanBanDB(Convert.ToString(r["hoTen"]));
                        string bl = LamSachVanBanDB(Convert.ToString(r["binhLuan"]));
                        sb.AppendFormat("• {0} ({1}★): \"{2}\"\n", tenKH, r["soSao"], bl);
                        dem++;
                    }
                    kq.NoiDung = sb.ToString().TrimEnd();
                }

                kq.GoiY = new List<string> { "Xe này còn trống cuối tuần này không?", "Xe đánh giá cao nhất", "Còn xe nào rẻ hơn không?" };
                return kq;
            }

            List<DataRow> topSao = tatCaXe
                .Where(r => Convert.ToInt32(r["soDanhGia"]) > 0)
                .OrderByDescending(r => Convert.ToDouble(r["diemTB"]))
                .ThenByDescending(r => Convert.ToInt32(r["soDanhGia"]))
                .Take(3).ToList();
            return TraLoiTopXe(topSao, "Top xe được khách hàng đánh giá cao nhất tại DKD:", true, nguCanh);
        }

        private PhanHoiAI TraLoiTopXe(List<DataRow> dsXe, string tieuDe, bool theoSao, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(tieuDe);
            for (int i = 0; i < dsXe.Count; i++)
            {
                DataRow r = dsXe[i];
                string chiSo = theoSao
                    ? string.Format("★ {0:0.0}/5 ({1} đánh giá)", Convert.ToDouble(r["diemTB"]), r["soDanhGia"])
                    : string.Format("{0} lượt thuê", r["soLuotThue"]);
                sb.AppendFormat("{0}. {1}: {2}/ngày • {3}\n", i + 1, r["mauXe"], XuLy.DinhDangTien(r["giaThue"]), chiSo);
            }

            kq.NoiDung = sb.ToString().TrimEnd();
            kq.TheXe = ChuyenSangTheXe(dsXe, nguCanh);
            CapNhatXeVuaGoiY(nguCanh, dsXe);
            kq.GoiY = TaoGoiYTuDanhSachXe(dsXe);
            return kq;
        }

        private PhanHoiAI TraLoiTheoTrangThaiKho(List<DataRow> tatCaXe, string text, NguCanhChatAI nguCanh)
        {
            if (ChuaTuKhoa(text, "bao tri", "sua chua"))
            {
                List<DataRow> ds = tatCaXe.Where(r => Convert.ToString(r["trangThai"]) == "BAO_TRI").ToList();
                return TraLoiDanhSachXe(ds, nguCanh, "Các xe hiện đang bảo trì định kỳ:");
            }
            if (ChuaTuKhoa(text, "dang thue", "dang duoc thue"))
            {
                List<DataRow> ds = tatCaXe.Where(r => Convert.ToString(r["trangThai"]) == "DANG_THUE").ToList();
                return TraLoiDanhSachXe(ds, nguCanh, "Các xe hiện đang có khách thuê:");
            }
            List<DataRow> sanSang = tatCaXe.Where(r => Convert.ToString(r["trangThai"]) == "SAN_SANG").ToList();
            return TraLoiDanhSachXe(sanSang, nguCanh, "Các mẫu xe đang sẵn sàng giao ngay tại DKD:");
        }

        private PhanHoiAI TraLoiDanhSachXe(List<DataRow> dsXe, NguCanhChatAI nguCanh, string tieuDe)
        {
            PhanHoiAI kq = new PhanHoiAI();
            if (dsXe.Count == 0)
            {
                kq.NoiDung = "Hiện chưa có xe nào trong nhóm này.";
                kq.GoiY = GoiYMacDinh(nguCanh);
                return kq;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(tieuDe);
            int dem = 0;
            foreach (DataRow r in dsXe)
            {
                if (dem >= 5) break;
                decimal gia = Convert.ToDecimal(r["giaThue"]);
                string cho = r["soCho"] == DBNull.Value ? "" : " (" + r["soCho"] + " chỗ)";
                string tt = XuLy.TenTrangThaiXe(Convert.ToString(r["trangThai"]));
                if (nguCanh.SoNgay.HasValue && nguCanh.SoNgay.Value > 0)
                {
                    sb.AppendFormat("• {0}{1}: {2}/ngày → {3} ngày ≈ {4} [{5}]\n",
                        r["mauXe"], cho, XuLy.DinhDangTien(gia), nguCanh.SoNgay.Value, XuLy.DinhDangTien(gia * nguCanh.SoNgay.Value), tt);
                }
                else
                {
                    sb.AppendFormat("• {0}{1}: {2}/ngày [{3}]\n", r["mauXe"], cho, XuLy.DinhDangTien(gia), tt);
                }
                dem++;
            }
            if (dsXe.Count > 5) sb.AppendFormat("...và còn {0} mẫu xe khác trên Trang chủ.", dsXe.Count - 5);

            kq.NoiDung = sb.ToString().TrimEnd();
            kq.TheXe = ChuyenSangTheXe(dsXe.Take(3).ToList(), nguCanh);
            CapNhatXeVuaGoiY(nguCanh, dsXe);
            kq.GoiY = TaoGoiYTuDanhSachXe(dsXe);
            return kq;
        }

        private PhanHoiAI TraLoiBangGiaTongHop(List<DataRow> tatCaXe, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("Bảng giá toàn bộ {0} mẫu xe tại {1}:\n", tatCaXe.Count, CauHinhAI.TenThuongHieu);
            foreach (DataRow r in tatCaXe)
            {
                sb.AppendFormat("• {0} ({1} chỗ): {2}/ngày [{3}]\n",
                    r["mauXe"], r["soCho"], XuLy.DinhDangTien(r["giaThue"]), XuLy.TenTrangThaiXe(Convert.ToString(r["trangThai"])));
            }
            kq.NoiDung = sb.ToString().TrimEnd();
            List<DataRow> top3 = tatCaXe.Where(r => Convert.ToString(r["trangThai"]) == "SAN_SANG").Take(3).ToList();
            kq.TheXe = ChuyenSangTheXe(top3, nguCanh);
            CapNhatXeVuaGoiY(nguCanh, top3);
            kq.GoiY = new List<string> { "Xe dưới 1 triệu", "Xe 7 chỗ đi 3 ngày", "Khuyến mãi thuê dài ngày" };
            return kq;
        }

        private PhanHoiAI TraLoiDonCuaKhach(int? maNguoiDung)
        {
            PhanHoiAI kq = new PhanHoiAI();
            if (!maNguoiDung.HasValue || maNguoiDung.Value <= 0)
            {
                kq.NoiDung = "Bạn chưa đăng nhập nên tôi chưa thể xem đơn đặt xe cá nhân. Bạn hãy đăng nhập rồi mở mục \"Đơn của tôi\" hoặc hỏi lại tôi nhé!";
                kq.GoiY = new List<string> { "Cách đặt xe nhanh", "Thủ tục thuê xe", "Xe nào đang sẵn sàng?" };
                return kq;
            }

            DataTable dtDon = xuLy.LayLichSuThueCuaKhach(maNguoiDung.Value);
            if (dtDon.Rows.Count == 0)
            {
                kq.NoiDung = "Tài khoản của bạn hiện chưa có đơn đặt xe nào. Bạn muốn tìm xe 5 chỗ hay 7 chỗ để bắt đầu chuyến đi đầu tiên?";
                kq.GoiY = new List<string> { "Xe dưới 1 triệu", "Xe 7 chỗ", "Xe được thuê nhiều nhất" };
                return kq;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("Bạn có {0} đơn đặt xe. Các đơn gần nhất:\n", dtDon.Rows.Count);
            int dem = 0;
            foreach (DataRow r in dtDon.Rows)
            {
                if (dem >= 3) break;
                sb.AppendFormat("• {0} ({1:dd/MM} → {2:dd/MM}): {3} — [{4}]\n",
                    r["mauXe"], Convert.ToDateTime(r["ngayBatDau"]), Convert.ToDateTime(r["ngayKetThuc"]),
                    XuLy.DinhDangTien(r["tongTien"]), XuLy.TenTrangThaiDon(Convert.ToString(r["trangThai"])));
                dem++;
            }
            sb.Append("Vào mục \"Đơn của tôi\" trên thanh menu để thanh toán VietQR, hủy đơn chờ hoặc gửi đánh giá.");
            kq.NoiDung = sb.ToString();
            kq.GoiY = new List<string> { "Chính sách hủy đơn", "Chính sách hoàn tiền", "Phí trễ giờ bao nhiêu?" };
            return kq;
        }

        // P3 #14: Hỗ trợ cơ bản tiếng Anh
        private PhanHoiAI TraLoiTiengAnh(string text, List<DataRow> tatCaXe, NguCanhChatAI nguCanh)
        {
            PhanHoiAI kq = new PhanHoiAI();

            if (ChuaTuKhoa(text, "address", "location", "where", "airport", "open", "hours", "contact"))
            {
                kq.NoiDung = "DKD Car Rental Da Nang:\n"
                           + "• Pickup address: " + CauHinhAI.DiaChiBaiXe + " (~5 mins from Da Nang Airport).\n"
                           + "• Opening hours: 07:00 – 21:00 daily.\n"
                           + "• Hotline: " + CauHinhAI.Hotline + " • Email: " + CauHinhAI.EmailHoTro;
                kq.GoiY = new List<string> { "Available cars & prices", "International license (IDP)", "Book a 7-seater car" };
                return kq;
            }

            if (ChuaTuKhoa(text, "license", "idp", "requirement", "document", "deposit", "passport", "insurance"))
            {
                kq.NoiDung = "Requirements for renting a car at DKD:\n"
                           + "• Valid International Driving Permit (IDP 1968) + original home driver's license + Passport.\n"
                           + "• All cars include full insurance. Airport delivery is available.\n"
                           + "• Please call Hotline " + CauHinhAI.Hotline + " or leave your phone number for English support.";
                kq.HienFormGoiLai = true;
                kq.GoiY = new List<string> { "Available cars & prices", "Pickup location", "Book a 7-seater car" };
                return kq;
            }

            List<DataRow> ds = tatCaXe.Where(r => Convert.ToString(r["trangThai"]) == "SAN_SANG").ToList();
            if (text.Contains("7") || text.Contains("seven")) ds = ds.Where(r => r["soCho"] != DBNull.Value && Convert.ToInt32(r["soCho"]) >= 7).ToList();
            else if (text.Contains("5") || text.Contains("five")) ds = ds.Where(r => r["soCho"] != DBNull.Value && Convert.ToInt32(r["soCho"]) == 5).ToList();

            StringBuilder sb = new StringBuilder("Available cars at DKD Da Nang (daily rates):\n");
            foreach (DataRow r in ds.Take(4))
            {
                sb.AppendFormat("• {0} ({1} seats): {2}/day\n", r["mauXe"], r["soCho"], XuLy.DinhDangTien(r["giaThue"]));
            }
            sb.Append("Click \"Đặt ngay\" on any car card below or contact Hotline " + CauHinhAI.Hotline + ".");

            kq.NoiDung = sb.ToString();
            kq.TheXe = ChuyenSangTheXe(ds.Take(3).ToList(), nguCanh);
            kq.GoiY = new List<string> { "Pickup location", "Requirements & IDP license", "Book a 7-seater car" };
            return kq;
        }

        // =====================================================================
        // BỘ TRÍCH XUẤT THỰC THỂ & SO KHỚP THÔNG MINH (P2 #6, #7, #8)
        // =====================================================================

        /// <summary>
        /// Khớp tên xe thông minh: loại từ nhiễu, ưu tiên biển số -> cụm tên -> từ đặc trưng -> Levenshtein <= 1 -> hãng xe.
        /// </summary>
        private List<DataRow> TimXeThongMinh(List<DataRow> tatCaXe, string text)
        {
            List<string> tokens = TachTu(text);
            List<Tuple<DataRow, int>> ketQuaDiem = new List<Tuple<DataRow, int>>();

            foreach (DataRow r in tatCaXe)
            {
                int score = 0;
                string mauGoc = BoDauTiengViet(Convert.ToString(r["mauXe"])).ToLowerInvariant();
                string hang = BoDauTiengViet(Convert.ToString(r["hangXe"])).ToLowerInvariant();
                string bienSo = Convert.ToString(r["bienSoXe"]).ToLowerInvariant();

                if (!string.IsNullOrEmpty(bienSo) && text.Contains(bienSo))
                {
                    score = 100;
                }
                else
                {
                    List<string> tuXe = TachTu(mauGoc).Where(t => !TuNhieuTenXe.Contains(t) && t.Length >= 2).ToList();
                    string cumTenChinh = string.Join(" ", tuXe);

                    if (!string.IsNullOrEmpty(cumTenChinh) && text.Contains(cumTenChinh))
                    {
                        score = 85;
                    }
                    else
                    {
                        // Kiểm tra từ khóa đặc trưng tên dòng xe (bỏ tên hãng)
                        List<string> tuDongXe = tuXe.Where(t => !hang.Contains(t) && t.Length >= 3).ToList();
                        foreach (string td in tuDongXe)
                        {
                            if (tokens.Contains(td))
                            {
                                score = Math.Max(score, 65);
                            }
                            else if (td.Length >= 5)
                            {
                                // Sai chính tả nhẹ (Levenshtein <= 1, VD: camri -> camry, everet -> everest, xpender -> xpander)
                                foreach (string tok in tokens)
                                {
                                    if (tok.Length >= 4 && Math.Abs(tok.Length - td.Length) <= 1 && KhoangCachLevenshtein(tok, td) <= 1)
                                    {
                                        score = Math.Max(score, 50);
                                        break;
                                    }
                                }
                            }
                        }

                        // Các cách viết tắt phổ biến
                        if (score < 60)
                        {
                            if ((text.Contains("vf8") || text.Contains("vf 8")) && mauGoc.Contains("vf 8")) score = 65;
                            else if (text.Contains("mazda3") && mauGoc.Contains("mazda 3")) score = 65;
                            else if ((text.Contains("c300") || text.Contains("merc") || tokens.Contains("mer")) && hang.Contains("mercedes")) score = 60;
                        }

                        // Chỉ khớp hãng xe nếu chưa có khớp tên cụ thể hơn
                        if (score == 0 && !string.IsNullOrEmpty(hang))
                        {
                            string hangChinh = hang.Split('-')[0];
                            if (tokens.Contains(hangChinh) || (hangChinh.Length >= 5 && tokens.Any(tok => tok.Length >= 5 && KhoangCachLevenshtein(tok, hangChinh) <= 1)))
                            {
                                score = 30;
                            }
                        }
                    }
                }

                if (score > 0) ketQuaDiem.Add(Tuple.Create(r, score));
            }

            if (ketQuaDiem.Count == 0) return new List<DataRow>();

            // Nếu đã có khớp tên xe cụ thể (>= 50), chỉ giữ các khớp tên cụ thể (tránh hỏi "Toyota Camry" lôi cả "Toyota Vios"!)
            int maxScore = ketQuaDiem.Max(x => x.Item2);
            if (maxScore >= 50)
            {
                return ketQuaDiem.Where(x => x.Item2 >= 50).OrderByDescending(x => x.Item2).Select(x => x.Item1).ToList();
            }
            return ketQuaDiem.OrderByDescending(x => x.Item2).Select(x => x.Item1).ToList();
        }

        private List<DataRow> LocXeThongMinh(List<DataRow> tatCaXe, NguCanhChatAI nc, HashSet<int> xeBan, bool noiLongSoCho)
        {
            List<DataRow> kq = new List<DataRow>();
            foreach (DataRow r in tatCaXe)
            {
                int maXe = Convert.ToInt32(r["maXe"]);
                if (xeBan.Contains(maXe)) continue;
                if (nc.NgayBatDau.HasValue && Convert.ToString(r["trangThai"]) == "BAO_TRI") continue;

                if (nc.SoCho.HasValue)
                {
                    if (r["soCho"] == DBNull.Value) continue;
                    int cho = Convert.ToInt32(r["soCho"]);
                    if (noiLongSoCho ? (cho < nc.SoCho.Value) : (cho != nc.SoCho.Value)) continue;
                }

                decimal gia = Convert.ToDecimal(r["giaThue"]);
                if (nc.GiaTu.HasValue && gia < nc.GiaTu.Value) continue;
                if (nc.GiaDen.HasValue && gia > nc.GiaDen.Value) continue;

                if (!string.IsNullOrEmpty(nc.MucDich) && nc.MucDich.Contains("xe điện"))
                {
                    if (!BoDauTiengViet(Convert.ToString(r["hangXe"]) + " " + Convert.ToString(r["moTa"])).ToLowerInvariant().Contains("dien"))
                        continue;
                }

                kq.Add(r);
            }
            return kq;
        }

        // P2 #7: Số chỗ & quy đổi số người mở rộng (kể cả 8-9 người, 16 chỗ)
        private int? TrichXuatSoChoHoacSoNguoi(string text, out int? soNguoi)
        {
            soNguoi = null;
            Match mCho = Regex.Match(text, @"\b(4|5|7|9|16)\s*cho\b");
            if (mCho.Success) return int.Parse(mCho.Groups[1].Value);

            Match mNguoi = Regex.Match(text, @"\b(\d{1,2})\s*(?:nguoi|khach|thanh vien)\b");
            if (mNguoi.Success)
            {
                int n = int.Parse(mNguoi.Groups[1].Value);
                soNguoi = n;
                if (n <= 5) return 5;
                if (n <= 7) return 7;
                if (n <= 9) return 9;
                return 16;
            }
            return null;
        }

        private int? TrichXuatSoNgay(string text)
        {
            Match m = Regex.Match(text, @"\b(\d{1,2})\s*ngay\b");
            int so;
            if (m.Success && int.TryParse(m.Groups[1].Value, out so) && so >= 1 && so <= 60) return so;

            Match mTuan = Regex.Match(text, @"\b(\d)\s*tuan\b");
            if (mTuan.Success) return int.Parse(mTuan.Groups[1].Value) * 7;

            if (text.Contains("cuoi tuan")) return 2;
            return null;
        }

        // P2 #8: Hiểu khoảng ngày đầy đủ ("từ 20/12 đến 25/12", "thứ 7 này", "tuần sau", "cuối tuần này")
        private bool TrichXuatKhoangNgay(string text, int? soNgay, out DateTime? ngayBD, out DateTime? ngayKT)
        {
            ngayBD = null;
            ngayKT = null;
            int soNgayMacDinh = soNgay ?? 1;

            // 1. Khoảng ngày rõ ràng: "tu 20/12 den 25/12" hoặc "20/12 - 25/12"
            Match mKhoang = Regex.Match(text, @"\b(\d{1,2})[/-](\d{1,2})(?:[/-](\d{2,4}))?\s*(?:den|toi|-)\s*(\d{1,2})[/-](\d{1,2})(?:[/-](\d{2,4}))?\b");
            if (mKhoang.Success)
            {
                DateTime? d1 = TaoNgayHopLe(mKhoang.Groups[1].Value, mKhoang.Groups[2].Value, mKhoang.Groups[3].Value);
                DateTime? d2 = TaoNgayHopLe(mKhoang.Groups[4].Value, mKhoang.Groups[5].Value, mKhoang.Groups[6].Value);
                if (d1.HasValue && d2.HasValue)
                {
                    if (d2.Value <= d1.Value) d2 = d1.Value.AddDays(1);
                    ngayBD = d1.Value.AddHours(8);
                    ngayKT = d2.Value.AddHours(18);
                    return true;
                }
            }

            // 2. Cuối tuần này (Thứ 7 -> Chủ nhật gần nhất)
            if (text.Contains("cuoi tuan"))
            {
                int chenhT7 = ((int)DayOfWeek.Saturday - (int)DateTime.Today.DayOfWeek + 7) % 7;
                if (chenhT7 == 0 && DateTime.Now.Hour >= 18) chenhT7 = 7;
                DateTime thuBay = DateTime.Today.AddDays(chenhT7);
                ngayBD = thuBay.AddHours(8);
                ngayKT = thuBay.AddDays(1).AddHours(18);
                return true;
            }

            // 3. Tuần sau (Thứ 2 tuần tới)
            if (text.Contains("tuan sau") || text.Contains("tuan toi"))
            {
                int chenhT2 = ((int)DayOfWeek.Monday - (int)DateTime.Today.DayOfWeek + 7) % 7;
                if (chenhT2 == 0) chenhT2 = 7;
                DateTime dauTuanSau = DateTime.Today.AddDays(chenhT2);
                ngayBD = dauTuanSau.AddHours(8);
                ngayKT = dauTuanSau.AddDays(soNgayMacDinh).AddHours(18);
                return true;
            }

            // 4. Thứ trong tuần ("thu 7 nay", "chu nhat nay", "thu 6")
            Match mThu = Regex.Match(text, @"\b(thu\s*[2-7]|chu nhat)\b");
            if (mThu.Success)
            {
                DayOfWeek? dow = ChuyenChuSangThu(mThu.Groups[1].Value);
                if (dow.HasValue)
                {
                    int chenh = ((int)dow.Value - (int)DateTime.Today.DayOfWeek + 7) % 7;
                    if (chenh == 0 && text.Contains("tuan sau")) chenh = 7;
                    DateTime ngayThu = DateTime.Today.AddDays(chenh);
                    ngayBD = ngayThu.AddHours(8);
                    ngayKT = ngayThu.AddDays(soNgayMacDinh).AddHours(18);
                    return true;
                }
            }

            // 5. Hôm nay / ngày mai / ngày kia
            if (text.Contains("hom nay"))
            {
                ngayBD = DateTime.Today.AddHours(Math.Max(8, DateTime.Now.Hour + 2));
                ngayKT = ngayBD.Value.AddDays(soNgayMacDinh);
                return true;
            }
            if (text.Contains("ngay mai") || Regex.IsMatch(text, @"\bmai\b"))
            {
                ngayBD = DateTime.Today.AddDays(1).AddHours(8);
                ngayKT = ngayBD.Value.AddDays(soNgayMacDinh);
                return true;
            }
            if (text.Contains("ngay kia"))
            {
                ngayBD = DateTime.Today.AddDays(2).AddHours(8);
                ngayKT = ngayBD.Value.AddDays(soNgayMacDinh);
                return true;
            }

            // 6. Một ngày cụ thể (VD: "ngay 20/12")
            Match mDon = Regex.Match(text, @"\b(\d{1,2})[/-](\d{1,2})(?:[/-](\d{2,4}))?\b");
            if (mDon.Success)
            {
                DateTime? d = TaoNgayHopLe(mDon.Groups[1].Value, mDon.Groups[2].Value, mDon.Groups[3].Value);
                if (d.HasValue)
                {
                    ngayBD = d.Value.AddHours(8);
                    ngayKT = d.Value.AddDays(soNgayMacDinh).AddHours(18);
                    return true;
                }
            }

            return false;
        }

        // P2 #7: Hiểu giá tự nhiên ("1tr5", "1 triệu rưỡi", "800k", "dưới 1tr2", "từ 1 đến 2 triệu", ngân sách tổng "có 3 triệu thuê 2 ngày")
        private void TrichXuatGiaVaNganSach(string text, int? soNgay, out decimal? giaTu, out decimal? giaDen, out decimal? nganSachTong)
        {
            giaTu = null;
            giaDen = null;
            nganSachTong = null;

            // Chuẩn hóa cách nói tiếng Việt trước khi bắt số: "1 trieu ruoi" -> "1.5tr", "1tr5" -> "1.5tr", "1 trieu 5" -> "1.5tr"
            string t = Regex.Replace(text, @"(\d+)\s*(?:trieu|tr)\s*ruoi\b", "$1.5tr");
            t = Regex.Replace(t, @"(\d+)\s*(?:trieu|tr)\s*(\d)\b", "$1.$2tr");
            t = Regex.Replace(t, @"(\d+(?:[.,]\d+)?)\s*(?:trieu|tr)\b", "$1tr");

            // 1. Ngân sách tổng: "co 3tr thue 2 ngay" / "ngan sach 4.5tr di 3 ngay"
            if (soNgay.HasValue && soNgay.Value >= 2)
            {
                Match mNganSach = Regex.Match(t, @"(?:co|ngan sach|tong|chi phi|mang)\s*(?:khoang|tam)?\s*(\d+(?:[.,]\d+)?)\s*(tr|k)\b");
                if (mNganSach.Success)
                {
                    decimal tong = DoiSangVND(mNganSach.Groups[1].Value, mNganSach.Groups[2].Value);
                    if (tong > 0)
                    {
                        nganSachTong = tong;
                        giaDen = Math.Floor(tong / soNgay.Value);
                        return;
                    }
                }
            }

            // 2. Khoảng giá: "tu 1tr den 2tr" hoặc "1 - 1.5tr"
            Match mKhoang = Regex.Match(t, @"(?:tu|khoang)?\s*(\d+(?:[.,]\d+)?)\s*(tr|k)?\s*(?:den|toi|-)\s*(\d+(?:[.,]\d+)?)\s*(tr|k)\b");
            if (mKhoang.Success)
            {
                string donVi2 = mKhoang.Groups[4].Value;
                string donVi1 = string.IsNullOrEmpty(mKhoang.Groups[2].Value) ? donVi2 : mKhoang.Groups[2].Value;
                giaTu = DoiSangVND(mKhoang.Groups[1].Value, donVi1);
                giaDen = DoiSangVND(mKhoang.Groups[3].Value, donVi2);
                return;
            }

            // 3. Trên mức giá: "tren 2tr", "tu 1.5tr tro len"
            Match mTren = Regex.Match(t, @"(?:tren|tu|>=?)\s*(\d+(?:[.,]\d+)?)\s*(tr|k)\b");
            if (mTren.Success)
            {
                giaTu = DoiSangVND(mTren.Groups[1].Value, mTren.Groups[2].Value);
                return;
            }

            // 4. Dưới / tầm / khoảng mức giá: "duoi 1.2tr", "tam 800k", "gia 1.5tr"
            Match mDuoi = Regex.Match(t, @"(?:duoi|tam|khoang|gia|<=?)\s*(\d+(?:[.,]\d+)?)\s*(tr|k)\b");
            if (mDuoi.Success)
            {
                giaDen = DoiSangVND(mDuoi.Groups[1].Value, mDuoi.Groups[2].Value);
            }
        }

        private decimal DoiSangVND(string soStr, string donVi)
        {
            decimal val;
            if (!decimal.TryParse(soStr.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out val)) return 0;
            return donVi == "tr" ? val * 1000000m : val * 1000m;
        }

        private string TrichXuatMucDich(string text)
        {
            if (ChuaTuKhoa(text, "xe dien", "khong xang")) return "xe điện";
            if (ChuaTuKhoa(text, "xe hoa", "dam cuoi", "doi tac", "cho sep", "su kien", "sang trong")) return "đón đối tác / sự kiện sang trọng";
            if (ChuaTuKhoa(text, "di hue", "hue")) return "Huế";
            if (ChuaTuKhoa(text, "ba na")) return "Bà Nà Hills";
            if (ChuaTuKhoa(text, "hai van", "leo deo")) return "đèo Hải Vân";
            if (ChuaTuKhoa(text, "hoi an")) return "Hội An";
            if (ChuaTuKhoa(text, "da lat")) return "Đà Lạt";
            if (ChuaTuKhoa(text, "du lich", "di choi", "gia dinh")) return "du lịch gia đình";
            if (ChuaTuKhoa(text, "cong tac")) return "công tác";
            if (ChuaTuKhoa(text, "di pho", "noi thanh", "tiet kiem")) return "đi phố tiết kiệm";
            return "";
        }

        private bool LaCauTiengAnh(string text)
        {
            string[] dauHieuEN = { "hello", "hi ", "how much", "price", "available", "rent a car", "book a", "where is", "address", "location", "airport", "7-seater", "7 seater", "5-seater", "5 seater", "international license", "requirements" };
            int demEN = 0;
            foreach (string w in dauHieuEN) if (text.Contains(w)) demEN++;
            bool coTuViet = ChuaTuKhoa(text, "thue", "xe ", "gia ", "bao nhieu", "cho ", "ngay", "o dau", "thu tuc", "don ");
            return demEN >= 1 && !coTuViet;
        }

        // =====================================================================
        // HÀM TIỆN ÍCH CHUỖI, LEVENSHTEIN & TẠO THẺ XE + CHIP GỢI Ý
        // =====================================================================

        private List<TheXeGoiY> ChuyenSangTheXe(List<DataRow> rows, NguCanhChatAI nc)
        {
            List<TheXeGoiY> ds = new List<TheXeGoiY>();
            string ngayNhanIso = nc != null && nc.NgayBatDau.HasValue ? nc.NgayBatDau.Value.ToString("yyyy-MM-ddTHH:mm") : "";
            string ngayTraIso = nc != null && nc.NgayKetThuc.HasValue ? nc.NgayKetThuc.Value.ToString("yyyy-MM-ddTHH:mm") : "";

            foreach (DataRow r in rows)
            {
                string tt = Convert.ToString(r["trangThai"]);
                string cho = r["soCho"] == DBNull.Value ? "Tiêu chuẩn" : r["soCho"] + " chỗ";
                string hang = string.IsNullOrWhiteSpace(Convert.ToString(r["hangXe"])) ? "" : r["hangXe"] + " • ";
                ds.Add(new TheXeGoiY
                {
                    maXe = Convert.ToInt32(r["maXe"]),
                    tenXe = Convert.ToString(r["mauXe"]),
                    gia = XuLy.DinhDangTien(r["giaThue"]) + "/ngày",
                    thongSo = hang + cho,
                    trangThai = XuLy.TenTrangThaiXe(tt),
                    sanSang = (tt == "SAN_SANG"),
                    ngayNhanIso = ngayNhanIso,
                    ngayTraIso = ngayTraIso
                });
            }
            return ds;
        }

        private void CapNhatXeVuaGoiY(NguCanhChatAI nc, List<DataRow> ds)
        {
            nc.DanhSachMaXeVuaGoiY = ds.Take(5).Select(r => Convert.ToInt32(r["maXe"])).ToList();
            if (ds.Count == 1) nc.MaXeDangBan = Convert.ToInt32(ds[0]["maXe"]);
        }

        // P2 #10: Mọi chip gợi ý đều là câu rõ nghĩa mà BoNaoAI chắc chắn hiểu 100%
        private List<string> TaoGoiYTuDanhSachXe(List<DataRow> ds)
        {
            List<string> goiY = new List<string>();
            if (ds.Count >= 2)
            {
                goiY.Add(string.Format("So sánh {0} và {1}", ds[0]["mauXe"], ds[1]["mauXe"]));
            }
            goiY.Add("Còn xe nào rẻ hơn không?");
            goiY.Add("Kiểm tra lịch trống cuối tuần này");
            goiY.Add("Thủ tục thuê xe");
            return goiY;
        }

        private List<string> GoiYMacDinh(NguCanhChatAI nc)
        {
            if (nc != null && nc.MaXeDangBan.HasValue)
            {
                return new List<string>
                {
                    "Xe này còn trống cuối tuần này không?",
                    "Xe này thuê 3 ngày bao nhiêu?",
                    "Đánh giá xe này",
                    "Còn xe nào rẻ hơn không?"
                };
            }
            return new List<string>
            {
                "Có 3 triệu thuê 2 ngày chọn xe nào?",
                "So sánh Toyota Camry 2.5Q và Mazda 3 Premium",
                "Xe 7 chỗ còn trống cuối tuần này",
                "Đơn của tôi"
            };
        }

        private string MoTaDieuKienLoc(NguCanhChatAI nc)
        {
            List<string> p = new List<string>();
            if (nc.SoCho.HasValue) p.Add(nc.SoCho.Value + " chỗ");
            if (nc.GiaTu.HasValue && nc.GiaDen.HasValue) p.Add(XuLy.DinhDangTien(nc.GiaTu) + " – " + XuLy.DinhDangTien(nc.GiaDen));
            else if (nc.GiaDen.HasValue) p.Add("≤ " + XuLy.DinhDangTien(nc.GiaDen));
            else if (nc.GiaTu.HasValue) p.Add("≥ " + XuLy.DinhDangTien(nc.GiaTu));
            if (!string.IsNullOrEmpty(nc.MucDich)) p.Add("đi " + nc.MucDich);
            return p.Count > 0 ? " (" + string.Join(", ", p) + ")" : "";
        }

        private static string ChuanHoaVietTat(string text)
        {
            string s = " " + text + " ";
            s = Regex.Replace(s, @"\bbn\b", "bao nhieu");
            s = Regex.Replace(s, @"\b(ko|khong|k)\b", "khong");
            s = Regex.Replace(s, @"\bdc\b", "duoc");
            s = Regex.Replace(s, @"\bng\b", "nguoi");
            s = Regex.Replace(s, @"\bt7\b", "thu 7");
            s = Regex.Replace(s, @"\bcn\b", "chu nhat");
            s = Regex.Replace(s, @"\bsdt\b", "so dien thoai");
            s = Regex.Replace(s, @"\bck\b", "chuyen khoan");
            s = Regex.Replace(s, @"\bgd\b", "gia dinh");
            s = Regex.Replace(s, @"\bdl\b", "du lich");
            s = Regex.Replace(s, @"\bhnay\b", "hom nay");
            return Regex.Replace(s, @"\s+", " ").Trim();
        }

        private static List<string> TachTu(string text)
        {
            return Regex.Matches(text, @"[a-z0-9.]+")
                .Cast<Match>()
                .Select(m => m.Value)
                .ToList();
        }

        private static int KhoangCachLevenshtein(string a, string b)
        {
            int n = a.Length, m = b.Length;
            int[,] dp = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) dp[i, 0] = i;
            for (int j = 0; j <= m; j++) dp[0, j] = j;
            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    dp[i, j] = Math.Min(Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1), dp[i - 1, j - 1] + cost);
                }
            }
            return dp[n, m];
        }

        private static DateTime? TaoNgayHopLe(string ngayStr, string thangStr, string namStr)
        {
            int ngay, thang, nam = DateTime.Today.Year;
            if (!int.TryParse(ngayStr, out ngay) || !int.TryParse(thangStr, out thang)) return null;
            if (!string.IsNullOrEmpty(namStr) && int.TryParse(namStr, out nam))
            {
                if (nam < 100) nam += 2000;
            }
            try { return new DateTime(nam, thang, ngay); } catch { return null; }
        }

        private static DayOfWeek? ChuyenChuSangThu(string s)
        {
            string c = Regex.Replace(s, @"\s+", "");
            switch (c)
            {
                case "thu2": return DayOfWeek.Monday;
                case "thu3": return DayOfWeek.Tuesday;
                case "thu4": return DayOfWeek.Wednesday;
                case "thu5": return DayOfWeek.Thursday;
                case "thu6": return DayOfWeek.Friday;
                case "thu7": return DayOfWeek.Saturday;
                case "chunhat": return DayOfWeek.Sunday;
                default: return null;
            }
        }

        private static string LamSachVanBanDB(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            // Loại bỏ thẻ HTML thô trong dữ liệu DB (bình luận đánh giá) để chống XSS ngay từ tầng dữ liệu
            return Regex.Replace(input, "<.*?>", string.Empty).Trim();
        }

        private bool ChuaTuKhoa(string chuoi, params string[] tuKhoa)
        {
            foreach (string tk in tuKhoa) if (chuoi.Contains(tk)) return true;
            return false;
        }

        private static string BoDauTiengViet(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
        }
    }
}
