using System;
using System.Data;
using System.Web;

namespace HeThongDatXeOto.KH
{
    public partial class ThanhToan : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected string UrlVietQR { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            PhanQuyen.YeuCauDangNhap();

            if (!IsPostBack)
            {
                TaiThongTinDon();
            }
            else
            {
                // Giữ lại URL VietQR khi postback
                int maDatXe;
                if (int.TryParse(hfMaDatXe.Value, out maDatXe) && maDatXe > 0)
                {
                    TaoUrlVietQRTuDB(maDatXe);
                }
            }
        }

        private void TaiThongTinDon()
        {
            int maDatXe;
            if (!int.TryParse(Request.QueryString["maDatXe"], out maDatXe) || maDatXe <= 0)
            {
                HienThiLoi("Không tìm thấy mã đơn đặt xe cần thanh toán.");
                pnlNoiDungThanhToan.Visible = false;
                return;
            }

            DataTable dt = xuLy.LayChiTietDonDatXe(maDatXe);
            if (dt.Rows.Count == 0)
            {
                HienThiLoi("Đơn đặt xe không tồn tại.");
                pnlNoiDungThanhToan.Visible = false;
                return;
            }

            DataRow r = dt.Rows[0];
            if (Convert.ToInt32(r["maNguoiDung"]) != PhanQuyen.LayMaNguoiDung() && !PhanQuyen.LaAdmin())
            {
                HienThiLoi("Bạn không có quyền truy cập đơn đặt xe này.");
                pnlNoiDungThanhToan.Visible = false;
                return;
            }

            hfMaDatXe.Value = maDatXe.ToString();
            litMaDatXe.Text = maDatXe.ToString();
            litTenXe.Text = HttpUtility.HtmlEncode(r["mauXe"].ToString());
            litBienSo.Text = HttpUtility.HtmlEncode(r["bienSoXe"].ToString());
            litNgayBatDau.Text = Convert.ToDateTime(r["ngayBatDau"]).ToString("dd/MM/yyyy HH:mm");
            litNgayKetThuc.Text = Convert.ToDateTime(r["ngayKetThuc"]).ToString("dd/MM/yyyy HH:mm");

            decimal tongTien = Convert.ToDecimal(r["tongTien"]);
            litTongTien.Text = XuLy.DinhDangTien(tongTien);

            string trangThai = r["trangThai"].ToString();
            litTrangThaiBadge.Text = string.Format("<span class='{0}'>{1}</span>",
                XuLy.CssTrangThaiDon(trangThai),
                HttpUtility.HtmlEncode(XuLy.TenTrangThaiDon(trangThai)));

            string noiDungCK = "DKD" + maDatXe;
            litNoiDungCK.Text = noiDungCK;
            UrlVietQR = TaoUrlVietQR(maDatXe, tongTien);

            string phuongThucCu = Convert.ToString(r["phuongThucThanhToan"]);
            if (!string.IsNullOrEmpty(phuongThucCu) && rblPhuongThuc.Items.FindByValue(phuongThucCu) != null)
            {
                rblPhuongThuc.SelectedValue = phuongThucCu;
            }

            // Nếu đơn không còn ở trạng thái chờ thanh toán thì vô hiệu hóa nút xác nhận
            string trangThaiTT = Convert.ToString(r["trangThaiThanhToan"]);
            if (trangThai == "DA_HUY" || trangThaiTT == "DA_THANH_TOAN")
            {
                btnXacNhanThanhToan.Enabled = false;
                btnXacNhanThanhToan.Text = trangThaiTT == "DA_THANH_TOAN" ? "Đơn đã được thanh toán" : "Đơn đã bị hủy";
            }
        }

        private string TaoUrlVietQR(int maDatXe, decimal tongTien)
        {
            string noiDungCK = "DKD" + maDatXe;
            return string.Format(
                "https://img.vietqr.io/image/BIDV-5650539990-compact2.png?amount={0}&addInfo={1}&accountName=LE%20TRAN%20CONG%20DAT",
                Convert.ToInt64(Math.Round(tongTien)),
                HttpUtility.UrlEncode(noiDungCK));
        }

        private void TaoUrlVietQRTuDB(int maDatXe)
        {
            DataTable dt = xuLy.LayChiTietDonDatXe(maDatXe);
            if (dt.Rows.Count > 0)
            {
                decimal tongTien = Convert.ToDecimal(dt.Rows[0]["tongTien"]);
                UrlVietQR = TaoUrlVietQR(maDatXe, tongTien);
            }
        }

        protected void btnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maDatXe;
            if (!int.TryParse(hfMaDatXe.Value, out maDatXe) || maDatXe <= 0)
            {
                HienThiLoi("Mã đơn không hợp lệ.");
                return;
            }

            string phuongThuc = rblPhuongThuc.SelectedValue;
            if (string.IsNullOrEmpty(phuongThuc))
            {
                HienThiLoi("Vui lòng chọn hình thức thanh toán.");
                return;
            }

            string thongBaoLoi;
            if (xuLy.XacNhanThanhToan(maDatXe, PhanQuyen.LayMaNguoiDung(), phuongThuc, out thongBaoLoi))
            {
                string tenXe = string.Empty;
                DataTable dtDon = xuLy.LayChiTietDonDatXe(maDatXe);
                if (dtDon.Rows.Count > 0)
                {
                    tenXe = " " + dtDon.Rows[0]["mauXe"];
                }

                // Lưu thông báo flash vào Session rồi chuyển thẳng sang trang Đơn của tôi (LichSuThue.aspx)
                Session["DKD_FlashThanhCong"] = phuongThuc == "TIEN_MAT"
                    ? "Đã ghi nhận thanh toán tiền mặt khi nhận xe" + tenXe + ". Vui lòng mang CCCD và bằng lái đến điểm nhận xe đúng hẹn."
                    : "Thanh toán đơn thuê xe" + tenXe + " thành công! Đơn của bạn đã được chuyển sang trạng thái Đã xác nhận.";

                Response.Redirect("~/KH/LichSuThue.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
