using System;
using System.Text.RegularExpressions;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class LienHe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && PhanQuyen.DaDangNhap())
            {
                txtHoTen.Text = PhanQuyen.LayHoTen();
            }
        }

        protected void btnGuiLienHe_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSoDienThoai.Text.Trim();
            string noiDung = txtNoiDung.Text.Trim();

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(noiDung))
            {
                HienThiLoi("Vui lòng nhập đầy đủ họ tên, số điện thoại và nội dung cần hỗ trợ.");
                return;
            }

            if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
            {
                HienThiLoi("Số điện thoại không hợp lệ.");
                return;
            }

            pnlThanhCong.Visible = true;
            litThanhCong.Text = HttpUtility.HtmlEncode("Cảm ơn " + hoTen + "! DKD đã tiếp nhận yêu cầu và sẽ liên hệ lại qua số " + sdt + " trong thời gian sớm nhất.");
            txtNoiDung.Text = string.Empty;
        }

        private void HienThiLoi(string loi)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(loi);
        }
    }
}
