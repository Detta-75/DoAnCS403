using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.KH
{
    public partial class TrangChu : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                NapDuLieuBoLoc();
                TaiDanhSachXe();
            }
        }

        // Nạp danh sách hãng xe và số chỗ từ CSDL vào các ô lọc
        private void NapDuLieuBoLoc()
        {
            try
            {
                ddlHangXe.Items.Clear();
                ddlHangXe.Items.Add(new ListItem("-- Tất cả hãng --", ""));
                DataTable dtHang = xuLy.LayDanhSachHangXe();
                foreach (DataRow row in dtHang.Rows)
                {
                    string hang = row["hangXe"].ToString();
                    ddlHangXe.Items.Add(new ListItem(hang, hang));
                }

                ddlSoCho.Items.Clear();
                ddlSoCho.Items.Add(new ListItem("-- Tất cả số chỗ --", ""));
                DataTable dtCho = xuLy.LayDanhSachSoCho();
                foreach (DataRow row in dtCho.Rows)
                {
                    string soCho = row["soCho"].ToString();
                    ddlSoCho.Items.Add(new ListItem(soCho + " chỗ", soCho));
                }
            }
            catch (Exception ex)
            {
                HienThiLoi("Không thể kết nối CSDL để tải bộ lọc. Vui lòng kiểm tra file App_Data\\DatXe.mdf và đã chạy script CapNhatCSDL.sql. Chi tiết: " + ex.Message);
            }
        }

        // Truy vấn và hiển thị danh sách xe theo điều kiện lọc hiện tại
        private void TaiDanhSachXe()
        {
            pnlLoi.Visible = false;
            try
            {
                string tuKhoa = txtTuKhoa.Text.Trim();
                string hangXe = ddlHangXe.SelectedValue;

                int? soCho = null;
                int tempCho;
                if (int.TryParse(ddlSoCho.SelectedValue, out tempCho))
                {
                    soCho = tempCho;
                }

                decimal? giaTu = null;
                decimal? giaDen = null;
                if (!string.IsNullOrEmpty(ddlKhoangGia.SelectedValue))
                {
                    string[] phan = ddlKhoangGia.SelectedValue.Split('-');
                    decimal g1, g2;
                    if (phan.Length == 2 && decimal.TryParse(phan[0], out g1) && decimal.TryParse(phan[1], out g2))
                    {
                        giaTu = g1;
                        giaDen = g2;
                    }
                }

                DataTable dt = xuLy.LayDanhSachXeKhachHang(tuKhoa, hangXe, soCho, giaTu, giaDen);
                litTongSoXe.Text = dt.Rows.Count.ToString();
                rptDanhSachXe.DataSource = dt;
                rptDanhSachXe.DataBind();
                pnlKhongCoXe.Visible = (dt.Rows.Count == 0);
            }
            catch (Exception ex)
            {
                HienThiLoi("Lỗi tải danh sách xe: " + ex.Message);
            }
        }

        protected void btnLocXe_Click(object sender, EventArgs e)
        {
            TaiDanhSachXe();
        }

        protected void btnDatLaiLoc_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = string.Empty;
            ddlHangXe.SelectedIndex = 0;
            ddlSoCho.SelectedIndex = 0;
            ddlKhoangGia.SelectedIndex = 0;
            TaiDanhSachXe();
        }

        // Chuẩn hóa đường dẫn ảnh: hỗ trợ cả tên file (toyota.jpg), Images/..., ~/Images/... và URL ngoài
        private string ChuanHoaDuongDanAnh(string hinhAnh)
        {
            string duongDan = (hinhAnh ?? string.Empty).Trim().Replace("\\", "/");
            if (string.IsNullOrEmpty(duongDan)) return string.Empty;

            if (duongDan.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                duongDan.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                duongDan.StartsWith("/"))
            {
                return duongDan;
            }

            if (duongDan.StartsWith("~"))
            {
                return ResolveUrl(duongDan);
            }

            if (duongDan.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
            {
                return ResolveUrl("~/" + duongDan);
            }

            return ResolveUrl("~/Images/" + duongDan);
        }

        // Nếu xe có ảnh thì hiển thị thẻ img, nếu chưa có ảnh thì hiển thị minh họa SVG gọn nhẹ
        protected string HienThiAnhHoacSvg(object hinhAnhObj, object mauXeObj)
        {
            string hinhAnh = Convert.ToString(hinhAnhObj);
            string tenXe = HttpUtility.HtmlEncode(Convert.ToString(mauXeObj));

            if (!string.IsNullOrWhiteSpace(hinhAnh))
            {
                string url = ChuanHoaDuongDanAnh(hinhAnh);
                return "<img src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" alt=\"" + tenXe + "\" loading=\"lazy\" />";
            }

            return @"<svg width=""150"" height=""86"" viewBox=""0 0 180 100"" fill=""none"" xmlns=""http://www.w3.org/2000/svg"" aria-hidden=""true"">
                        <path d=""M22 72H158"" stroke=""#CBD5E1"" stroke-width=""3"" stroke-linecap=""round""/>
                        <path d=""M42 64L56 40C59 35 64 32 70 32H112C118 32 123 35 126 40L140 64H42Z"" fill=""#1D4ED8"" opacity=""0.88""/>
                        <path d=""M63 39H89V54H52L63 39Z"" fill=""#FFFFFF"" opacity=""0.9""/>
                        <path d=""M95 39H116L127 54H95V39Z"" fill=""#FFFFFF"" opacity=""0.9""/>
                        <rect x=""34"" y=""54"" width=""112"" height=""16"" rx=""5"" fill=""#1E40AF""/>
                        <circle cx=""60"" cy=""71"" r=""9"" fill=""#0F172A""/>
                        <circle cx=""60"" cy=""71"" r=""4"" fill=""#E2E8F0""/>
                        <circle cx=""120"" cy=""71"" r=""9"" fill=""#0F172A""/>
                        <circle cx=""120"" cy=""71"" r=""4"" fill=""#E2E8F0""/>
                     </svg>";
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
