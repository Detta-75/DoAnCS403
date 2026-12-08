using System;

namespace HeThongDatXeOto
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Tự động mở Trang chủ khách hàng khi chạy dự án
            Response.Redirect("~/KH/TrangChu.aspx");
        }
    }
}
