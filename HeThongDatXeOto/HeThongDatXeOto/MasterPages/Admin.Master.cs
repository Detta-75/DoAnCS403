using System;
using System.Web;
using System.Web.UI.HtmlControls;

namespace HeThongDatXeOto.MasterPages
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra quyền quản trị trước khi cho phép truy cập mọi trang Admin
            PhanQuyen.YeuCauAdmin();

            string hoTen = PhanQuyen.LayHoTen();
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                hoTen = PhanQuyen.LayTenDangNhap();
            }

            litHoTenAdmin.Text = HttpUtility.HtmlEncode(hoTen);
            litChuCaiAdmin.Text = HttpUtility.HtmlEncode(hoTen.Substring(0, 1).ToUpper());

            DanhDauSidebarDangChon();
        }

        // Tô sáng mục đang xem trên thanh điều hướng quản trị
        private void DanhDauSidebarDangChon()
        {
            string duongDan = (Request.AppRelativeCurrentExecutionFilePath ?? "").ToLower();

            DatActive(lnkThongKe, duongDan.EndsWith("/adminthongke.aspx"));
            DatActive(lnkKhoXe, duongDan.EndsWith("/adminkhoxe.aspx"));
            DatActive(lnkDonHang, duongDan.EndsWith("/admindonhang.aspx"));
            DatActive(lnkKhachHang, duongDan.EndsWith("/adminkhachhang.aspx"));
            DatActive(lnkDanhGia, duongDan.EndsWith("/admindanhgia.aspx"));
        }

        private void DatActive(HtmlAnchor link, bool isActive)
        {
            if (link == null) return;
            link.Attributes["class"] = isActive ? "admin-nav-link active" : "admin-nav-link";
        }

        // Đăng xuất khỏi khu vực quản trị
        protected void btnDangXuatAdmin_Click(object sender, EventArgs e)
        {
            PhanQuyen.DangXuat();
            Response.Redirect("~/KH/DangNhap.aspx");
        }
    }
}
