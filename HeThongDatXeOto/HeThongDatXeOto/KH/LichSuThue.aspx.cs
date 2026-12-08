using System;
using System.Data;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.KH
{
    public partial class LichSuThue : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            PhanQuyen.YeuCauDangNhap();

            if (!IsPostBack)
            {
                // Hiển thị thông báo thành công chuyển sang từ trang ThanhToan (chỉ hiện 1 lần)
                if (Session["DKD_FlashThanhCong"] != null)
                {
                    HienThiThanhCong(Session["DKD_FlashThanhCong"].ToString());
                    Session.Remove("DKD_FlashThanhCong");
                }

                TaiLichSuThue();
            }
        }

        private void TaiLichSuThue()
        {
            DataTable dt = xuLy.LayLichSuThueCuaKhach(PhanQuyen.LayMaNguoiDung());
            rptLichSu.DataSource = dt;
            rptLichSu.DataBind();

            bool coDon = dt.Rows.Count > 0;
            pnlCoDon.Visible = coDon;
            pnlKhongCoDon.Visible = !coDon;
        }

        protected void rptLichSu_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThongBao.Visible = false;

            if (e.CommandName == "HuyDon")
            {
                int maDatXe;
                if (int.TryParse(e.CommandArgument.ToString(), out maDatXe))
                {
                    string tenXe = "đã chọn";
                    DataTable dtDon = xuLy.LayChiTietDonDatXe(maDatXe);
                    if (dtDon.Rows.Count > 0) tenXe = Convert.ToString(dtDon.Rows[0]["mauXe"]);

                    string thongBaoLoi;
                    if (xuLy.KhachHuyDon(maDatXe, PhanQuyen.LayMaNguoiDung(), "Khách hàng hủy trước khi thanh toán", out thongBaoLoi))
                    {
                        HienThiThanhCong("Đã hủy đơn thuê xe " + tenXe + " thành công.");
                        TaiLichSuThue();
                    }
                    else
                    {
                        HienThiLoi(thongBaoLoi);
                    }
                }
            }
            else if (e.CommandName == "MoDanhGia")
            {
                string[] tach = e.CommandArgument.ToString().Split('|');
                if (tach.Length >= 2)
                {
                    hfMaDatXeDanhGia.Value = tach[0];
                    litMaDonDanhGia.Text = HttpUtility.HtmlEncode(tach[0]);
                    litTenXeDanhGia.Text = HttpUtility.HtmlEncode(tach[1]);
                    ddlSoSao.SelectedValue = "5";
                    txtBinhLuan.Text = string.Empty;
                    pnlFormDanhGia.Visible = true;
                }
            }
        }

        protected void btnGuiDanhGia_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThongBao.Visible = false;

            int maDatXe, soSao;
            if (!int.TryParse(hfMaDatXeDanhGia.Value, out maDatXe) || maDatXe <= 0)
            {
                HienThiLoi("Không xác định được đơn đặt xe cần đánh giá.");
                return;
            }

            if (!int.TryParse(ddlSoSao.SelectedValue, out soSao) || soSao < 1 || soSao > 5)
            {
                HienThiLoi("Vui lòng chọn số sao hợp lệ từ 1 đến 5.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBinhLuan.Text) || txtBinhLuan.Text.Trim().Length < 5)
            {
                HienThiLoi("Vui lòng nhập nội dung nhận xét ít nhất 5 ký tự.");
                return;
            }

            // Hàm GuiDanhGia sẽ tự lấy hoặc tạo dòng ChuyenDi nếu đơn đã hoàn thành chưa có ChuyenDi
            string thongBaoLoi;
            if (xuLy.GuiDanhGia(maDatXe, PhanQuyen.LayMaNguoiDung(), soSao, txtBinhLuan.Text, out thongBaoLoi))
            {
                string tenXe = HttpUtility.HtmlDecode(litTenXeDanhGia.Text);
                pnlFormDanhGia.Visible = false;
                HienThiThanhCong("Cảm ơn bạn đã gửi đánh giá cho chuyến đi xe " + tenXe + "!");
                TaiLichSuThue();
            }
            else
            {
                HienThiLoi(thongBaoLoi);
            }
        }

        protected void btnDongDanhGia_Click(object sender, EventArgs e)
        {
            pnlFormDanhGia.Visible = false;
        }

        private void HienThiThanhCong(string noiDung)
        {
            pnlThongBao.Visible = true;
            litThongBao.Text = HttpUtility.HtmlEncode(noiDung);
        }

        private void HienThiLoi(string noiDung)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(noiDung);
        }
    }
}
