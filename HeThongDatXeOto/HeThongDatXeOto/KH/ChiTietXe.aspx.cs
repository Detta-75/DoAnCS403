using System;
using System.Data;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class ChiTietXe : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiThongTinXe();
            }
        }

        private void TaiThongTinXe()
        {
            int maXe;
            if (!int.TryParse(Request.QueryString["maXe"], out maXe) || maXe <= 0)
            {
                pnlChiTiet.Visible = false;
                pnlKhongTimThay.Visible = true;
                return;
            }

            DataTable dt = xuLy.LayChiTietXe(maXe);
            if (dt.Rows.Count == 0)
            {
                pnlChiTiet.Visible = false;
                pnlKhongTimThay.Visible = true;
                return;
            }

            DataRow r = dt.Rows[0];
            string tenXe = r["mauXe"].ToString();
            string trangThai = r["trangThai"].ToString();

            Page.Title = tenXe + " - DKD";
            litTenXe.Text = HttpUtility.HtmlEncode(tenXe);
            litGiaThue.Text = XuLy.DinhDangTien(r["giaThue"]);
            litBienSo.Text = HttpUtility.HtmlEncode(r["bienSoXe"].ToString());
            litHangXe.Text = r["hangXe"] == DBNull.Value || string.IsNullOrWhiteSpace(r["hangXe"].ToString())
                ? "Đang cập nhật" : HttpUtility.HtmlEncode(r["hangXe"].ToString());
            litSoCho.Text = r["soCho"] == DBNull.Value ? "Tiêu chuẩn" : r["soCho"] + " chỗ";
            litMoTa.Text = r["moTa"] == DBNull.Value || string.IsNullOrWhiteSpace(r["moTa"].ToString())
                ? "Xe được vệ sinh sạch sẽ, kiểm tra an toàn kỹ thuật trước mỗi chuyến đi, đảm bảo vận hành êm ái."
                : HttpUtility.HtmlEncode(r["moTa"].ToString());

            litTrangThaiBadge.Text = string.Format("<span class='{0}'>{1}</span>",
                XuLy.CssTrangThaiXe(trangThai),
                HttpUtility.HtmlEncode(XuLy.TenTrangThaiXe(trangThai)));

            // Hiển thị ảnh xe hoặc SVG giữ chỗ (hỗ trợ cả tên file rời như toyota.jpg lẫn ~/Images/...)
            string hinhAnh = Convert.ToString(r["hinhAnh"]);
            if (!string.IsNullOrWhiteSpace(hinhAnh))
            {
                string duongDan = hinhAnh.Trim().Replace("\\", "/");
                string url;
                if (duongDan.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    duongDan.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    duongDan.StartsWith("/"))
                {
                    url = duongDan;
                }
                else if (duongDan.StartsWith("~"))
                {
                    url = ResolveUrl(duongDan);
                }
                else if (duongDan.StartsWith("Images/", StringComparison.OrdinalIgnoreCase))
                {
                    url = ResolveUrl("~/" + duongDan);
                }
                else
                {
                    url = ResolveUrl("~/Images/" + duongDan);
                }

                litAnhXe.Text = "<img src=\"" + HttpUtility.HtmlAttributeEncode(url) + "\" alt=\"" + HttpUtility.HtmlAttributeEncode(tenXe) + "\" />";
            }
            else
            {
                litAnhXe.Text = @"<svg width=""240"" height=""135"" viewBox=""0 0 180 100"" fill=""none"" xmlns=""http://www.w3.org/2000/svg"">
                                    <path d=""M22 72H158"" stroke=""#CBD5E1"" stroke-width=""3"" stroke-linecap=""round""/>
                                    <path d=""M42 64L56 40C59 35 64 32 70 32H112C118 32 123 35 126 40L140 64H42Z"" fill=""#1D4ED8"" opacity=""0.9""/>
                                    <path d=""M63 39H89V54H52L63 39Z"" fill=""#FFFFFF"" opacity=""0.9""/>
                                    <path d=""M95 39H116L127 54H95V39Z"" fill=""#FFFFFF"" opacity=""0.9""/>
                                    <rect x=""34"" y=""54"" width=""112"" height=""16"" rx=""5"" fill=""#1E40AF""/>
                                    <circle cx=""60"" cy=""71"" r=""9"" fill=""#0F172A""/>
                                    <circle cx=""60"" cy=""71"" r=""4"" fill=""#E2E8F0""/>
                                    <circle cx=""120"" cy=""71"" r=""9"" fill=""#0F172A""/>
                                    <circle cx=""120"" cy=""71"" r=""4"" fill=""#E2E8F0""/>
                                  </svg>";
            }

            // Chỉ bật nút đặt xe nếu xe không ở trạng thái BAO_TRI
            if (trangThai == "SAN_SANG")
            {
                lnkDatXe.Visible = true;
                lnkDatXe.NavigateUrl = "~/KH/DatXe.aspx?maXe=" + maXe;
                pnlKhongSanSang.Visible = false;
            }
            else
            {
                lnkDatXe.Visible = false;
                pnlKhongSanSang.Visible = true;
                litTenTrangThaiKhongSanSang.Text = HttpUtility.HtmlEncode(XuLy.TenTrangThaiXe(trangThai));
            }

            // Nạp danh sách đánh giá hiển thị của xe
            DataTable dtDG = xuLy.LayDanhGiaCuaXe(maXe);
            rptDanhGia.DataSource = dtDG;
            rptDanhGia.DataBind();
            pnlChuaCoDanhGia.Visible = (dtDG.Rows.Count == 0);

            if (dtDG.Rows.Count > 0)
            {
                double tongSao = 0;
                foreach (DataRow rowDG in dtDG.Rows)
                {
                    tongSao += Convert.ToInt32(rowDG["soSao"]);
                }
                double tb = tongSao / dtDG.Rows.Count;
                litDiemTrungBinh.Text = string.Format("★ {0:0.0}/5 ({1} đánh giá)", tb, dtDG.Rows.Count);
            }
        }

        protected string TaoChuoiSao(int soSao)
        {
            if (soSao < 0) soSao = 0;
            if (soSao > 5) soSao = 5;
            return new string('★', soSao) + new string('☆', 5 - soSao);
        }
    }
}
