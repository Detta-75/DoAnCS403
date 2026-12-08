using System;
using System.Data;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class DangNhap : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && PhanQuyen.DaDangNhap())
            {
                Response.Redirect(PhanQuyen.LaAdmin() ? "~/Admin/AdminThongKe.aspx" : "~/KH/TrangChu.aspx");
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                HienThiLoi("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
                return;
            }

            try
            {
                DataTable dt = xuLy.KiemTraDangNhap(tenDangNhap, matKhau);
                if (dt.Rows.Count == 0)
                {
                    HienThiLoi("Tên đăng nhập hoặc mật khẩu không chính xác.");
                    return;
                }

                DataRow r = dt.Rows[0];
                string trangThai = r["trangThai"].ToString();
                if (trangThai == "BI_KHOA")
                {
                    string lyDo = Convert.ToString(r["lyDoKhoa"]);
                    HienThiLoi("Tài khoản của bạn hiện đang bị khóa." +
                        (string.IsNullOrWhiteSpace(lyDo) ? "" : " Lý do: " + lyDo));
                    return;
                }

                int maNguoiDung = Convert.ToInt32(r["maNguoiDung"]);
                string hoTen = r["hoTen"].ToString();
                bool laAdmin = Convert.ToInt32(r["laAdmin"]) == 1;

                // Lưu thông tin đăng nhập (quyền admin xác định từ bảng QuanTriVien)
                PhanQuyen.LuuDangNhap(maNguoiDung, tenDangNhap, hoTen, laAdmin);

                string returnUrl = Request.QueryString["returnUrl"];
                string dich = (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//"))
                    ? returnUrl
                    : (laAdmin ? "~/Admin/AdminThongKe.aspx" : "~/KH/TrangChu.aspx");

                // Dùng endResponse = false + CompleteRequest để tránh ném ThreadAbortException gây chậm chuyển trang
                Response.Redirect(dich, false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                HienThiLoi("Không thể đăng nhập lúc này: " + ex.Message);
            }
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
