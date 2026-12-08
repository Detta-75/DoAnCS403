using System;
using System.Data;
using System.Globalization;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class DatXe : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Bắt buộc đăng nhập mới được đặt xe
            PhanQuyen.YeuCauDangNhap();

            if (!IsPostBack)
            {
                NapThongTinXe();
            }
        }

        private void NapThongTinXe()
        {
            int maXe;
            if (!int.TryParse(Request.QueryString["maXe"], out maXe) || maXe <= 0)
            {
                HienThiLoi("Thiếu mã xe cần đặt. Vui lòng chọn xe từ trang chủ.");
                pnlFormDatXe.Visible = false;
                return;
            }

            DataTable dt = xuLy.LayChiTietXe(maXe);
            if (dt.Rows.Count == 0)
            {
                HienThiLoi("Không tìm thấy xe trong hệ thống.");
                pnlFormDatXe.Visible = false;
                return;
            }

            DataRow r = dt.Rows[0];
            if (r["trangThai"].ToString() != "SAN_SANG")
            {
                HienThiLoi("Xe hiện đang ở trạng thái " + XuLy.TenTrangThaiXe(r["trangThai"].ToString()) + ", không thể đặt lúc này.");
                pnlFormDatXe.Visible = false;
                return;
            }

            decimal giaThue = Convert.ToDecimal(r["giaThue"]);
            hfMaXe.Value = maXe.ToString();
            hfGiaThue.Value = giaThue.ToString(CultureInfo.InvariantCulture);

            litTenXe.Text = HttpUtility.HtmlEncode(r["mauXe"].ToString());
            litBienSo.Text = HttpUtility.HtmlEncode(r["bienSoXe"].ToString());
            litGiaNgay.Text = XuLy.DinhDangTien(giaThue);
            litTongTienBanDau.Text = XuLy.DinhDangTien(giaThue);
            lnkQuayLaiXe.NavigateUrl = "~/KH/ChiTietXe.aspx?maXe=" + maXe;

            // Ưu tiên lấy ngày nhận/trả truyền từ nút "Đặt ngay" trong Trợ lý AI; nếu không có thì gợi ý mặc định
            DateTime macDinhNhan = DateTime.Now.AddHours(2);
            DateTime macDinhTra = macDinhNhan.AddDays(1);

            string[] dinhDangIso = { "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd" };
            DateTime qNhan, qTra;
            if (!string.IsNullOrEmpty(Request.QueryString["ngayNhan"]) &&
                DateTime.TryParseExact(Request.QueryString["ngayNhan"], dinhDangIso, CultureInfo.InvariantCulture, DateTimeStyles.None, out qNhan) &&
                qNhan >= DateTime.Now.AddMinutes(-10))
            {
                macDinhNhan = qNhan;
                if (!string.IsNullOrEmpty(Request.QueryString["ngayTra"]) &&
                    DateTime.TryParseExact(Request.QueryString["ngayTra"], dinhDangIso, CultureInfo.InvariantCulture, DateTimeStyles.None, out qTra) &&
                    qTra > qNhan.AddHours(1))
                {
                    macDinhTra = qTra;
                }
                else
                {
                    macDinhTra = macDinhNhan.AddDays(1);
                }
            }

            txtNgayNhan.Text = macDinhNhan.ToString("yyyy-MM-ddTHH:mm");
            txtNgayTra.Text = macDinhTra.ToString("yyyy-MM-ddTHH:mm");
        }

        protected void btnXacNhanDatXe_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;

            int maNguoiDung = PhanQuyen.LayMaNguoiDung();
            if (!xuLy.LaKhachHangHopLe(maNguoiDung))
            {
                HienThiLoi("Tài khoản hiện tại không có hồ sơ khách hàng (ví dụ tài khoản quản trị). Vui lòng đăng nhập bằng tài khoản khách hàng để đặt xe.");
                return;
            }

            int maXe;
            if (!int.TryParse(hfMaXe.Value, out maXe) || maXe <= 0)
            {
                HienThiLoi("Dữ liệu xe không hợp lệ.");
                return;
            }

            string[] dinhDangNgay = { "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm" };
            DateTime ngayNhan, ngayTra;
            bool hopLeNhan = DateTime.TryParseExact(txtNgayNhan.Text.Trim(), dinhDangNgay, CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayNhan)
                || DateTime.TryParse(txtNgayNhan.Text, out ngayNhan);
            bool hopLeTra = DateTime.TryParseExact(txtNgayTra.Text.Trim(), dinhDangNgay, CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayTra)
                || DateTime.TryParse(txtNgayTra.Text, out ngayTra);

            if (!hopLeNhan || !hopLeTra)
            {
                HienThiLoi("Vui lòng nhập đầy đủ và đúng định dạng ngày giờ nhận, trả xe.");
                return;
            }

            if (ngayNhan < DateTime.Now.AddMinutes(-10))
            {
                HienThiLoi("Thời gian nhận xe không được nằm trong quá khứ.");
                return;
            }

            TimeSpan khoangThoiGian = ngayTra - ngayNhan;
            if (khoangThoiGian.TotalHours < 1)
            {
                HienThiLoi("Thời gian trả xe phải sau thời gian nhận xe ít nhất 1 giờ.");
                return;
            }

            // Lấy lại giá thuê từ DB để đảm bảo tính chính xác ở phía server
            DataTable dtXe = xuLy.LayChiTietXe(maXe);
            if (dtXe.Rows.Count == 0 || dtXe.Rows[0]["trangThai"].ToString() != "SAN_SANG")
            {
                HienThiLoi("Xe không còn ở trạng thái sẵn sàng. Vui lòng chọn xe khác.");
                return;
            }

            if (xuLy.KiemTraTrungLichXe(maXe, ngayNhan, ngayTra))
            {
                HienThiLoi("Xe đã có đơn đặt trùng trong khoảng thời gian bạn chọn. Vui lòng chọn thời gian khác.");
                return;
            }

            decimal giaThue = Convert.ToDecimal(dtXe.Rows[0]["giaThue"]);
            int soNgay = Math.Max(1, (int)Math.Ceiling(khoangThoiGian.TotalDays));
            decimal tongTien = soNgay * giaThue;

            try
            {
                int maDatXe = xuLy.TaoDonDatXe(maNguoiDung, maXe, ngayNhan, ngayTra, tongTien);
                Response.Redirect("~/KH/ThanhToan.aspx?maDatXe=" + maDatXe);
            }
            catch (Exception ex)
            {
                HienThiLoi("Không thể tạo đơn đặt xe: " + ex.Message);
            }
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
