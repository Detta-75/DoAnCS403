using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace HeThongDatXeOto
{
    /// <summary>
    /// Lớp trung tâm xử lý toàn bộ truy vấn CSDL SQL Server LocalDB (App_Data\DatXe.mdf).
    /// Mọi câu lệnh đều sử dụng SqlParameter để chống SQL Injection.
    /// </summary>
    public class XuLy
    {
        // Cache chuỗi kết nối 1 lần duy nhất để tránh đọc lại Web.config trên từng truy vấn
        private static readonly string ChuoiKetNoi = KhoiTaoChuoiKetNoi();

        private static string KhoiTaoChuoiKetNoi()
        {
            ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["CarRentalDB"];
            if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                return cs.ConnectionString;
            }
            return @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\DatXe.mdf;Integrated Security=True;Pooling=True;Min Pool Size=1;Max Pool Size=50;Connect Timeout=30";
        }

        // =====================================================================
        // 1. CÁC HÀM CỐT LÕI TRUY VẤN VỚI SqlParameter
        // =====================================================================

        public DataTable getDataParams(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        /// <summary>
        /// Thực thi nhiều câu lệnh SELECT trong 1 lần kết nối duy nhất, trả về DataSet giúp giảm tối đa độ trễ.
        /// </summary>
        public DataSet getDataSetParams(string sql, params SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(ds);
                }
            }
            return ds;
        }

        public int executeDataParams(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public object executeScalarParams(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // =====================================================================
        // 2. HÀM TIỆN ÍCH HIỂN THỊ TRẠNG THÁI & TIỀN TỆ
        // =====================================================================

        public static string TenTrangThaiDon(string trangThai)
        {
            switch (trangThai)
            {
                case "CHO_THANH_TOAN": return "Chờ thanh toán";
                case "DA_XAC_NHAN": return "Đã xác nhận";
                case "DANG_DI_CHUYEN": return "Đang di chuyển";
                case "DA_HOAN_THANH": return "Đã hoàn thành";
                case "DA_HUY": return "Đã hủy";
                default: return trangThai ?? "";
            }
        }

        public static string CssTrangThaiDon(string trangThai)
        {
            switch (trangThai)
            {
                case "CHO_THANH_TOAN": return "badge badge-warning";
                case "DA_XAC_NHAN":
                case "DANG_DI_CHUYEN": return "badge badge-info";
                case "DA_HOAN_THANH": return "badge badge-success";
                case "DA_HUY": return "badge badge-danger";
                default: return "badge";
            }
        }

        public static string TenTrangThaiXe(string trangThai)
        {
            switch (trangThai)
            {
                case "SAN_SANG": return "Sẵn sàng";
                case "DANG_THUE": return "Đang thuê";
                case "BAO_TRI": return "Bảo trì";
                default: return trangThai ?? "";
            }
        }

        public static string CssTrangThaiXe(string trangThai)
        {
            switch (trangThai)
            {
                case "SAN_SANG": return "badge badge-success";
                case "DANG_THUE": return "badge badge-info";
                case "BAO_TRI": return "badge badge-warning";
                default: return "badge";
            }
        }

        public static string TenPhuongThucThanhToan(string phuongThuc)
        {
            switch (phuongThuc)
            {
                case "CHUYEN_KHOAN": return "Chuyển khoản VietQR";
                case "TIEN_MAT": return "Tiền mặt khi nhận xe";
                case "THE": return "Thẻ ngân hàng";
                case "VI_DIEN_TU": return "Ví điện tử";
                default: return string.IsNullOrEmpty(phuongThuc) ? "Chưa chọn" : phuongThuc;
            }
        }

        public static string DinhDangTien(object giaTri)
        {
            if (giaTri == null || giaTri == DBNull.Value) return "0đ";
            decimal soTien;
            if (decimal.TryParse(giaTri.ToString(), out soTien))
            {
                return string.Format("{0:N0}đ", soTien).Replace(",", ".");
            }
            return "0đ";
        }

        // =====================================================================
        // 3. NGHIỆP VỤ XE (KHÁCH HÀNG & ADMIN)
        // =====================================================================

        /// <summary>
        /// Lấy danh sách xe cho TrangChu theo từ khóa, hãng xe, số chỗ và khoảng giá.
        /// </summary>
        public DataTable LayDanhSachXeKhachHang(string tuKhoa, string hangXe, int? soCho, decimal? giaTu, decimal? giaDen)
        {
            List<string> dieuKien = new List<string>();
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                dieuKien.Add("(mauXe LIKE @tuKhoa OR bienSoXe LIKE @tuKhoa OR ISNULL(hangXe, N'') LIKE @tuKhoa)");
                thamSo.Add(new SqlParameter("@tuKhoa", "%" + tuKhoa.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(hangXe))
            {
                dieuKien.Add("hangXe = @hangXe");
                thamSo.Add(new SqlParameter("@hangXe", hangXe.Trim()));
            }

            if (soCho.HasValue && soCho.Value > 0)
            {
                dieuKien.Add("soCho = @soCho");
                thamSo.Add(new SqlParameter("@soCho", soCho.Value));
            }

            if (giaTu.HasValue)
            {
                dieuKien.Add("giaThue >= @giaTu");
                thamSo.Add(new SqlParameter("@giaTu", giaTu.Value));
            }

            if (giaDen.HasValue)
            {
                dieuKien.Add("giaThue <= @giaDen");
                thamSo.Add(new SqlParameter("@giaDen", giaDen.Value));
            }

            string sql = @"SELECT maXe, bienSoXe, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa
                           FROM Xe ";
            if (dieuKien.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", dieuKien);
            }
            sql += " ORDER BY CASE WHEN trangThai = 'SAN_SANG' THEN 0 WHEN trangThai = 'DANG_THUE' THEN 1 ELSE 2 END, maXe DESC";

            return getDataParams(sql, thamSo.ToArray());
        }

        public DataTable LayDanhSachHangXe()
        {
            string sql = "SELECT DISTINCT hangXe FROM Xe WHERE hangXe IS NOT NULL AND LTRIM(RTRIM(hangXe)) <> '' ORDER BY hangXe";
            return getDataParams(sql);
        }

        public DataTable LayDanhSachSoCho()
        {
            string sql = "SELECT DISTINCT soCho FROM Xe WHERE soCho IS NOT NULL ORDER BY soCho";
            return getDataParams(sql);
        }

        public DataTable LayChiTietXe(int maXe)
        {
            string sql = @"SELECT maXe, bienSoXe, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa
                           FROM Xe WHERE maXe = @maXe";
            return getDataParams(sql, new SqlParameter("@maXe", maXe));
        }

        public DataTable LayDanhGiaCuaXe(int maXe)
        {
            string sql = @"SELECT dg.maDanhGia, dg.soSao, dg.binhLuan, dg.ngayTao, nd.hoTen
                           FROM DanhGia dg
                           INNER JOIN ChuyenDi cd ON dg.maChuyenDi = cd.maChuyenDi
                           INNER JOIN DonDatXe ddx ON cd.maDatXe = ddx.maDatXe
                           INNER JOIN NguoiDung nd ON dg.maNguoiDung = nd.maNguoiDung
                           WHERE ddx.maXe = @maXe AND dg.trangThai = 'HIEN_THI'
                           ORDER BY dg.ngayTao DESC";
            return getDataParams(sql, new SqlParameter("@maXe", maXe));
        }

        public DataTable LayDanhSachXeAdmin(string tuKhoa, string trangThai)
        {
            List<string> dieuKien = new List<string>();
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                dieuKien.Add("(mauXe LIKE @tuKhoa OR bienSoXe LIKE @tuKhoa OR ISNULL(hangXe, N'') LIKE @tuKhoa)");
                thamSo.Add(new SqlParameter("@tuKhoa", "%" + tuKhoa.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                dieuKien.Add("trangThai = @trangThai");
                thamSo.Add(new SqlParameter("@trangThai", trangThai));
            }

            string sql = @"SELECT maXe, bienSoXe, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa
                           FROM Xe ";
            if (dieuKien.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", dieuKien);
            }
            sql += " ORDER BY maXe DESC";

            return getDataParams(sql, thamSo.ToArray());
        }

        public bool KiemTraTrungBienSo(string bienSoXe, int maXeBoQua)
        {
            string sql = "SELECT COUNT(*) FROM Xe WHERE bienSoXe = @bienSoXe AND maXe <> @maXeBoQua";
            int dem = Convert.ToInt32(executeScalarParams(sql,
                new SqlParameter("@bienSoXe", bienSoXe.Trim()),
                new SqlParameter("@maXeBoQua", maXeBoQua)));
            return dem > 0;
        }

        public int ThemXe(string bienSoXe, string mauXe, decimal giaThue, string trangThai, string hangXe, int? soCho, string hinhAnh, string moTa)
        {
            string sql = @"INSERT INTO Xe (bienSoXe, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa)
                           VALUES (@bienSoXe, @mauXe, @giaThue, @trangThai, @hangXe, @soCho, @hinhAnh, @moTa)";
            return executeDataParams(sql,
                new SqlParameter("@bienSoXe", bienSoXe.Trim().ToUpper()),
                new SqlParameter("@mauXe", mauXe.Trim()),
                new SqlParameter("@giaThue", giaThue),
                new SqlParameter("@trangThai", trangThai),
                new SqlParameter("@hangXe", string.IsNullOrWhiteSpace(hangXe) ? (object)DBNull.Value : hangXe.Trim()),
                new SqlParameter("@soCho", soCho.HasValue ? (object)soCho.Value : DBNull.Value),
                new SqlParameter("@hinhAnh", string.IsNullOrWhiteSpace(hinhAnh) ? (object)DBNull.Value : hinhAnh.Trim()),
                new SqlParameter("@moTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim()));
        }

        public int CapNhatXe(int maXe, string bienSoXe, string mauXe, decimal giaThue, string trangThai, string hangXe, int? soCho, string hinhAnh, string moTa)
        {
            string sql = @"UPDATE Xe
                           SET bienSoXe = @bienSoXe,
                               mauXe = @mauXe,
                               giaThue = @giaThue,
                               trangThai = @trangThai,
                               hangXe = @hangXe,
                               soCho = @soCho,
                               hinhAnh = @hinhAnh,
                               moTa = @moTa
                           WHERE maXe = @maXe";
            return executeDataParams(sql,
                new SqlParameter("@maXe", maXe),
                new SqlParameter("@bienSoXe", bienSoXe.Trim().ToUpper()),
                new SqlParameter("@mauXe", mauXe.Trim()),
                new SqlParameter("@giaThue", giaThue),
                new SqlParameter("@trangThai", trangThai),
                new SqlParameter("@hangXe", string.IsNullOrWhiteSpace(hangXe) ? (object)DBNull.Value : hangXe.Trim()),
                new SqlParameter("@soCho", soCho.HasValue ? (object)soCho.Value : DBNull.Value),
                new SqlParameter("@hinhAnh", string.IsNullOrWhiteSpace(hinhAnh) ? (object)DBNull.Value : hinhAnh.Trim()),
                new SqlParameter("@moTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa.Trim()));
        }

        public bool XoaXe(int maXe, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            int soDon = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM DonDatXe WHERE maXe = @maXe",
                new SqlParameter("@maXe", maXe)));

            if (soDon > 0)
            {
                thongBaoLoi = "Không thể xóa xe này vì đã phát sinh đơn đặt xe trong lịch sử. Bạn có thể chuyển xe sang trạng thái Bảo trì.";
                return false;
            }

            executeDataParams("DELETE FROM Xe WHERE maXe = @maXe", new SqlParameter("@maXe", maXe));
            return true;
        }

        // =====================================================================
        // 4. NGHIỆP VỤ ĐẶT XE, THANH TOÁN & LỊCH SỬ THUÊ
        // =====================================================================

        /// <summary>
        /// Kiểm tra xe có bị trùng lịch với đơn đang hiệu lực khác không.
        /// </summary>
        public bool KiemTraTrungLichXe(int maXe, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string sql = @"SELECT COUNT(*) FROM DonDatXe
                           WHERE maXe = @maXe
                             AND trangThai IN ('CHO_THANH_TOAN', 'DA_XAC_NHAN', 'DANG_DI_CHUYEN')
                             AND ngayBatDau < @ngayKetThuc
                             AND ngayKetThuc > @ngayBatDau";
            int dem = Convert.ToInt32(executeScalarParams(sql,
                new SqlParameter("@maXe", maXe),
                new SqlParameter("@ngayBatDau", ngayBatDau),
                new SqlParameter("@ngayKetThuc", ngayKetThuc)));
            return dem > 0;
        }

        /// <summary>
        /// Kiểm tra người dùng có hồ sơ trong bảng KhachHang chưa (đảm bảo khóa ngoại DonDatXe -> KhachHang).
        /// </summary>
        public bool LaKhachHangHopLe(int maNguoiDung)
        {
            int dem = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM KhachHang WHERE maNguoiDung = @maNguoiDung",
                new SqlParameter("@maNguoiDung", maNguoiDung)));
            return dem > 0;
        }

        /// <summary>
        /// Tạo đơn đặt xe mới (CHO_THANH_TOAN) kèm bản ghi ThanhToan chờ xử lý.
        /// </summary>
        public int TaoDonDatXe(int maNguoiDung, int maXe, DateTime ngayBatDau, DateTime ngayKetThuc, decimal tongTien)
        {
            string sqlDon = @"INSERT INTO DonDatXe (maNguoiDung, maXe, ngayTao, ngayBatDau, ngayKetThuc, tongTien, trangThai)
                              VALUES (@maNguoiDung, @maXe, GETDATE(), @ngayBatDau, @ngayKetThuc, @tongTien, 'CHO_THANH_TOAN');
                              SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int maDatXe = Convert.ToInt32(executeScalarParams(sqlDon,
                new SqlParameter("@maNguoiDung", maNguoiDung),
                new SqlParameter("@maXe", maXe),
                new SqlParameter("@ngayBatDau", ngayBatDau),
                new SqlParameter("@ngayKetThuc", ngayKetThuc),
                new SqlParameter("@tongTien", tongTien)));

            string sqlTT = @"INSERT INTO ThanhToan (maDatXe, soTien, phuongThucThanhToan, trangThai, ngayThanhToan)
                             VALUES (@maDatXe, @soTien, 'CHUYEN_KHOAN', 'CHO_THANH_TOAN', NULL)";
            executeDataParams(sqlTT,
                new SqlParameter("@maDatXe", maDatXe),
                new SqlParameter("@soTien", tongTien));

            return maDatXe;
        }

        public DataTable LayChiTietDonDatXe(int maDatXe)
        {
            string sql = @"SELECT ddx.maDatXe, ddx.maNguoiDung, ddx.maXe, ddx.ngayTao, ddx.ngayBatDau, ddx.ngayKetThuc,
                                  ddx.tongTien, ddx.trangThai, ddx.lyDoHuy,
                                  x.mauXe, x.bienSoXe, x.giaThue, x.hangXe, x.soCho,
                                  nd.hoTen, kh.soDienThoai,
                                  tt.phuongThucThanhToan, tt.trangThai AS trangThaiThanhToan, tt.ngayThanhToan
                           FROM DonDatXe ddx
                           INNER JOIN Xe x ON ddx.maXe = x.maXe
                           INNER JOIN NguoiDung nd ON ddx.maNguoiDung = nd.maNguoiDung
                           INNER JOIN KhachHang kh ON ddx.maNguoiDung = kh.maNguoiDung
                           LEFT JOIN ThanhToan tt ON ddx.maDatXe = tt.maDatXe
                           WHERE ddx.maDatXe = @maDatXe";
            return getDataParams(sql, new SqlParameter("@maDatXe", maDatXe));
        }

        /// <summary>
        /// Ghi nhận hình thức thanh toán và xác nhận thanh toán cho đơn đặt xe.
        /// </summary>
        public bool XacNhanThanhToan(int maDatXe, int maNguoiDung, string phuongThucThanhToan, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            DataTable dt = LayChiTietDonDatXe(maDatXe);
            if (dt.Rows.Count == 0)
            {
                thongBaoLoi = "Không tìm thấy đơn đặt xe.";
                return false;
            }

            DataRow row = dt.Rows[0];
            if (Convert.ToInt32(row["maNguoiDung"]) != maNguoiDung)
            {
                thongBaoLoi = "Bạn không có quyền thanh toán đơn đặt xe này.";
                return false;
            }

            string trangThaiDon = row["trangThai"].ToString();
            if (trangThaiDon == "DA_HUY")
            {
                thongBaoLoi = "Đơn đặt xe đã bị hủy, không thể thanh toán.";
                return false;
            }

            decimal soTien = Convert.ToDecimal(row["tongTien"]);
            int coThanhToan = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM ThanhToan WHERE maDatXe = @maDatXe",
                new SqlParameter("@maDatXe", maDatXe)));

            // Nếu thanh toán tiền mặt khi nhận xe: giữ trạng thái thanh toán CHO_THANH_TOAN, còn online thì DA_THANH_TOAN
            string trangThaiTT = (phuongThucThanhToan == "TIEN_MAT") ? "CHO_THANH_TOAN" : "DA_THANH_TOAN";

            if (coThanhToan > 0)
            {
                string sqlUp = @"UPDATE ThanhToan
                                 SET phuongThucThanhToan = @pt,
                                     soTien = @soTien,
                                     trangThai = @tt,
                                     ngayThanhToan = CASE WHEN @tt = 'DA_THANH_TOAN' THEN GETDATE() ELSE NULL END
                                 WHERE maDatXe = @maDatXe";
                executeDataParams(sqlUp,
                    new SqlParameter("@pt", phuongThucThanhToan),
                    new SqlParameter("@soTien", soTien),
                    new SqlParameter("@tt", trangThaiTT),
                    new SqlParameter("@maDatXe", maDatXe));
            }
            else
            {
                string sqlIn = @"INSERT INTO ThanhToan (maDatXe, soTien, phuongThucThanhToan, trangThai, ngayThanhToan)
                                 VALUES (@maDatXe, @soTien, @pt, @tt, CASE WHEN @tt = 'DA_THANH_TOAN' THEN GETDATE() ELSE NULL END)";
                executeDataParams(sqlIn,
                    new SqlParameter("@maDatXe", maDatXe),
                    new SqlParameter("@soTien", soTien),
                    new SqlParameter("@pt", phuongThucThanhToan),
                    new SqlParameter("@tt", trangThaiTT));
            }

            if (trangThaiTT == "DA_THANH_TOAN" && trangThaiDon == "CHO_THANH_TOAN")
            {
                executeDataParams("UPDATE DonDatXe SET trangThai = 'DA_XAC_NHAN' WHERE maDatXe = @maDatXe",
                    new SqlParameter("@maDatXe", maDatXe));
            }

            return true;
        }

        public DataTable LayLichSuThueCuaKhach(int maNguoiDung)
        {
            string sql = @"SELECT ddx.maDatXe, ddx.maXe, ddx.ngayTao, ddx.ngayBatDau, ddx.ngayKetThuc,
                                  ddx.tongTien, ddx.trangThai, ddx.lyDoHuy,
                                  x.mauXe, x.bienSoXe, x.hangXe,
                                  tt.phuongThucThanhToan, tt.trangThai AS trangThaiThanhToan,
                                  dg.maDanhGia, dg.soSao AS saoDaDanhGia
                           FROM DonDatXe ddx
                           INNER JOIN Xe x ON ddx.maXe = x.maXe
                           LEFT JOIN ThanhToan tt ON ddx.maDatXe = tt.maDatXe
                           LEFT JOIN ChuyenDi cd ON ddx.maDatXe = cd.maDatXe
                           LEFT JOIN DanhGia dg ON cd.maChuyenDi = dg.maChuyenDi AND dg.maNguoiDung = @maNguoiDung
                           WHERE ddx.maNguoiDung = @maNguoiDung
                           ORDER BY ddx.ngayTao DESC";
            return getDataParams(sql, new SqlParameter("@maNguoiDung", maNguoiDung));
        }

        public bool KhachHuyDon(int maDatXe, int maNguoiDung, string lyDoHuy, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            DataTable dt = getDataParams(
                "SELECT trangThai FROM DonDatXe WHERE maDatXe = @maDatXe AND maNguoiDung = @maNguoiDung",
                new SqlParameter("@maDatXe", maDatXe),
                new SqlParameter("@maNguoiDung", maNguoiDung));

            if (dt.Rows.Count == 0)
            {
                thongBaoLoi = "Không tìm thấy đơn đặt xe của bạn.";
                return false;
            }

            if (dt.Rows[0]["trangThai"].ToString() != "CHO_THANH_TOAN")
            {
                thongBaoLoi = "Chỉ có thể tự hủy đơn khi đang ở trạng thái Chờ thanh toán.";
                return false;
            }

            executeDataParams(
                "UPDATE DonDatXe SET trangThai = 'DA_HUY', lyDoHuy = @lyDo WHERE maDatXe = @maDatXe",
                new SqlParameter("@lyDo", string.IsNullOrWhiteSpace(lyDoHuy) ? "Khách hàng tự hủy đơn" : lyDoHuy.Trim()),
                new SqlParameter("@maDatXe", maDatXe));
            return true;
        }

        /// <summary>
        /// Lấy maChuyenDi đã có của đơn hoặc tự tạo bản ghi ChuyenDi khi khách đánh giá đơn đã hoàn thành.
        /// </summary>
        public int LayHoacTaoChuyenDi(int maDatXe)
        {
            object ketQua = executeScalarParams(
                "SELECT maChuyenDi FROM ChuyenDi WHERE maDatXe = @maDatXe",
                new SqlParameter("@maDatXe", maDatXe));

            if (ketQua != null && ketQua != DBNull.Value)
            {
                return Convert.ToInt32(ketQua);
            }

            DataTable dtDon = getDataParams(
                "SELECT ngayBatDau, ngayKetThuc FROM DonDatXe WHERE maDatXe = @maDatXe",
                new SqlParameter("@maDatXe", maDatXe));

            DateTime batDau = DateTime.Now;
            DateTime ketThuc = DateTime.Now;
            if (dtDon.Rows.Count > 0)
            {
                if (dtDon.Rows[0]["ngayBatDau"] != DBNull.Value) batDau = Convert.ToDateTime(dtDon.Rows[0]["ngayBatDau"]);
                if (dtDon.Rows[0]["ngayKetThuc"] != DBNull.Value) ketThuc = Convert.ToDateTime(dtDon.Rows[0]["ngayKetThuc"]);
            }

            string sqlInsert = @"INSERT INTO ChuyenDi (maDatXe, thoiGianBatDau, thoiGianKetThuc, trangThai)
                                 VALUES (@maDatXe, @batDau, @ketThuc, 'DA_HOAN_THANH');
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return Convert.ToInt32(executeScalarParams(sqlInsert,
                new SqlParameter("@maDatXe", maDatXe),
                new SqlParameter("@batDau", batDau),
                new SqlParameter("@ketThuc", ketThuc)));
        }

        /// <summary>
        /// Lưu đánh giá cho đơn đã hoàn thành (tự động lấy hoặc tạo ChuyenDi tương ứng).
        /// </summary>
        public bool GuiDanhGia(int maDatXe, int maNguoiDung, int soSao, string binhLuan, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;

            if (soSao < 1 || soSao > 5)
            {
                thongBaoLoi = "Số sao đánh giá phải từ 1 đến 5.";
                return false;
            }

            DataTable dtDon = getDataParams(
                "SELECT trangThai FROM DonDatXe WHERE maDatXe = @maDatXe AND maNguoiDung = @maNguoiDung",
                new SqlParameter("@maDatXe", maDatXe),
                new SqlParameter("@maNguoiDung", maNguoiDung));

            if (dtDon.Rows.Count == 0)
            {
                thongBaoLoi = "Đơn đặt xe không tồn tại hoặc không thuộc tài khoản của bạn.";
                return false;
            }

            if (dtDon.Rows[0]["trangThai"].ToString() != "DA_HOAN_THANH")
            {
                thongBaoLoi = "Chỉ có thể đánh giá sau khi đơn đặt xe đã hoàn thành.";
                return false;
            }

            int maChuyenDi = LayHoacTaoChuyenDi(maDatXe);

            int daDanhGia = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM DanhGia WHERE maChuyenDi = @maChuyenDi AND maNguoiDung = @maNguoiDung",
                new SqlParameter("@maChuyenDi", maChuyenDi),
                new SqlParameter("@maNguoiDung", maNguoiDung)));

            if (daDanhGia > 0)
            {
                thongBaoLoi = "Bạn đã đánh giá chuyến đi này trước đó.";
                return false;
            }

            executeDataParams(
                @"INSERT INTO DanhGia (maChuyenDi, maNguoiDung, soSao, binhLuan, ngayTao, trangThai)
                  VALUES (@maChuyenDi, @maNguoiDung, @soSao, @binhLuan, GETDATE(), 'HIEN_THI')",
                new SqlParameter("@maChuyenDi", maChuyenDi),
                new SqlParameter("@maNguoiDung", maNguoiDung),
                new SqlParameter("@soSao", soSao),
                new SqlParameter("@binhLuan", string.IsNullOrWhiteSpace(binhLuan) ? (object)DBNull.Value : binhLuan.Trim()));

            return true;
        }

        // =====================================================================
        // 5. NGHIỆP VỤ TÀI KHOẢN & HỒ SƠ CÁ NHÂN
        // =====================================================================

        /// <summary>
        /// Kiểm tra đăng nhập và xác định quyền admin qua bảng QuanTriVien.
        /// </summary>
        public DataTable KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"SELECT nd.maNguoiDung, nd.tenDangNhap, nd.hoTen, nd.trangThai, nd.lyDoKhoa,
                                  CASE WHEN qtv.maNguoiDung IS NOT NULL THEN 1 ELSE 0 END AS laAdmin
                           FROM NguoiDung nd
                           LEFT JOIN QuanTriVien qtv ON nd.maNguoiDung = qtv.maNguoiDung
                           WHERE nd.tenDangNhap = @tenDangNhap AND nd.matKhau = @matKhau";
            return getDataParams(sql,
                new SqlParameter("@tenDangNhap", tenDangNhap.Trim()),
                new SqlParameter("@matKhau", matKhau));
        }

        public bool DangKyKhachHang(string hoTen, string tenDangNhap, string soDienThoai, string cccd, string bangLaiXe, string diaChi, string matKhau, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;

            if (Convert.ToInt32(executeScalarParams("SELECT COUNT(*) FROM NguoiDung WHERE tenDangNhap = @u",
                new SqlParameter("@u", tenDangNhap.Trim()))) > 0)
            {
                thongBaoLoi = "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.";
                return false;
            }

            if (Convert.ToInt32(executeScalarParams("SELECT COUNT(*) FROM KhachHang WHERE soDienThoai = @sdt",
                new SqlParameter("@sdt", soDienThoai.Trim()))) > 0)
            {
                thongBaoLoi = "Số điện thoại này đã được đăng ký.";
                return false;
            }

            if (Convert.ToInt32(executeScalarParams("SELECT COUNT(*) FROM KhachHang WHERE cccd = @cccd",
                new SqlParameter("@cccd", cccd.Trim()))) > 0)
            {
                thongBaoLoi = "Số CCCD này đã được sử dụng.";
                return false;
            }

            if (Convert.ToInt32(executeScalarParams("SELECT COUNT(*) FROM KhachHang WHERE bangLaiXe = @blx",
                new SqlParameter("@blx", bangLaiXe.Trim()))) > 0)
            {
                thongBaoLoi = "Số bằng lái xe này đã được đăng ký.";
                return false;
            }

            // Dùng Transaction đảm bảo chèn đồng thời NguoiDung và KhachHang
            using (SqlConnection conn = new SqlConnection(ChuoiKetNoi))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdND = new SqlCommand(
                            @"INSERT INTO NguoiDung (tenDangNhap, matKhau, hoTen, trangThai)
                              VALUES (@tenDangNhap, @matKhau, @hoTen, 'HOAT_DONG');
                              SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran);
                        cmdND.Parameters.AddWithValue("@tenDangNhap", tenDangNhap.Trim());
                        cmdND.Parameters.AddWithValue("@matKhau", matKhau);
                        cmdND.Parameters.AddWithValue("@hoTen", hoTen.Trim());
                        int maMoi = Convert.ToInt32(cmdND.ExecuteScalar());

                        SqlCommand cmdKH = new SqlCommand(
                            @"INSERT INTO KhachHang (maNguoiDung, soDienThoai, cccd, bangLaiXe, diaChi)
                              VALUES (@ma, @sdt, @cccd, @blx, @diaChi)", conn, tran);
                        cmdKH.Parameters.AddWithValue("@ma", maMoi);
                        cmdKH.Parameters.AddWithValue("@sdt", soDienThoai.Trim());
                        cmdKH.Parameters.AddWithValue("@cccd", cccd.Trim());
                        cmdKH.Parameters.AddWithValue("@blx", bangLaiXe.Trim());
                        cmdKH.Parameters.AddWithValue("@diaChi", string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim());
                        cmdKH.ExecuteNonQuery();

                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        thongBaoLoi = "Lỗi khi tạo tài khoản: " + ex.Message;
                        return false;
                    }
                }
            }
        }

        public DataTable LayHoSoCaNhan(int maNguoiDung)
        {
            string sql = @"SELECT nd.maNguoiDung, nd.tenDangNhap, nd.hoTen, nd.trangThai,
                                  kh.soDienThoai, kh.cccd, kh.bangLaiXe, kh.diaChi,
                                  qtv.maNhanVien
                           FROM NguoiDung nd
                           LEFT JOIN KhachHang kh ON nd.maNguoiDung = kh.maNguoiDung
                           LEFT JOIN QuanTriVien qtv ON nd.maNguoiDung = qtv.maNguoiDung
                           WHERE nd.maNguoiDung = @maNguoiDung";
            return getDataParams(sql, new SqlParameter("@maNguoiDung", maNguoiDung));
        }

        public bool CapNhatHoSoCaNhan(int maNguoiDung, string hoTen, string soDienThoai, string cccd, string bangLaiXe, string diaChi, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;

            bool coHoSoKH = LaKhachHangHopLe(maNguoiDung);
            if (coHoSoKH)
            {
                if (Convert.ToInt32(executeScalarParams(
                    "SELECT COUNT(*) FROM KhachHang WHERE soDienThoai = @sdt AND maNguoiDung <> @ma",
                    new SqlParameter("@sdt", soDienThoai.Trim()),
                    new SqlParameter("@ma", maNguoiDung))) > 0)
                {
                    thongBaoLoi = "Số điện thoại đã thuộc về tài khoản khác.";
                    return false;
                }

                if (Convert.ToInt32(executeScalarParams(
                    "SELECT COUNT(*) FROM KhachHang WHERE cccd = @cccd AND maNguoiDung <> @ma",
                    new SqlParameter("@cccd", cccd.Trim()),
                    new SqlParameter("@ma", maNguoiDung))) > 0)
                {
                    thongBaoLoi = "Số CCCD đã thuộc về tài khoản khác.";
                    return false;
                }

                if (Convert.ToInt32(executeScalarParams(
                    "SELECT COUNT(*) FROM KhachHang WHERE bangLaiXe = @blx AND maNguoiDung <> @ma",
                    new SqlParameter("@blx", bangLaiXe.Trim()),
                    new SqlParameter("@ma", maNguoiDung))) > 0)
                {
                    thongBaoLoi = "Số bằng lái xe đã thuộc về tài khoản khác.";
                    return false;
                }
            }

            executeDataParams("UPDATE NguoiDung SET hoTen = @hoTen WHERE maNguoiDung = @ma",
                new SqlParameter("@hoTen", hoTen.Trim()),
                new SqlParameter("@ma", maNguoiDung));

            if (coHoSoKH)
            {
                executeDataParams(
                    @"UPDATE KhachHang
                      SET soDienThoai = @sdt, cccd = @cccd, bangLaiXe = @blx, diaChi = @diaChi
                      WHERE maNguoiDung = @ma",
                    new SqlParameter("@sdt", soDienThoai.Trim()),
                    new SqlParameter("@cccd", cccd.Trim()),
                    new SqlParameter("@blx", bangLaiXe.Trim()),
                    new SqlParameter("@diaChi", string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi.Trim()),
                    new SqlParameter("@ma", maNguoiDung));
            }

            return true;
        }

        public bool DoiMatKhau(int maNguoiDung, string matKhauCu, string matKhauMoi, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            int hopLe = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM NguoiDung WHERE maNguoiDung = @ma AND matKhau = @cu",
                new SqlParameter("@ma", maNguoiDung),
                new SqlParameter("@cu", matKhauCu)));

            if (hopLe == 0)
            {
                thongBaoLoi = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            executeDataParams("UPDATE NguoiDung SET matKhau = @moi WHERE maNguoiDung = @ma",
                new SqlParameter("@moi", matKhauMoi),
                new SqlParameter("@ma", maNguoiDung));
            return true;
        }

        // =====================================================================
        // 6. NGHIỆP VỤ QUẢN TRỊ (ĐƠN HÀNG, KHÁCH HÀNG, ĐÁNH GIÁ, THỐNG KÊ)
        // =====================================================================

        public DataTable LayDanhSachDonHangAdmin(string tuKhoa, string trangThai)
        {
            List<string> dieuKien = new List<string>();
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                dieuKien.Add("(CAST(ddx.maDatXe AS VARCHAR(20)) = @maExact OR nd.hoTen LIKE @tuKhoa OR kh.soDienThoai LIKE @tuKhoa OR x.mauXe LIKE @tuKhoa OR x.bienSoXe LIKE @tuKhoa)");
                thamSo.Add(new SqlParameter("@maExact", tuKhoa.Trim()));
                thamSo.Add(new SqlParameter("@tuKhoa", "%" + tuKhoa.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                dieuKien.Add("ddx.trangThai = @trangThai");
                thamSo.Add(new SqlParameter("@trangThai", trangThai));
            }

            string sql = @"SELECT ddx.maDatXe, ddx.maXe, ddx.ngayTao, ddx.ngayBatDau, ddx.ngayKetThuc,
                                  ddx.tongTien, ddx.trangThai, ddx.lyDoHuy,
                                  x.mauXe, x.bienSoXe,
                                  nd.hoTen, kh.soDienThoai,
                                  tt.phuongThucThanhToan, tt.trangThai AS trangThaiThanhToan
                           FROM DonDatXe ddx
                           INNER JOIN Xe x ON ddx.maXe = x.maXe
                           INNER JOIN NguoiDung nd ON ddx.maNguoiDung = nd.maNguoiDung
                           INNER JOIN KhachHang kh ON ddx.maNguoiDung = kh.maNguoiDung
                           LEFT JOIN ThanhToan tt ON ddx.maDatXe = tt.maDatXe ";
            if (dieuKien.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", dieuKien);
            }
            sql += " ORDER BY ddx.ngayTao DESC";

            return getDataParams(sql, thamSo.ToArray());
        }

        /// <summary>
        /// Quản trị viên cập nhật trạng thái đơn (Duyệt, Giao xe, Hoàn thành, Hủy) đồng bộ với Xe và ChuyenDi.
        /// </summary>
        public bool CapNhatTrangThaiDonAdmin(int maDatXe, string trangThaiMoi, string lyDoHuy, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            DataTable dt = getDataParams(
                "SELECT maXe, trangThai, tongTien, ngayBatDau, ngayKetThuc FROM DonDatXe WHERE maDatXe = @ma",
                new SqlParameter("@ma", maDatXe));

            if (dt.Rows.Count == 0)
            {
                thongBaoLoi = "Không tìm thấy đơn đặt xe.";
                return false;
            }

            int maXe = Convert.ToInt32(dt.Rows[0]["maXe"]);
            decimal tongTien = Convert.ToDecimal(dt.Rows[0]["tongTien"]);

            if (trangThaiMoi == "DA_HUY")
            {
                if (string.IsNullOrWhiteSpace(lyDoHuy))
                {
                    thongBaoLoi = "Vui lòng nhập lý do hủy đơn.";
                    return false;
                }
                executeDataParams(
                    "UPDATE DonDatXe SET trangThai = 'DA_HUY', lyDoHuy = @lyDo WHERE maDatXe = @ma",
                    new SqlParameter("@lyDo", lyDoHuy.Trim()),
                    new SqlParameter("@ma", maDatXe));

                // Trả trạng thái xe về SAN_SANG nếu không còn đơn DANG_DI_CHUYEN khác
                CapNhatTrangThaiXeSauDon(maXe);
                return true;
            }

            executeDataParams(
                "UPDATE DonDatXe SET trangThai = @tt WHERE maDatXe = @ma",
                new SqlParameter("@tt", trangThaiMoi),
                new SqlParameter("@ma", maDatXe));

            if (trangThaiMoi == "DANG_DI_CHUYEN")
            {
                executeDataParams("UPDATE Xe SET trangThai = 'DANG_THUE' WHERE maXe = @maXe",
                    new SqlParameter("@maXe", maXe));
            }
            else if (trangThaiMoi == "DA_HOAN_THANH")
            {
                CapNhatTrangThaiXeSauDon(maXe);
                // Đảm bảo có bản ghi ChuyenDi đã hoàn thành
                LayHoacTaoChuyenDi(maDatXe);

                // Đảm bảo ghi nhận đã thanh toán khi hoàn thành đơn
                int coTT = Convert.ToInt32(executeScalarParams(
                    "SELECT COUNT(*) FROM ThanhToan WHERE maDatXe = @ma",
                    new SqlParameter("@ma", maDatXe)));
                if (coTT > 0)
                {
                    executeDataParams(
                        "UPDATE ThanhToan SET trangThai = 'DA_THANH_TOAN', ngayThanhToan = ISNULL(ngayThanhToan, GETDATE()) WHERE maDatXe = @ma",
                        new SqlParameter("@ma", maDatXe));
                }
                else
                {
                    executeDataParams(
                        "INSERT INTO ThanhToan (maDatXe, soTien, phuongThucThanhToan, trangThai, ngayThanhToan) VALUES (@ma, @tien, 'TIEN_MAT', 'DA_THANH_TOAN', GETDATE())",
                        new SqlParameter("@ma", maDatXe),
                        new SqlParameter("@tien", tongTien));
                }
            }

            return true;
        }

        private void CapNhatTrangThaiXeSauDon(int maXe)
        {
            int dangDi = Convert.ToInt32(executeScalarParams(
                "SELECT COUNT(*) FROM DonDatXe WHERE maXe = @maXe AND trangThai = 'DANG_DI_CHUYEN'",
                new SqlParameter("@maXe", maXe)));
            if (dangDi == 0)
            {
                executeDataParams("UPDATE Xe SET trangThai = 'SAN_SANG' WHERE maXe = @maXe AND trangThai = 'DANG_THUE'",
                    new SqlParameter("@maXe", maXe));
            }
        }

        public DataTable LayDanhSachKhachHangAdmin(string tuKhoa, string trangThai)
        {
            List<string> dieuKien = new List<string>();
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                dieuKien.Add("(nd.hoTen LIKE @tuKhoa OR nd.tenDangNhap LIKE @tuKhoa OR kh.soDienThoai LIKE @tuKhoa OR kh.cccd LIKE @tuKhoa)");
                thamSo.Add(new SqlParameter("@tuKhoa", "%" + tuKhoa.Trim() + "%"));
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                dieuKien.Add("nd.trangThai = @trangThai");
                thamSo.Add(new SqlParameter("@trangThai", trangThai));
            }

            string sql = @"SELECT nd.maNguoiDung, nd.tenDangNhap, nd.hoTen, nd.trangThai, nd.lyDoKhoa, nd.ngayKhoa,
                                  kh.soDienThoai, kh.cccd, kh.bangLaiXe, kh.diaChi,
                                  ISNULL(tk.soDonThue, 0) AS soDonThue
                           FROM KhachHang kh
                           INNER JOIN NguoiDung nd ON kh.maNguoiDung = nd.maNguoiDung
                           LEFT JOIN (
                               SELECT maNguoiDung, COUNT(*) AS soDonThue
                               FROM DonDatXe
                               GROUP BY maNguoiDung
                           ) tk ON tk.maNguoiDung = nd.maNguoiDung ";
            if (dieuKien.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", dieuKien);
            }
            sql += " ORDER BY nd.maNguoiDung DESC";

            return getDataParams(sql, thamSo.ToArray());
        }

        public DataTable LayNhatKyKhoaTaiKhoan(int maKhachHang)
        {
            string sql = @"SELECT nk.maNhatKy, nk.hanhDong, nk.lyDo, nk.thoiGian, nd.hoTen AS tenQuanTri
                           FROM NhatKyKhoaTaiKhoan nk
                           INNER JOIN NguoiDung nd ON nk.maQuanTri = nd.maNguoiDung
                           WHERE nk.maKhachHang = @maKH
                           ORDER BY nk.thoiGian DESC";
            return getDataParams(sql, new SqlParameter("@maKH", maKhachHang));
        }

        public bool KhoaMoKhoaTaiKhoan(int maKhachHang, int maQuanTri, bool khoaTaiKhoan, string lyDo, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                thongBaoLoi = "Vui lòng nhập lý do " + (khoaTaiKhoan ? "khóa" : "mở khóa") + " tài khoản.";
                return false;
            }

            if (khoaTaiKhoan)
            {
                executeDataParams(
                    "UPDATE NguoiDung SET trangThai = 'BI_KHOA', lyDoKhoa = @lyDo, ngayKhoa = GETDATE() WHERE maNguoiDung = @maKH",
                    new SqlParameter("@lyDo", lyDo.Trim()),
                    new SqlParameter("@maKH", maKhachHang));
            }
            else
            {
                executeDataParams(
                    "UPDATE NguoiDung SET trangThai = 'HOAT_DONG', lyDoKhoa = NULL, ngayKhoa = NULL WHERE maNguoiDung = @maKH",
                    new SqlParameter("@maKH", maKhachHang));
            }

            executeDataParams(
                @"INSERT INTO NhatKyKhoaTaiKhoan (maKhachHang, maQuanTri, hanhDong, lyDo, thoiGian)
                  VALUES (@maKH, @maQT, @hanhDong, @lyDo, GETDATE())",
                new SqlParameter("@maKH", maKhachHang),
                new SqlParameter("@maQT", maQuanTri),
                new SqlParameter("@hanhDong", khoaTaiKhoan ? "KHOA" : "MO_KHOA"),
                new SqlParameter("@lyDo", lyDo.Trim()));

            return true;
        }

        public DataTable LayDanhSachDanhGiaAdmin(string trangThai, int? soSao)
        {
            List<string> dieuKien = new List<string>();
            List<SqlParameter> thamSo = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                dieuKien.Add("dg.trangThai = @trangThai");
                thamSo.Add(new SqlParameter("@trangThai", trangThai));
            }

            if (soSao.HasValue && soSao.Value >= 1 && soSao.Value <= 5)
            {
                dieuKien.Add("dg.soSao = @soSao");
                thamSo.Add(new SqlParameter("@soSao", soSao.Value));
            }

            string sql = @"SELECT dg.maDanhGia, dg.soSao, dg.binhLuan, dg.ngayTao, dg.trangThai,
                                  nd.hoTen AS tenKhachHang,
                                  x.mauXe, x.bienSoXe, ddx.maDatXe
                           FROM DanhGia dg
                           INNER JOIN NguoiDung nd ON dg.maNguoiDung = nd.maNguoiDung
                           INNER JOIN ChuyenDi cd ON dg.maChuyenDi = cd.maChuyenDi
                           INNER JOIN DonDatXe ddx ON cd.maDatXe = ddx.maDatXe
                           INNER JOIN Xe x ON ddx.maXe = x.maXe ";
            if (dieuKien.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", dieuKien);
            }
            sql += " ORDER BY dg.ngayTao DESC";

            return getDataParams(sql, thamSo.ToArray());
        }

        public int DoiTrangThaiDanhGia(int maDanhGia, string trangThaiMoi)
        {
            return executeDataParams(
                "UPDATE DanhGia SET trangThai = @tt WHERE maDanhGia = @ma",
                new SqlParameter("@tt", trangThaiMoi),
                new SqlParameter("@ma", maDanhGia));
        }

        public DataTable LayThongKeTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT
                               (SELECT ISNULL(SUM(soTien), 0) FROM ThanhToan
                                WHERE trangThai = 'DA_THANH_TOAN'
                                  AND ngayThanhToan >= @tuNgay AND ngayThanhToan < @denNgay) AS tongDoanhThu,
                               (SELECT COUNT(*) FROM DonDatXe
                                WHERE ngayTao >= @tuNgay AND ngayTao < @denNgay) AS tongDonHang,
                               (SELECT COUNT(*) FROM DonDatXe
                                WHERE trangThai = 'DA_HOAN_THANH'
                                  AND ngayTao >= @tuNgay AND ngayTao < @denNgay) AS donHoanThanh,
                               (SELECT COUNT(*) FROM Xe) AS tongXe,
                               (SELECT COUNT(*) FROM KhachHang) AS tongKhachHang";
            return getDataParams(sql,
                new SqlParameter("@tuNgay", tuNgay),
                new SqlParameter("@denNgay", denNgay));
        }

        public DataTable LayDoanhThuTheoThang(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT YEAR(ngayThanhToan) AS nam,
                                  MONTH(ngayThanhToan) AS thang,
                                  ISNULL(SUM(soTien), 0) AS doanhThu,
                                  COUNT(*) AS soGiaoDich
                           FROM ThanhToan
                           WHERE trangThai = 'DA_THANH_TOAN'
                             AND ngayThanhToan IS NOT NULL
                             AND ngayThanhToan >= @tuNgay
                             AND ngayThanhToan < @denNgay
                           GROUP BY YEAR(ngayThanhToan), MONTH(ngayThanhToan)
                           ORDER BY nam ASC, thang ASC";
            return getDataParams(sql,
                new SqlParameter("@tuNgay", tuNgay),
                new SqlParameter("@denNgay", denNgay));
        }

        public DataTable LaySoDonTheoTrangThai(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT trangThai, COUNT(*) AS soLuong
                           FROM DonDatXe
                           WHERE ngayTao >= @tuNgay AND ngayTao < @denNgay
                           GROUP BY trangThai";
            return getDataParams(sql,
                new SqlParameter("@tuNgay", tuNgay),
                new SqlParameter("@denNgay", denNgay));
        }

        public DataTable LayXeThueNhieuNhat(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT TOP 10 x.maXe, x.mauXe, x.bienSoXe, x.hangXe,
                                  COUNT(ddx.maDatXe) AS soLuotThue,
                                  ISNULL(SUM(ddx.tongTien), 0) AS tongDoanhThu
                           FROM Xe x
                           INNER JOIN DonDatXe ddx ON x.maXe = ddx.maXe
                           WHERE ddx.trangThai <> 'DA_HUY'
                             AND ddx.ngayTao >= @tuNgay AND ddx.ngayTao < @denNgay
                           GROUP BY x.maXe, x.mauXe, x.bienSoXe, x.hangXe
                           ORDER BY soLuotThue DESC, tongDoanhThu DESC";
            return getDataParams(sql,
                new SqlParameter("@tuNgay", tuNgay),
                new SqlParameter("@denNgay", denNgay));
        }

        public int LuuBaoCao(int maNhanVienTao, string loaiBaoCao)
        {
            string sql = @"INSERT INTO BaoCao (maNhanVienTao, loaiBaoCao, ngayTao)
                           VALUES (@maNV, @loaiBaoCao, GETDATE())";
            return executeDataParams(sql,
                new SqlParameter("@maNV", maNhanVienTao),
                new SqlParameter("@loaiBaoCao", loaiBaoCao.Trim()));
        }

        /// <summary>
        /// Gộp toàn bộ 5 truy vấn của trang AdminThongKe thành 1 lần kết nối CSDL duy nhất.
        /// Tables[0]: Tổng quan | Tables[1]: Doanh thu theo tháng | Tables[2]: Đơn theo trạng thái
        /// Tables[3]: Top xe thuê nhiều | Tables[4]: Báo cáo đã lưu
        /// </summary>
        public DataSet LayToanBoThongKeAdmin(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT
                    (SELECT ISNULL(SUM(soTien), 0) FROM ThanhToan
                     WHERE trangThai = 'DA_THANH_TOAN'
                       AND ngayThanhToan >= @tuNgay AND ngayThanhToan < @denNgay) AS tongDoanhThu,
                    (SELECT COUNT(*) FROM DonDatXe
                     WHERE ngayTao >= @tuNgay AND ngayTao < @denNgay) AS tongDonHang,
                    (SELECT COUNT(*) FROM DonDatXe
                     WHERE trangThai = 'DA_HOAN_THANH'
                       AND ngayTao >= @tuNgay AND ngayTao < @denNgay) AS donHoanThanh,
                    (SELECT COUNT(*) FROM Xe) AS tongXe,
                    (SELECT COUNT(*) FROM KhachHang) AS tongKhachHang;

                SELECT YEAR(ngayThanhToan) AS nam,
                       MONTH(ngayThanhToan) AS thang,
                       ISNULL(SUM(soTien), 0) AS doanhThu,
                       COUNT(*) AS soGiaoDich
                FROM ThanhToan
                WHERE trangThai = 'DA_THANH_TOAN'
                  AND ngayThanhToan IS NOT NULL
                  AND ngayThanhToan >= @tuNgay
                  AND ngayThanhToan < @denNgay
                GROUP BY YEAR(ngayThanhToan), MONTH(ngayThanhToan)
                ORDER BY nam ASC, thang ASC;

                SELECT trangThai, COUNT(*) AS soLuong
                FROM DonDatXe
                WHERE ngayTao >= @tuNgay AND ngayTao < @denNgay
                GROUP BY trangThai;

                SELECT TOP 10 x.maXe, x.mauXe, x.bienSoXe, x.hangXe,
                       COUNT(ddx.maDatXe) AS soLuotThue,
                       ISNULL(SUM(ddx.tongTien), 0) AS tongDoanhThu
                FROM Xe x
                INNER JOIN DonDatXe ddx ON x.maXe = ddx.maXe
                WHERE ddx.trangThai <> 'DA_HUY'
                  AND ddx.ngayTao >= @tuNgay AND ddx.ngayTao < @denNgay
                GROUP BY x.maXe, x.mauXe, x.bienSoXe, x.hangXe
                ORDER BY soLuotThue DESC, tongDoanhThu DESC;

                SELECT TOP 20 bc.maBaoCao, bc.loaiBaoCao, bc.ngayTao,
                       nd.hoTen AS tenNhanVien, qtv.maNhanVien
                FROM BaoCao bc
                INNER JOIN QuanTriVien qtv ON bc.maNhanVienTao = qtv.maNguoiDung
                INNER JOIN NguoiDung nd ON qtv.maNguoiDung = nd.maNguoiDung
                ORDER BY bc.ngayTao DESC;";

            return getDataSetParams(sql,
                new SqlParameter("@tuNgay", tuNgay),
                new SqlParameter("@denNgay", denNgay));
        }

        public DataTable LayDanhSachBaoCaoDaLuu()
        {
            string sql = @"SELECT TOP 20 bc.maBaoCao, bc.loaiBaoCao, bc.ngayTao,
                                  nd.hoTen AS tenNhanVien, qtv.maNhanVien
                           FROM BaoCao bc
                           INNER JOIN QuanTriVien qtv ON bc.maNhanVienTao = qtv.maNguoiDung
                           INNER JOIN NguoiDung nd ON qtv.maNguoiDung = nd.maNguoiDung
                           ORDER BY bc.ngayTao DESC";
            return getDataParams(sql);
        }

        // =====================================================================
        // 7. NGHIỆP VỤ TRỢ LÝ AI (LƯU & TẢI LỊCH SỬ TỪ TroLyAI_LichSu)
        // =====================================================================

        /// <summary>
        /// Lưu cặp tin nhắn - phản hồi vào bảng TroLyAI_LichSu (khách vãng lai lưu maNguoiDung = NULL).
        /// </summary>
        public int LuuLichSuTroLyAI(int? maNguoiDung, string tinNhan, string phanHoi)
        {
            return LuuLichSuTroLyAI(maNguoiDung, tinNhan, phanHoi, false, null);
        }

        /// <summary>
        /// Lưu lịch sử AI có hỗ trợ cờ câu hỏi chưa trả lời được và SĐT khách để lại gọi lại.
        /// Tự tương thích an toàn kể cả khi CSDL chưa chạy lệnh ALTER TABLE TroLyAI_LichSu.
        /// </summary>
        public int LuuLichSuTroLyAI(int? maNguoiDung, string tinNhan, string phanHoi, bool chuaTraLoiDuoc, string soDienThoaiLienHe)
        {
            object ndParam = maNguoiDung.HasValue && maNguoiDung.Value > 0 ? (object)maNguoiDung.Value : DBNull.Value;
            object phParam = string.IsNullOrWhiteSpace(phanHoi) ? (object)DBNull.Value : phanHoi.Trim();
            object sdtParam = string.IsNullOrWhiteSpace(soDienThoaiLienHe) ? (object)DBNull.Value : soDienThoaiLienHe.Trim();

            try
            {
                string sqlMoRong = @"INSERT INTO TroLyAI_LichSu (maNguoiDung, tinNhan, phanHoi, thoiGianTao, chuaTraLoiDuoc, soDienThoaiLienHe)
                                     VALUES (@maND, @tinNhan, @phanHoi, GETDATE(), @chuaTL, @sdt)";
                return executeDataParams(sqlMoRong,
                    new SqlParameter("@maND", ndParam),
                    new SqlParameter("@tinNhan", tinNhan.Trim()),
                    new SqlParameter("@phanHoi", phParam),
                    new SqlParameter("@chuaTL", chuaTraLoiDuoc),
                    new SqlParameter("@sdt", sdtParam));
            }
            catch
            {
                // Dự phòng khi DB chưa thêm 2 cột mới: lưu vào cấu trúc bảng gốc
                string noiDungGoc = string.IsNullOrWhiteSpace(soDienThoaiLienHe)
                    ? tinNhan.Trim()
                    : tinNhan.Trim() + " [SĐT gọi lại: " + soDienThoaiLienHe.Trim() + "]";
                string sqlGoc = @"INSERT INTO TroLyAI_LichSu (maNguoiDung, tinNhan, phanHoi, thoiGianTao)
                                  VALUES (@maND, @tinNhan, @phanHoi, GETDATE())";
                return executeDataParams(sqlGoc,
                    new SqlParameter("@maND", ndParam),
                    new SqlParameter("@tinNhan", noiDungGoc),
                    new SqlParameter("@phanHoi", phParam));
            }
        }

        /// <summary>
        /// Lấy lịch sử hội thoại gần nhất của khách hàng đã đăng nhập (sắp xếp từ cũ đến mới).
        /// </summary>
        public DataTable LayLichSuTroLyAI(int maNguoiDung, int soDong)
        {
            string sql = @"SELECT maCuocTroChuyen, tinNhan, phanHoi, thoiGianTao
                           FROM (
                               SELECT TOP (@soDong) maCuocTroChuyen, tinNhan, phanHoi, thoiGianTao
                               FROM TroLyAI_LichSu
                               WHERE maNguoiDung = @maND
                               ORDER BY thoiGianTao DESC, maCuocTroChuyen DESC
                           ) AS t
                           ORDER BY thoiGianTao ASC, maCuocTroChuyen ASC";
            return getDataParams(sql,
                new SqlParameter("@soDong", soDong),
                new SqlParameter("@maND", maNguoiDung));
        }

        /// <summary>
        /// Lấy danh sách xe kèm điểm đánh giá trung bình và số lượt thuê phục vụ Trợ lý AI.
        /// </summary>
        public DataTable LayDanhSachXeChoAI()
        {
            string sql = @"SELECT x.maXe, x.bienSoXe, x.mauXe, x.giaThue, x.trangThai, x.hangXe, x.soCho, x.hinhAnh, x.moTa,
                                  ISNULL(luot.soLuotThue, 0) AS soLuotThue,
                                  ISNULL(dg.diemTB, 0) AS diemTB,
                                  ISNULL(dg.soDanhGia, 0) AS soDanhGia
                           FROM Xe x
                           LEFT JOIN (
                               SELECT maXe, COUNT(*) AS soLuotThue
                               FROM DonDatXe
                               WHERE trangThai <> 'DA_HUY'
                               GROUP BY maXe
                           ) luot ON luot.maXe = x.maXe
                           LEFT JOIN (
                               SELECT ddx.maXe,
                                      AVG(CAST(d.soSao AS FLOAT)) AS diemTB,
                                      COUNT(*) AS soDanhGia
                               FROM DanhGia d
                               INNER JOIN ChuyenDi cd ON d.maChuyenDi = cd.maChuyenDi
                               INNER JOIN DonDatXe ddx ON cd.maDatXe = ddx.maDatXe
                               WHERE d.trangThai = 'HIEN_THI'
                               GROUP BY ddx.maXe
                           ) dg ON dg.maXe = x.maXe
                           ORDER BY CASE WHEN x.trangThai = 'SAN_SANG' THEN 0 WHEN x.trangThai = 'DANG_THUE' THEN 1 ELSE 2 END, x.giaThue ASC";
            return getDataParams(sql);
        }

        /// <summary>
        /// Kiểm tra xe có bị bận trong một ngày cụ thể hay không (dựa trên DonDatXe hiệu lực).
        /// </summary>
        public DataTable LayLichDatXeTrongNgay(int maXe, DateTime ngayKiemTra)
        {
            return LayLichDatXeTheoKhoang(maXe, ngayKiemTra.Date, ngayKiemTra.Date.AddDays(1));
        }

        /// <summary>
        /// Kiểm tra các đơn hiệu lực bị trùng lịch của 1 xe trong cả khoảng thời gian nhận - trả.
        /// </summary>
        public DataTable LayLichDatXeTheoKhoang(int maXe, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string sql = @"SELECT maDatXe, ngayBatDau, ngayKetThuc, trangThai
                           FROM DonDatXe
                           WHERE maXe = @maXe
                             AND trangThai IN ('CHO_THANH_TOAN', 'DA_XAC_NHAN', 'DANG_DI_CHUYEN')
                             AND ngayBatDau < @ngayKetThuc
                             AND ngayKetThuc > @ngayBatDau
                           ORDER BY ngayBatDau ASC";
            return getDataParams(sql,
                new SqlParameter("@maXe", maXe),
                new SqlParameter("@ngayBatDau", ngayBatDau),
                new SqlParameter("@ngayKetThuc", ngayKetThuc));
        }

        /// <summary>
        /// Lấy danh sách tất cả maXe đang bị trùng lịch trong một khoảng thời gian (chỉ 1 truy vấn duy nhất).
        /// </summary>
        public HashSet<int> LayTapMaXeBanTrongKhoang(DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            HashSet<int> ketQua = new HashSet<int>();
            string sql = @"SELECT DISTINCT maXe
                           FROM DonDatXe
                           WHERE trangThai IN ('CHO_THANH_TOAN', 'DA_XAC_NHAN', 'DANG_DI_CHUYEN')
                             AND ngayBatDau < @ngayKetThuc
                             AND ngayKetThuc > @ngayBatDau";
            DataTable dt = getDataParams(sql,
                new SqlParameter("@ngayBatDau", ngayBatDau),
                new SqlParameter("@ngayKetThuc", ngayKetThuc));
            foreach (DataRow r in dt.Rows)
            {
                ketQua.Add(Convert.ToInt32(r["maXe"]));
            }
            return ketQua;
        }
    }
}
