using System;
using System.Collections.Generic;

namespace HeThongDatXeOto.TroLyAI
{
    /// <summary>
    /// Lưu trữ ngữ cảnh hội thoại đa lượt của khách hàng trong Session
    /// giúp Trợ lý AI hiểu câu nối tiếp và hỏi lại từng thông tin còn thiếu.
    /// </summary>
    [Serializable]
    public class NguCanhChatAI
    {
        public int? SoNguoi { get; set; }
        public int? SoCho { get; set; }
        public int? SoNgay { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }
        public decimal? NganSachTong { get; set; }
        public string MucDich { get; set; }
        public int? MaXeDangBan { get; set; }
        public List<int> DanhSachMaXeVuaGoiY { get; set; }
        public string DangHoiBoSung { get; set; } // "", "SO_NGUOI", "SO_NGAY"

        public NguCanhChatAI()
        {
            DanhSachMaXeVuaGoiY = new List<int>();
        }
    }
}
