using System;
using System.Web;

namespace HeThongDatXeOto
{
    /// <summary>
    /// Lớp quản lý phiên đăng nhập và phân quyền khách hàng / quản trị viên bằng Session.
    /// Quyền quản trị được xác định từ bảng QuanTriVien (không so sánh theo tên đăng nhập).
    /// </summary>
    public static class PhanQuyen
    {
        private const string KEY_MA_NGUOI_DUNG = "DKD_MaNguoiDung";
        private const string KEY_TEN_DANG_NHAP = "DKD_TenDangNhap";
        private const string KEY_HO_TEN = "DKD_HoTen";
        private const string KEY_LA_ADMIN = "DKD_LaAdmin";

        /// <summary>
        /// Lưu thông tin phiên đăng nhập vào Session sau khi xác thực thành công.
        /// </summary>
        public static void LuuDangNhap(int maNguoiDung, string tenDangNhap, string hoTen, bool laAdmin)
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return;

            ctx.Session[KEY_MA_NGUOI_DUNG] = maNguoiDung;
            ctx.Session[KEY_TEN_DANG_NHAP] = tenDangNhap;
            ctx.Session[KEY_HO_TEN] = hoTen;
            ctx.Session[KEY_LA_ADMIN] = laAdmin;
        }

        /// <summary>
        /// Xóa toàn bộ dữ liệu đăng nhập hiện tại của người dùng.
        /// </summary>
        public static void DangXuat()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return;

            ctx.Session.Remove(KEY_MA_NGUOI_DUNG);
            ctx.Session.Remove(KEY_TEN_DANG_NHAP);
            ctx.Session.Remove(KEY_HO_TEN);
            ctx.Session.Remove(KEY_LA_ADMIN);
            ctx.Session.Abandon();
        }

        /// <summary>
        /// Kiểm tra người dùng hiện tại đã đăng nhập hay chưa.
        /// </summary>
        public static bool DaDangNhap()
        {
            HttpContext ctx = HttpContext.Current;
            return ctx != null && ctx.Session != null && ctx.Session[KEY_MA_NGUOI_DUNG] != null;
        }

        /// <summary>
        /// Kiểm tra người dùng hiện tại có phải quản trị viên (có bản ghi trong QuanTriVien) hay không.
        /// </summary>
        public static bool LaAdmin()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null || ctx.Session[KEY_LA_ADMIN] == null)
            {
                return false;
            }
            return Convert.ToBoolean(ctx.Session[KEY_LA_ADMIN]);
        }

        /// <summary>
        /// Lấy mã người dùng hiện tại (trả về 0 nếu chưa đăng nhập).
        /// </summary>
        public static int LayMaNguoiDung()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null || ctx.Session[KEY_MA_NGUOI_DUNG] == null)
            {
                return 0;
            }
            return Convert.ToInt32(ctx.Session[KEY_MA_NGUOI_DUNG]);
        }

        /// <summary>
        /// Lấy họ tên người dùng hiện tại để hiển thị trên thanh điều hướng.
        /// </summary>
        public static string LayHoTen()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null || ctx.Session[KEY_HO_TEN] == null)
            {
                return string.Empty;
            }
            return ctx.Session[KEY_HO_TEN].ToString();
        }

        /// <summary>
        /// Lấy tên đăng nhập của người dùng hiện tại.
        /// </summary>
        public static string LayTenDangNhap()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null || ctx.Session[KEY_TEN_DANG_NHAP] == null)
            {
                return string.Empty;
            }
            return ctx.Session[KEY_TEN_DANG_NHAP].ToString();
        }

        /// <summary>
        /// Bắt buộc phải đăng nhập; nếu chưa sẽ chuyển hướng về trang DangNhap kèm đường dẫn quay lại.
        /// </summary>
        public static void YeuCauDangNhap()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null) return;

            if (!DaDangNhap())
            {
                string returnUrl = HttpUtility.UrlEncode(ctx.Request.RawUrl);
                ctx.Response.Redirect("~/KH/DangNhap.aspx?returnUrl=" + returnUrl, true);
            }
        }

        /// <summary>
        /// Bắt buộc phải có quyền quản trị viên; nếu chưa đăng nhập chuyển về DangNhap, nếu không phải admin chuyển về TrangChu.
        /// </summary>
        public static void YeuCauAdmin()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null) return;

            if (!DaDangNhap())
            {
                string returnUrl = HttpUtility.UrlEncode(ctx.Request.RawUrl);
                ctx.Response.Redirect("~/KH/DangNhap.aspx?returnUrl=" + returnUrl, true);
                return;
            }

            if (!LaAdmin())
            {
                ctx.Response.Redirect("~/KH/TrangChu.aspx", true);
            }
        }
    }
}
