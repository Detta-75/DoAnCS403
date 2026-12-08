using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace HeThongDatXeOto.Admin
{
    public partial class AdminKhoXe : System.Web.UI.Page
    {
        private readonly XuLy xuLy = new XuLy();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachXe();
            }
        }

        private void TaiDanhSachXe()
        {
            DataTable dt = xuLy.LayDanhSachXeAdmin(txtTimXe.Text.Trim(), ddlLocTrangThai.SelectedValue);
            rptKhoXe.DataSource = dt;
            rptKhoXe.DataBind();
            pnlKhongCoXe.Visible = (dt.Rows.Count == 0);
        }

        protected void btnLuuXe_Click(object sender, EventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maXeSua;
            int.TryParse(hfMaXeDangSua.Value, out maXeSua);

            string bienSo = txtBienSo.Text.Trim();
            string mauXe = txtMauXe.Text.Trim();
            string hangXe = txtHangXe.Text.Trim();
            string trangThai = ddlTrangThaiXe.SelectedValue;
            string moTa = txtMoTa.Text.Trim();
            string hinhAnh = txtHinhAnh.Text.Trim();

            // Kiểm tra dữ liệu đầu vào phía server
            if (string.IsNullOrEmpty(bienSo) || string.IsNullOrEmpty(mauXe))
            {
                HienThiLoi("Vui lòng nhập đầy đủ Biển số xe và Tên xe.");
                return;
            }

            string chuoiGia = txtGiaThue.Text.Trim().Replace(".", "").Replace(",", "").Replace(" ", "");
            decimal giaThue;
            if (!decimal.TryParse(chuoiGia, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out giaThue) || giaThue <= 0)
            {
                HienThiLoi("Giá thuê phải là số lớn hơn 0.");
                return;
            }

            int? soCho = null;
            if (!string.IsNullOrWhiteSpace(txtSoCho.Text))
            {
                int tempSoCho;
                if (!int.TryParse(txtSoCho.Text.Trim(), out tempSoCho) || tempSoCho < 2 || tempSoCho > 45)
                {
                    HienThiLoi("Số chỗ ngồi phải là số nguyên từ 2 đến 45.");
                    return;
                }
                soCho = tempSoCho;
            }

            if (xuLy.KiemTraTrungBienSo(bienSo, maXeSua))
            {
                HienThiLoi("Biển số xe này đã tồn tại trong kho.");
                return;
            }

            // Xử lý tải ảnh lên thư mục Images/ nếu quản trị viên chọn file
            if (fuHinhAnh.HasFile)
            {
                string ext = Path.GetExtension(fuHinhAnh.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
                {
                    HienThiLoi("Chỉ hỗ trợ ảnh định dạng .jpg, .jpeg, .png hoặc .webp.");
                    return;
                }

                string thuMucAnh = Server.MapPath("~/Images/");
                if (!Directory.Exists(thuMucAnh))
                {
                    Directory.CreateDirectory(thuMucAnh);
                }

                string tenFile = "xe_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ext;
                fuHinhAnh.SaveAs(Path.Combine(thuMucAnh, tenFile));
                hinhAnh = "~/Images/" + tenFile;
            }

            try
            {
                string nhanXe = mauXe + " (" + bienSo.ToUpper() + ")";
                if (maXeSua == 0)
                {
                    xuLy.ThemXe(bienSo, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa);
                    HienThiThanhCong("Đã thêm xe " + nhanXe + " vào kho thành công.");
                }
                else
                {
                    xuLy.CapNhatXe(maXeSua, bienSo, mauXe, giaThue, trangThai, hangXe, soCho, hinhAnh, moTa);
                    HienThiThanhCong("Đã cập nhật thông tin xe " + nhanXe + " thành công.");
                }

                LamMoiForm();
                TaiDanhSachXe();
            }
            catch (Exception ex)
            {
                HienThiLoi("Lỗi khi lưu thông tin xe: " + ex.Message);
            }
        }

        protected void rptKhoXe_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            pnlLoi.Visible = false;
            pnlThanhCong.Visible = false;

            int maXe;
            if (!int.TryParse(e.CommandArgument.ToString(), out maXe)) return;

            if (e.CommandName == "SuaXe")
            {
                DataTable dt = xuLy.LayChiTietXe(maXe);
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                hfMaXeDangSua.Value = maXe.ToString();
                litTieuDeForm.Text = "Cập nhật thông tin xe: " + HttpUtility.HtmlEncode(r["mauXe"] + " (" + r["bienSoXe"] + ")");
                btnLuuXe.Text = "Cập nhật xe";

                txtBienSo.Text = r["bienSoXe"].ToString();
                txtMauXe.Text = r["mauXe"].ToString();
                txtGiaThue.Text = Convert.ToDecimal(r["giaThue"]).ToString("0");
                txtHangXe.Text = Convert.ToString(r["hangXe"]);
                txtSoCho.Text = r["soCho"] == DBNull.Value ? "" : r["soCho"].ToString();
                txtHinhAnh.Text = Convert.ToString(r["hinhAnh"]);
                txtMoTa.Text = Convert.ToString(r["moTa"]);

                string tt = r["trangThai"].ToString();
                if (ddlTrangThaiXe.Items.FindByValue(tt) != null)
                {
                    ddlTrangThaiXe.SelectedValue = tt;
                }
                upFormXe.Update();
                System.Web.UI.ScriptManager.RegisterStartupScript(this, GetType(), "cuonLenForm",
                    "setTimeout(function(){ window.scrollTo({top: 0, behavior: 'smooth'}); }, 60);", true);
            }
            else if (e.CommandName == "XoaXe")
            {
                // Lấy tên xe và biển số trước khi xóa để thông báo rõ ràng thay vì hiện mã số
                string tenXeXoa = "đã chọn";
                DataTable dtXe = xuLy.LayChiTietXe(maXe);
                if (dtXe.Rows.Count > 0)
                {
                    tenXeXoa = dtXe.Rows[0]["mauXe"] + " (" + dtXe.Rows[0]["bienSoXe"] + ")";
                }

                string thongBaoLoi;
                if (xuLy.XoaXe(maXe, out thongBaoLoi))
                {
                    HienThiThanhCong("Đã xóa xe " + tenXeXoa + " khỏi kho thành công.");
                    if (hfMaXeDangSua.Value == maXe.ToString()) LamMoiForm();
                    TaiDanhSachXe();
                }
                else
                {
                    HienThiLoi("Không thể xóa xe " + tenXeXoa + ": " + thongBaoLoi);
                }
                upFormXe.Update();
            }
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        protected void btnLocXe_Click(object sender, EventArgs e)
        {
            TaiDanhSachXe();
        }

        protected void btnBoLoc_Click(object sender, EventArgs e)
        {
            txtTimXe.Text = string.Empty;
            ddlLocTrangThai.SelectedIndex = 0;
            TaiDanhSachXe();
        }

        private void LamMoiForm()
        {
            hfMaXeDangSua.Value = "0";
            litTieuDeForm.Text = "Thêm xe mới vào kho";
            btnLuuXe.Text = "Lưu xe";
            txtBienSo.Text = string.Empty;
            txtMauXe.Text = string.Empty;
            txtGiaThue.Text = string.Empty;
            txtHangXe.Text = string.Empty;
            txtSoCho.Text = string.Empty;
            txtHinhAnh.Text = string.Empty;
            txtMoTa.Text = string.Empty;
            ddlTrangThaiXe.SelectedValue = "SAN_SANG";
        }

        private void HienThiThanhCong(string msg)
        {
            pnlThanhCong.Visible = true;
            litThanhCong.Text = HttpUtility.HtmlEncode(msg);
        }

        private void HienThiLoi(string msg)
        {
            pnlLoi.Visible = true;
            litLoi.Text = HttpUtility.HtmlEncode(msg);
        }
    }
}
