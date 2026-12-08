using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class HoSoCaNhan : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            PhanQuyen.YeuCauDangNhap();

            if (!IsPostBack)
            {
                TaiHoSo();
            }
        }

        private void TaiHoSo()
        {
            DataTable dt = xuLy.LayHoSoCaNhan(PhanQuyen.LayMaNguoiDung());
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            txtTenDangNhap.Text = r["tenDangNhap"].ToString();
            txtHoTen.Text = r["hoTen"].ToString();

            bool laKhach = r["soDienThoai"] != DBNull.Value;
            pnlThongTinKhachHang.Visible = laKhach;

            if (laKhach)
            {
                txtSoDienThoai.Text = Convert.ToString(r["soDienThoai"]);
                txtCCCD.Text = Convert.ToString(r["cccd"]);
                txtBangLaiXe.Text = Convert.ToString(r["bangLaiXe"]);
                txtDiaChi.Text = Convert.ToString(r["diaChi"]);
            }
        }

        protected void btnLuuHoSo_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            string hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrEmpty(hoTen))
            {
                HienThiLoi("Họ và tên không được để trống.");
                return;
            }

            string sdt = txtSoDienThoai.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string bangLai = txtBangLaiXe.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (pnlThongTinKhachHang.Visible)
            {
                if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
                {
                    HienThiLoi("Số điện thoại không hợp lệ (10–11 chữ số, bắt đầu bằng 0).");
                    return;
                }
                if (!Regex.IsMatch(cccd, @"^[0-9]{9,12}$"))
                {
                    HienThiLoi("Số CCCD không hợp lệ (9–12 chữ số).");
                    return;
                }
                if (bangLai.Length < 6)
                {
                    HienThiLoi("Số bằng lái xe phải có ít nhất 6 ký tự.");
                    return;
                }
            }

            string thongBaoLoi;
            int maND = PhanQuyen.LayMaNguoiDung();
            if (xuLy.CapNhatHoSoCaNhan(maND, hoTen, sdt, cccd, bangLai, diaChi, out thongBaoLoi))
            {
                // Đồng bộ họ tên mới vào Session để header hiển thị đúng ngay lập tức
                PhanQuyen.LuuDangNhap(maND, PhanQuyen.LayTenDangNhap(), hoTen, PhanQuyen.LaAdmin());
                HienThiThanhCong("Đã cập nhật thông tin hồ sơ cá nhân thành công.");
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        protected void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            string mkCu = txtMatKhauCu.Text;
            string mkMoi = txtMatKhauMoi.Text;
            string xacNhan = txtXacNhanMatKhau.Text;

            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi))
            {
                HienThiLoi("Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.");
                return;
            }

            if (mkMoi.Length < 6)
            {
                HienThiLoi("Mật khẩu mới phải có ít nhất 6 ký tự.");
                return;
            }

            if (mkMoi != xacNhan)
            {
                HienThiLoi("Xác nhận mật khẩu mới không trùng khớp.");
                return;
            }

            string thongBaoLoi;
            if (xuLy.DoiMatKhau(PhanQuyen.LayMaNguoiDung(), mkCu, mkMoi, out thongBaoLoi))
            {
                txtMatKhauCu.Text = string.Empty;
                txtMatKhauMoi.Text = string.Empty;
                txtXacNhanMatKhau.Text = string.Empty;
                HienThiThanhCong("Đổi mật khẩu thành công.");
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        private void HienThiThanhCong(string noiDung)
        {
            pnlThanhCong.Visible = true;
            litThanhCong.Text = HttpUtility.HtmlEncode(noiDung);
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
