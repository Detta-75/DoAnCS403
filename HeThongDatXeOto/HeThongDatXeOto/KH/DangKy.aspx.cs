using System;
using System.Text.RegularExpressions;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class DangKy : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && PhanQuyen.DaDangNhap())
            {
                Response.Redirect("~/KH/TrangChu.aspx");
            }
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            string hoTen = txtHoTen.Text.Trim();
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string bangLai = txtBangLaiXe.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string nhapLai = txtNhapLaiMatKhau.Text;

            // Kiểm tra dữ liệu đầu vào phía server
            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(tenDangNhap) ||
                string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(cccd) ||
                string.IsNullOrEmpty(bangLai) || string.IsNullOrEmpty(matKhau))
            {
                HienThiLoi("Vui lòng nhập đầy đủ tất cả các trường có dấu sao (*).");
                return;
            }

            if (!Regex.IsMatch(tenDangNhap, @"^[a-zA-Z0-9_]{4,30}$"))
            {
                HienThiLoi("Tên đăng nhập chỉ gồm chữ không dấu, số hoặc dấu gạch dưới (4–30 ký tự).");
                return;
            }

            if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
            {
                HienThiLoi("Số điện thoại không hợp lệ (gồm 10–11 chữ số, bắt đầu bằng số 0).");
                return;
            }

            if (!Regex.IsMatch(cccd, @"^[0-9]{9,12}$"))
            {
                HienThiLoi("Số CCCD không hợp lệ (gồm 9–12 chữ số).");
                return;
            }

            if (bangLai.Length < 6)
            {
                HienThiLoi("Số bằng lái xe phải có ít nhất 6 ký tự.");
                return;
            }

            if (matKhau.Length < 6)
            {
                HienThiLoi("Mật khẩu phải có ít nhất 6 ký tự.");
                return;
            }

            if (matKhau != nhapLai)
            {
                HienThiLoi("Mật khẩu nhập lại không khớp.");
                return;
            }

            string thongBaoLoi;
            if (xuLy.DangKyKhachHang(hoTen, tenDangNhap, sdt, cccd, bangLai, diaChi, matKhau, out thongBaoLoi))
            {
                pnlThanhCong.Visible = true;
                XoaTrangForm();
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        private void XoaTrangForm()
        {
            txtHoTen.Text = string.Empty;
            txtTenDangNhap.Text = string.Empty;
            txtSoDienThoai.Text = string.Empty;
            txtCCCD.Text = string.Empty;
            txtBangLaiXe.Text = string.Empty;
            txtDiaChi.Text = string.Empty;
            txtMatKhau.Text = string.Empty;
            txtNhapLaiMatKhau.Text = string.Empty;
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
