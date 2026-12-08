using System;
using System.Web;
using System.Web.UI.HtmlControls;

namespace HeThongDatXeOto.MasterPages
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CapNhatTrangThaiDangNhap();
            DanhDauMenuDangChon();
        }

        // Hiển thị nút đăng nhập/đăng ký hoặc tên người dùng + nút đăng xuất
        private void CapNhatTrangThaiDangNhap()
        {
            bool daDangNhap = PhanQuyen.DaDangNhap();
            pnlChuaDangNhap.Visible = !daDangNhap;
            pnlDaDangNhap.Visible = daDangNhap;
            lnkQuanTri.Visible = daDangNhap && PhanQuyen.LaAdmin();

            if (daDangNhap)
            {
                string hoTen = PhanQuyen.LayHoTen();
                if (string.IsNullOrWhiteSpace(hoTen))
                {
                    hoTen = PhanQuyen.LayTenDangNhap();
                }

                litHoTenNguoiDung.Text = HttpUtility.HtmlEncode(hoTen);
                litChuCaiDau.Text = HttpUtility.HtmlEncode(hoTen.Substring(0, 1).ToUpper());
            }
        }

        // Tô sáng mục menu tương ứng với trang hiện tại
        private void DanhDauMenuDangChon()
        {
            string duongDan = (Request.AppRelativeCurrentExecutionFilePath ?? "").ToLower();

            // Bật chế độ header trong suốt đè lên banner tràn viền riêng cho TrangChu
            if (duongDan.EndsWith("/trangchu.aspx"))
            {
                bodyKH.Attributes["class"] = "co-hero-banner";
            }

            DatActive(lnkTrangChu, duongDan.EndsWith("/trangchu.aspx") || duongDan.EndsWith("/chitietxe.aspx") || duongDan.EndsWith("/datxe.aspx"));
            DatActive(lnkLichSu, duongDan.EndsWith("/lichsuthue.aspx") || duongDan.EndsWith("/thanhtoan.aspx"));
            DatActive(lnkGioiThieu, duongDan.EndsWith("/gioithieu.aspx"));
            DatActive(lnkChinhSach, duongDan.EndsWith("/chinhsach.aspx"));
            DatActive(lnkLienHe, duongDan.EndsWith("/lienhe.aspx"));
        }

        private void DatActive(HtmlAnchor link, bool isActive)
        {
            if (link == null) return;
            link.Attributes["class"] = isActive ? "menu-link active" : "menu-link";
        }

        // Xử lý đăng xuất và quay về trang chủ
        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhanQuyen.DangXuat();
            Response.Redirect("~/KH/TrangChu.aspx");
        }
    }
}
