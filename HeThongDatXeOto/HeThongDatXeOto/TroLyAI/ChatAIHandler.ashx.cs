using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;

namespace HeThongDatXeOto.TroLyAI
{
    /// <summary>
    /// HTTP Handler bảo mật cho Trợ lý AI DKD:
    /// - Chống XSS: mã hóa HTML mọi dữ liệu người dùng và DB trước khi trả về hộp chat
    /// - Giới hạn độ dài tin nhắn (300 ký tự) và chặn spam tốc độ gửi (rate-limit trong Session)
    /// - Lưu ngữ cảnh đa lượt trong Session và hỗ trợ nhận SĐT yêu cầu nhân viên gọi lại (P3 #13)
    /// </summary>
    public class ChatAIHandler : IHttpHandler, IRequiresSessionState
    {
        private const string SESSION_NGU_CANH = "DKD_AI_NguCanh";
        private const string SESSION_RATE_QUEUE = "DKD_AI_RateQueue";
        private const string SESSION_LAST_UNANSWERED = "DKD_AI_LastUnanswered";

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            JavaScriptSerializer json = new JavaScriptSerializer();

            try
            {
                XuLy xuLy = new XuLy();
                string action = (context.Request["action"] ?? "").Trim().ToLowerInvariant();

                // 1. Tải lịch sử hội thoại cũ của khách hàng đã đăng nhập (đã mã hóa HTML an toàn XSS)
                if (context.Request.HttpMethod == "GET" && action == "history")
                {
                    bool daDangNhap = PhanQuyen.DaDangNhap();
                    List<object> danhSach = new List<object>();

                    if (daDangNhap)
                    {
                        DataTable dt = xuLy.LayLichSuTroLyAI(PhanQuyen.LayMaNguoiDung(), 20);
                        foreach (DataRow r in dt.Rows)
                        {
                            string tin = Convert.ToString(r["tinNhan"]);
                            string ph = Convert.ToString(r["phanHoi"]);
                            danhSach.Add(new
                            {
                                tinNhan = tin,
                                tinNhanHtml = MaHoaHtmlAnToan(tin),
                                phanHoi = ph,
                                phanHoiHtml = MaHoaHtmlAnToan(ph),
                                thoiGian = r["thoiGianTao"] == DBNull.Value
                                    ? ""
                                    : Convert.ToDateTime(r["thoiGianTao"]).ToString("HH:mm dd/MM")
                            });
                        }
                    }

                    context.Response.Write(json.Serialize(new
                    {
                        ok = true,
                        daDangNhap = daDangNhap,
                        hoTen = daDangNhap ? HttpUtility.HtmlEncode(PhanQuyen.LayHoTen()) : "",
                        hotline = CauHinhAI.Hotline,
                        lichSu = danhSach
                    }));
                    return;
                }

                // 2. Xử lý để lại số điện thoại yêu cầu nhân viên gọi lại (P3 #13)
                if (context.Request.HttpMethod == "POST" && action == "callback")
                {
                    string loiRate;
                    if (!KiemTraTocDoGui(context, out loiRate))
                    {
                        context.Response.Write(json.Serialize(new { ok = false, loi = loiRate }));
                        return;
                    }

                    string sdt = (context.Request.Form["sdt"] ?? "").Trim();
                    string ghiChu = (context.Request.Form["ghiChu"] ?? "").Trim();
                    if (!Regex.IsMatch(sdt, @"^0[0-9]{9,10}$"))
                    {
                        context.Response.Write(json.Serialize(new { ok = false, loi = "Số điện thoại chưa hợp lệ (gồm 10–11 chữ số, bắt đầu bằng số 0)." }));
                        return;
                    }

                    int? maNguoiDung = PhanQuyen.DaDangNhap() ? (int?)PhanQuyen.LayMaNguoiDung() : null;
                    string cauTruoc = context.Session != null && context.Session[SESSION_LAST_UNANSWERED] != null
                        ? context.Session[SESSION_LAST_UNANSWERED].ToString()
                        : "Yêu cầu nhân viên gọi lại tư vấn";
                    string noiDungLuu = string.IsNullOrEmpty(ghiChu) ? cauTruoc : cauTruoc + " | Ghi chú: " + ghiChu;
                    string phanHoi = string.Format("Đã tiếp nhận SĐT {0}. Tư vấn viên DKD sẽ liên hệ lại với bạn trong thời gian sớm nhất (Hotline hỗ trợ ngay: {1}).",
                        sdt, CauHinhAI.Hotline);

                    xuLy.LuuLichSuTroLyAI(maNguoiDung, noiDungLuu, phanHoi, true, sdt);

                    context.Response.Write(json.Serialize(new
                    {
                        ok = true,
                        phanHoi = phanHoi,
                        phanHoiHtml = MaHoaHtmlAnToan(phanHoi),
                        thoiGian = DateTime.Now.ToString("HH:mm dd/MM")
                    }));
                    return;
                }

                // 3. Xử lý tin nhắn chat thông thường
                if (context.Request.HttpMethod == "POST")
                {
                    // Chặn gửi quá nhanh (rate-limit - P1 #1)
                    string loiRate;
                    if (!KiemTraTocDoGui(context, out loiRate))
                    {
                        context.Response.Write(json.Serialize(new { ok = false, loi = loiRate }));
                        return;
                    }

                    string tinNhan = (context.Request.Form["tinNhan"] ?? "").Trim();
                    if (string.IsNullOrEmpty(tinNhan))
                    {
                        context.Response.Write(json.Serialize(new { ok = false, loi = "Vui lòng nhập nội dung câu hỏi." }));
                        return;
                    }

                    // Giới hạn độ dài tin nhắn (300 ký tự - P1 #1)
                    if (tinNhan.Length > CauHinhAI.DoDaiTinNhanToiDa)
                    {
                        context.Response.Write(json.Serialize(new
                        {
                            ok = false,
                            loi = string.Format("Tin nhắn tối đa {0} ký tự (bạn đang nhập {1} ký tự).", CauHinhAI.DoDaiTinNhanToiDa, tinNhan.Length)
                        }));
                        return;
                    }

                    int? maNguoiDung = PhanQuyen.DaDangNhap() ? (int?)PhanQuyen.LayMaNguoiDung() : null;
                    int? maXeDangXem = null;
                    int tempMaXe;
                    if (int.TryParse(context.Request.Form["maXe"], out tempMaXe) && tempMaXe > 0)
                    {
                        maXeDangXem = tempMaXe;
                    }

                    NguCanhChatAI nguCanh = LayHoacTaoNguCanh(context);
                    BoNaoAI boNao = new BoNaoAI();
                    PhanHoiAI ketQua = boNao.XuLyTinNhan(tinNhan, maNguoiDung, maXeDangXem, nguCanh);

                    if (context.Session != null)
                    {
                        context.Session[SESSION_NGU_CANH] = nguCanh;
                        if (ketQua.ChuaTraLoiDuoc)
                        {
                            context.Session[SESSION_LAST_UNANSWERED] = tinNhan;
                        }
                    }

                    // Lưu lịch sử vào TroLyAI_LichSu kèm cờ chưa trả lời được
                    xuLy.LuuLichSuTroLyAI(maNguoiDung, tinNhan, ketQua.NoiDung, ketQua.ChuaTraLoiDuoc, null);

                    context.Response.Write(json.Serialize(new
                    {
                        ok = true,
                        tinNhanHtml = MaHoaHtmlAnToan(tinNhan),
                        phanHoi = ketQua.NoiDung,
                        phanHoiHtml = MaHoaHtmlAnToan(ketQua.NoiDung),
                        theXe = ketQua.TheXe,
                        goiY = ketQua.GoiY,
                        hienFormGoiLai = ketQua.HienFormGoiLai,
                        hotline = CauHinhAI.Hotline,
                        thoiGian = DateTime.Now.ToString("HH:mm dd/MM")
                    }));
                    return;
                }

                context.Response.Write(json.Serialize(new { ok = false, loi = "Yêu cầu không hợp lệ." }));
            }
            catch (Exception ex)
            {
                context.Response.Write(json.Serialize(new
                {
                    ok = false,
                    loi = "Trợ lý AI tạm bận, bạn vui lòng thử lại sau. (" + HttpUtility.HtmlEncode(ex.Message) + ")"
                }));
            }
        }

        // Chặn gửi quá nhanh: tối thiểu 1.5s giữa 2 tin và tối đa 20 tin / 60 giây
        private bool KiemTraTocDoGui(HttpContext context, out string thongBaoLoi)
        {
            thongBaoLoi = string.Empty;
            if (context.Session == null) return true;

            Queue<DateTime> mocThoiGian = context.Session[SESSION_RATE_QUEUE] as Queue<DateTime>;
            if (mocThoiGian == null)
            {
                mocThoiGian = new Queue<DateTime>();
                context.Session[SESSION_RATE_QUEUE] = mocThoiGian;
            }

            DateTime bayGio = DateTime.UtcNow;
            while (mocThoiGian.Count > 0 && (bayGio - mocThoiGian.Peek()).TotalSeconds > 60)
            {
                mocThoiGian.Dequeue();
            }

            if (mocThoiGian.Count > 0)
            {
                DateTime lanCuoi = DateTime.MinValue;
                foreach (DateTime dt in mocThoiGian) lanCuoi = dt;
                if ((bayGio - lanCuoi).TotalSeconds < CauHinhAI.KhoangCachGuiToiThieuGiay)
                {
                    thongBaoLoi = "Bạn đang gửi tin quá nhanh, vui lòng đợi 1–2 giây rồi gửi tiếp nhé.";
                    return false;
                }
            }

            if (mocThoiGian.Count >= CauHinhAI.SoTinToiDaMoiPhut)
            {
                thongBaoLoi = "Bạn đã đạt giới hạn 20 tin nhắn/phút. Vui lòng đợi một lát rồi tiếp tục.";
                return false;
            }

            mocThoiGian.Enqueue(bayGio);
            return true;
        }

        private NguCanhChatAI LayHoacTaoNguCanh(HttpContext context)
        {
            if (context.Session == null) return new NguCanhChatAI();
            NguCanhChatAI nc = context.Session[SESSION_NGU_CANH] as NguCanhChatAI;
            if (nc == null)
            {
                nc = new NguCanhChatAI();
                context.Session[SESSION_NGU_CANH] = nc;
            }
            return nc;
        }

        // Mã hóa HTML chuẩn phía server để ngăn chặn hoàn toàn XSS (P1 #1)
        private static string MaHoaHtmlAnToan(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return HttpUtility.HtmlEncode(text).Replace("\r\n", "<br/>").Replace("\n", "<br/>");
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
