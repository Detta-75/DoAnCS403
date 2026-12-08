using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.Admin
{
    public partial class AdminDonHang : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachDon();
            }
        }

        private void TaiDanhSachDon()
        {
            DataTable dt = xuLy.LayDanhSachDonHangAdmin(txtTimDon.Text.Trim(), ddlTrangThaiDon.SelectedValue);
            rptDonHang.DataSource = dt;
            rptDonHang.DataBind();
            pnlKhongCoDon.Visible = (dt.Rows.Count == 0);
        }

        protected void rptDonHang_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maDatXe;
            if (!int.TryParse(e.CommandArgument.ToString(), out maDatXe)) return;

            string moTaDon = LayTenDonDeHienThi(maDatXe);

            if (e.CommandName == "MoHuy")
            {
                hfMaDonHuy.Value = maDatXe.ToString();
                litMaDonHuy.Text = HttpUtility.HtmlEncode(moTaDon);
                txtLyDoHuy.Text = string.Empty;
                pnlHuyDon.Visible = true;
                return;
            }

            string trangThaiMoi = string.Empty;
            string moTaHanhDong = string.Empty;

            if (e.CommandName == "Duyet")
            {
                trangThaiMoi = "DA_XAC_NHAN";
                moTaHanhDong = "duyệt";
            }
            else if (e.CommandName == "GiaoXe")
            {
                trangThaiMoi = "DANG_DI_CHUYEN";
                moTaHanhDong = "bàn giao xe cho";
            }
            else if (e.CommandName == "HoanThanh")
            {
                trangThaiMoi = "DA_HOAN_THANH";
                moTaHanhDong = "hoàn thành";
            }

            if (!string.IsNullOrEmpty(trangThaiMoi))
            {
                string thongBaoLoi;
                if (xuLy.CapNhatTrangThaiDonAdmin(maDatXe, trangThaiMoi, null, out thongBaoLoi))
                {
                    HienThiThanhCong("Đã " + moTaHanhDong + " đơn " + moTaDon + " thành công.");
                    TaiDanhSachDon();
                }
                else
                {
                    HienThiLoi(thongBaoLoi);
                }
            }
        }

        private string LayTenDonDeHienThi(int maDatXe)
        {
            DataTable dt = xuLy.LayChiTietDonDatXe(maDatXe);
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["mauXe"] + " – " + dt.Rows[0]["hoTen"];
            }
            return "thuê xe";
        }

        protected void btnXacNhanHuy_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maDatXe;
            if (!int.TryParse(hfMaDonHuy.Value, out maDatXe))
            {
                HienThiLoi("Không xác định được đơn cần hủy.");
                return;
            }

            string moTaDon = LayTenDonDeHienThi(maDatXe);
            string thongBaoLoi;
            if (xuLy.CapNhatTrangThaiDonAdmin(maDatXe, "DA_HUY", txtLyDoHuy.Text, out thongBaoLoi))
            {
                pnlHuyDon.Visible = false;
                HienThiThanhCong("Đã hủy đơn " + moTaDon + " thành công.");
                TaiDanhSachDon();
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        protected void btnDongHuy_Click(object sender, EventArgs e)
        {
            pnlHuyDon.Visible = false;
        }

        protected void btnLocDon_Click(object sender, EventArgs e)
        {
            TaiDanhSachDon();
        }

        protected void btnDatLaiDon_Click(object sender, EventArgs e)
        {
            txtTimDon.Text = string.Empty;
            ddlTrangThaiDon.SelectedIndex = 0;
            TaiDanhSachDon();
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
