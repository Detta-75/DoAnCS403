using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.Admin
{
    public partial class AdminDanhGia : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachDanhGia();
            }
        }

        private void TaiDanhSachDanhGia()
        {
            int? soSao = null;
            int temp;
            if (int.TryParse(ddlSoSaoLoc.SelectedValue, out temp))
            {
                soSao = temp;
            }

            DataTable dt = xuLy.LayDanhSachDanhGiaAdmin(ddlTrangThaiDG.SelectedValue, soSao);
            rptDanhGiaAdmin.DataSource = dt;
            rptDanhGiaAdmin.DataBind();
            pnlKhongCoDG.Visible = (dt.Rows.Count == 0);
        }

        protected void rptDanhGiaAdmin_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string[] tach = e.CommandArgument.ToString().Split('|');
            int maDG;
            if (tach.Length == 0 || !int.TryParse(tach[0], out maDG)) return;

            string moTaDG = tach.Length >= 3
                ? "đánh giá của " + tach[1] + " cho xe " + tach[2]
                : "đánh giá đã chọn";

            if (e.CommandName == "An")
            {
                xuLy.DoiTrangThaiDanhGia(maDG, "DA_AN");
                pnlThanhCong.Visible = true;
                litThanhCong.Text = HttpUtility.HtmlEncode("Đã ẩn " + moTaDG + " khỏi trang chi tiết xe.");
                TaiDanhSachDanhGia();
            }
            else if (e.CommandName == "Hien")
            {
                xuLy.DoiTrangThaiDanhGia(maDG, "HIEN_THI");
                pnlThanhCong.Visible = true;
                litThanhCong.Text = HttpUtility.HtmlEncode("Đã hiển thị lại " + moTaDG + ".");
                TaiDanhSachDanhGia();
            }
        }

        protected void btnLocDG_Click(object sender, EventArgs e)
        {
            pnlThanhCong.Visible = false;
            TaiDanhSachDanhGia();
        }

        protected void btnDatLaiDG_Click(object sender, EventArgs e)
        {
            pnlThanhCong.Visible = false;
            ddlTrangThaiDG.SelectedIndex = 0;
            ddlSoSaoLoc.SelectedIndex = 0;
            TaiDanhSachDanhGia();
        }

        protected string TaoChuoiSao(int soSao)
        {
            if (soSao < 0) soSao = 0;
            if (soSao > 5) soSao = 5;
            return new string('★', soSao) + new string('☆', 5 - soSao);
        }
    }
}
