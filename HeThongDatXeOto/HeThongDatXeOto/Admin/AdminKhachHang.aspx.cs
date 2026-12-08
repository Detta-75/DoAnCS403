using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.Admin
{
    public partial class AdminKhachHang : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachKhachHang();
            }
        }

        private void TaiDanhSachKhachHang()
        {
            DataTable dt = xuLy.LayDanhSachKhachHangAdmin(txtTimKH.Text.Trim(), ddlTrangThaiKH.SelectedValue);
            rptKhachHang.DataSource = dt;
            rptKhachHang.DataBind();
            pnlKhongCoKH.Visible = (dt.Rows.Count == 0);
        }

        protected void rptKhachHang_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            if (e.CommandName == "XemHoSo")
            {
                int maKH;
                if (int.TryParse(e.CommandArgument.ToString(), out maKH))
                {
                    HienThiHoSo(maKH);
                }
            }
            else if (e.CommandName == "MoFormKhoa" || e.CommandName == "MoFormMoKhoa")
            {
                string[] tach = e.CommandArgument.ToString().Split('|');
                if (tach.Length >= 2)
                {
                    bool khoa = (e.CommandName == "MoFormKhoa");
                    hfMaKHKhoaMo.Value = tach[0];
                    hfHanhDongKhoa.Value = khoa ? "KHOA" : "MO_KHOA";
                    litTieuDeKhoaMo.Text = (khoa ? "Khóa tài khoản: " : "Mở khóa tài khoản: ") + HttpUtility.HtmlEncode(tach[1]);
                    btnXacNhanKhoaMo.Text = khoa ? "Xác nhận khóa" : "Xác nhận mở khóa";
                    btnXacNhanKhoaMo.CssClass = khoa ? "btn btn-nguy-hiem" : "btn btn-thanh-cong";
                    txtLyDoKhoaMo.Text = string.Empty;
                    pnlKhoaMo.Visible = true;
                }
            }
        }

        private void HienThiHoSo(int maKH)
        {
            DataTable dt = xuLy.LayHoSoCaNhan(maKH);
            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            litHoTenChiTiet.Text = HttpUtility.HtmlEncode(r["hoTen"].ToString());
            litTenDNChiTiet.Text = HttpUtility.HtmlEncode(r["tenDangNhap"].ToString());
            litSDTChiTiet.Text = HttpUtility.HtmlEncode(Convert.ToString(r["soDienThoai"]));
            litCCCDChiTiet.Text = HttpUtility.HtmlEncode(Convert.ToString(r["cccd"]));
            litBangLaiChiTiet.Text = HttpUtility.HtmlEncode(Convert.ToString(r["bangLaiXe"]));
            litDiaChiChiTiet.Text = string.IsNullOrWhiteSpace(Convert.ToString(r["diaChi"]))
                ? "Chưa cập nhật" : HttpUtility.HtmlEncode(r["diaChi"].ToString());

            DataTable dtNK = xuLy.LayNhatKyKhoaTaiKhoan(maKH);
            rptNhatKy.DataSource = dtNK;
            rptNhatKy.DataBind();
            pnlKhongCoNhatKy.Visible = (dtNK.Rows.Count == 0);

            pnlHoSoChiTiet.Visible = true;
        }

        protected void btnXacNhanKhoaMo_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maKH;
            if (!int.TryParse(hfMaKHKhoaMo.Value, out maKH))
            {
                HienThiLoi("Không xác định được khách hàng cần cập nhật.");
                return;
            }

            bool khoa = (hfHanhDongKhoa.Value == "KHOA");
            string tenKhach = "khách hàng";
            DataTable dtKH = xuLy.LayHoSoCaNhan(maKH);
            if (dtKH.Rows.Count > 0)
            {
                tenKhach = "khách hàng " + dtKH.Rows[0]["hoTen"];
            }

            string thongBaoLoi;
            if (xuLy.KhoaMoKhoaTaiKhoan(maKH, PhanQuyen.LayMaNguoiDung(), khoa, txtLyDoKhoaMo.Text, out thongBaoLoi))
            {
                pnlKhoaMo.Visible = false;
                HienThiThanhCong((khoa ? "Đã khóa tài khoản " : "Đã mở khóa tài khoản ") + tenKhach + " và ghi nhật ký thành công.");
                TaiDanhSachKhachHang();
                if (pnlHoSoChiTiet.Visible) HienThiHoSo(maKH);
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        protected void btnDongKhoaMo_Click(object sender, EventArgs e)
        {
            pnlKhoaMo.Visible = false;
        }

        protected void btnDongHoSo_Click(object sender, EventArgs e)
        {
            pnlHoSoChiTiet.Visible = false;
        }

        protected void btnTimKH_Click(object sender, EventArgs e)
        {
            TaiDanhSachKhachHang();
        }

        protected void btnDatLaiKH_Click(object sender, EventArgs e)
        {
            txtTimKH.Text = string.Empty;
            ddlTrangThaiKH.SelectedIndex = 0;
            TaiDanhSachKhachHang();
        }

        private void HienThiThanhCong(string msg)
        {
            pnlThanhCong.Visible = true;
            litThanhCong.Text = HttpUtility.HtmlEncode(msg);
        }

        private void HienThiLoi(string msg)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(msg);
        }
    }
}
