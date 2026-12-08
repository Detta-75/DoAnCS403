using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;

namespace HeThongDatXeOto.Admin
{
    public partial class AdminThongKe : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Mặc định lọc từ đầu năm đến cuối năm hiện tại để hiển thị đầy đủ dữ liệu
                DateTime dauNam = new DateTime(DateTime.Now.Year, 1, 1);
                DateTime cuoiNam = new DateTime(DateTime.Now.Year, 12, 31);
                txtTuNgay.Text = dauNam.ToString("yyyy-MM-dd");
                txtDenNgay.Text = cuoiNam.ToString("yyyy-MM-dd");
                TaiToanBoThongKe();
            }
        }

        private bool LayKhoangThoiGian(out DateTime tuNgay, out DateTime denNgayExclusive)
        {
            DateTime denNgay;
            bool hopLeTu = DateTime.TryParseExact(txtTuNgay.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay)
                || DateTime.TryParse(txtTuNgay.Text, out tuNgay);
            bool hopLeDen = DateTime.TryParseExact(txtDenNgay.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay)
                || DateTime.TryParse(txtDenNgay.Text, out denNgay);

            if (!hopLeTu || !hopLeDen)
            {
                denNgayExclusive = DateTime.Now;
                HienThiLoi("Vui lòng chọn ngày bắt đầu và ngày kết thúc hợp lệ.");
                return false;
            }

            if (denNgay < tuNgay)
            {
                denNgayExclusive = DateTime.Now;
                HienThiLoi("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");
                return false;
            }

            denNgayExclusive = denNgay.AddDays(1);
            return true;
        }

        private void TaiToanBoThongKe()
        {
            pnlLoi.Visible = false;

            DateTime tuNgay, denNgayEx;
            if (!LayKhoangThoiGian(out tuNgay, out denNgayEx)) return;

            try
            {
                // Lấy toàn bộ 5 bảng thống kê chỉ trong 1 lần kết nối CSDL duy nhất
                DataSet ds = xuLy.LayToanBoThongKeAdmin(tuNgay, denNgayEx);

                // 1. Thẻ tổng quan
                DataTable dtTong = ds.Tables[0];
                if (dtTong.Rows.Count > 0)
                {
                    DataRow r = dtTong.Rows[0];
                    litTongDoanhThu.Text = XuLy.DinhDangTien(r["tongDoanhThu"]);
                    litTongDon.Text = r["tongDonHang"].ToString();
                    litDonHoanThanh.Text = r["donHoanThanh"].ToString();
                    litXeVaKhach.Text = r["tongXe"] + " / " + r["tongKhachHang"];
                }

                // 2. Biểu đồ doanh thu theo tháng bằng SVG thuần
                litBieuDoSvg.Text = VeBieuDoCotSvg(ds.Tables[1]);

                // 3. Phân bổ đơn hàng theo trạng thái bằng CSS thuần
                litTrangThaiDonHtml.Text = TaoHtmlTrangThaiDon(ds.Tables[2]);

                // 4. Top xe thuê nhiều
                DataTable dtTopXe = ds.Tables[3];
                rptXeThueNhieu.DataSource = dtTopXe;
                rptXeThueNhieu.DataBind();
                pnlChuaCoXeThue.Visible = (dtTopXe.Rows.Count == 0);

                // 5. Danh sách báo cáo đã lưu
                rptBaoCaoDaLuu.DataSource = ds.Tables[4];
                rptBaoCaoDaLuu.DataBind();
            }
            catch (Exception ex)
            {
                HienThiLoi("Lỗi tải dữ liệu thống kê: " + ex.Message);
            }
        }

        // Vẽ biểu đồ cột doanh thu theo tháng hoàn toàn bằng SVG thuần
        private string VeBieuDoCotSvg(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                return "<div class='khung-trong' style='padding:32px 16px;'>Chưa có giao dịch thanh toán nào trong khoảng thời gian này.</div>";
            }

            decimal maxVal = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal v = Convert.ToDecimal(row["doanhThu"]);
                if (v > maxVal) maxVal = v;
            }
            if (maxVal <= 0) maxVal = 1;

            int soCot = dt.Rows.Count;
            int chieuRongMoiCot = 76;
            int width = Math.Max(420, soCot * chieuRongMoiCot + 60);
            int height = 250;
            int topPad = 34;
            int bottomPad = 40;
            int chartH = height - topPad - bottomPad;

            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("<svg viewBox='0 0 {0} {1}' width='100%' style='min-width:360px; max-height:260px;' xmlns='http://www.w3.org/2000/svg'>", width, height);

            // Đường lưới ngang
            for (int i = 0; i <= 4; i++)
            {
                int y = topPad + (chartH * i / 4);
                sb.AppendFormat("<line x1='20' y1='{0}' x2='{1}' y2='{0}' stroke='#E2E8F0' stroke-width='1' />", y, width - 20);
            }

            int barWidth = Math.Min(42, Math.Max(24, (width - 60) / soCot - 18));
            int step = (width - 60) / soCot;

            for (int i = 0; i < soCot; i++)
            {
                DataRow r = dt.Rows[i];
                decimal doanhThu = Convert.ToDecimal(r["doanhThu"]);
                string nhanThang = string.Format("T{0}/{1}", r["thang"], r["nam"].ToString().Substring(2));
                string nhanTien = (doanhThu >= 1000000)
                    ? string.Format(CultureInfo.InvariantCulture, "{0:0.#}tr", doanhThu / 1000000m)
                    : string.Format(CultureInfo.InvariantCulture, "{0:0}k", doanhThu / 1000m);

                int barH = Math.Max(6, (int)Math.Round((double)(doanhThu / maxVal) * chartH));
                int x = 30 + i * step + (step - barWidth) / 2;
                int y = topPad + chartH - barH;
                int cx = x + barWidth / 2;

                sb.AppendFormat("<rect x='{0}' y='{1}' width='{2}' height='{3}' rx='6' fill='#1D4ED8' />", x, y, barWidth, barH);
                sb.AppendFormat("<text x='{0}' y='{1}' text-anchor='middle' font-size='11' font-weight='700' fill='#0F172A' font-family='Segoe UI,Arial'>{2}</text>", cx, y - 8, HttpUtility.HtmlEncode(nhanTien));
                sb.AppendFormat("<text x='{0}' y='{1}' text-anchor='middle' font-size='11' fill='#64748B' font-family='Segoe UI,Arial'>{2}</text>", cx, height - 14, HttpUtility.HtmlEncode(nhanThang));
            }

            sb.Append("</svg>");
            return sb.ToString();
        }

        // Tạo thanh tiến độ phân bổ số đơn theo từng trạng thái bằng CSS thuần
        private string TaoHtmlTrangThaiDon(DataTable dt)
        {
            Dictionary<string, int> dem = new Dictionary<string, int>
            {
                { "CHO_THANH_TOAN", 0 },
                { "DA_XAC_NHAN", 0 },
                { "DANG_DI_CHUYEN", 0 },
                { "DA_HOAN_THANH", 0 },
                { "DA_HUY", 0 }
            };

            int tong = 0;
            foreach (DataRow r in dt.Rows)
            {
                string tt = r["trangThai"].ToString();
                int sl = Convert.ToInt32(r["soLuong"]);
                if (dem.ContainsKey(tt)) dem[tt] = sl;
                tong += sl;
            }

            Dictionary<string, string> mauThanh = new Dictionary<string, string>
            {
                { "CHO_THANH_TOAN", "#D97706" },
                { "DA_XAC_NHAN", "#1D4ED8" },
                { "DANG_DI_CHUYEN", "#0284C7" },
                { "DA_HOAN_THANH", "#15803D" },
                { "DA_HUY", "#B91C1C" }
            };

            StringBuilder sb = new StringBuilder();
            foreach (var item in dem)
            {
                int phanTram = (tong > 0) ? (int)Math.Round(item.Value * 100.0 / tong) : 0;
                sb.Append("<div class='muc-trang-thai-don'>");
                sb.Append("<div style='display:flex;justify-content:space-between;font-size:13px;'>");
                sb.AppendFormat("<span>{0}</span><strong>{1} đơn ({2}%)</strong>",
                    HttpUtility.HtmlEncode(XuLy.TenTrangThaiDon(item.Key)), item.Value, phanTram);
                sb.Append("</div>");
                sb.Append("<div class='thanh-tien-do-nen'>");
                sb.AppendFormat("<div class='thanh-tien-do-muc' style='width:{0}%;background:{1};'></div>", phanTram, mauThanh[item.Key]);
                sb.Append("</div></div>");
            }

            return sb.ToString();
        }

        protected void btnXemThongKe_Click(object sender, EventArgs e)
        {
            pnlThanhCong.Visible = false;
            TaiToanBoThongKe();
        }

        protected void btnLuuBaoCao_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            DateTime tuNgay, denNgayEx;
            if (!LayKhoangThoiGian(out tuNgay, out denNgayEx)) return;

            string tenBaoCao = txtTenBaoCao.Text.Trim();
            if (string.IsNullOrEmpty(tenBaoCao))
            {
                tenBaoCao = string.Format("Báo cáo doanh thu {0:dd/MM/yyyy} - {1:dd/MM/yyyy}", tuNgay, denNgayEx.AddDays(-1));
            }

            try
            {
                xuLy.LuuBaoCao(PhanQuyen.LayMaNguoiDung(), tenBaoCao);
                txtTenBaoCao.Text = string.Empty;
                pnlThanhCong.Visible = true;
                litThanhCong.Text = HttpUtility.HtmlEncode("Đã lưu báo cáo \"" + tenBaoCao + "\" vào bảng BaoCao.");
                TaiToanBoThongKe();
            }
            catch (Exception ex)
            {
                HienThiLoi("Không thể lưu báo cáo: " + ex.Message);
            }
        }

        private void HienThiLoi(string msg)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(msg);
        }
    }
}
