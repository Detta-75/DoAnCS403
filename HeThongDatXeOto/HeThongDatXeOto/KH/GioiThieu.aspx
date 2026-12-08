<%@ Page Title="Giới thiệu - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="GioiThieu.aspx.cs" Inherits="HeThongDatXeOto.KH.GioiThieu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .buoc-so {
            width: 34px;
            height: 34px;
            border-radius: 50%;
            background: var(--mau-chinh-nhat);
            color: var(--mau-chinh);
            font-weight: 800;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            margin-bottom: 12px;
        }
        .ban-do-nho {
            width: 100%;
            height: 320px;
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-md);
            overflow: hidden;
        }
        .ban-do-nho iframe { width: 100%; height: 100%; border: 0; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Về thương hiệu DKD</h1>
    <p class="mo-ta-trang">Nền tảng cho thuê xe ô tô tự lái hiện đại, đặt trọn trải nghiệm an toàn và minh bạch lên hàng đầu.</p>

    <div class="the-noi-dung" style="margin-bottom: 24px;">
        <h2 style="margin: 0 0 10px; font-size: 20px;">Sứ mệnh của chúng tôi</h2>
        <p style="margin: 0; color: var(--mau-chu-phu);">
            <strong>DKD</strong> mang đến giải pháp thuê xe ô tô tự lái nhanh gọn cho cá nhân, gia đình và doanh nghiệp.
            Toàn bộ xe đều được kiểm định định kỳ, vệ sinh khử khuẩn trước khi giao và niêm yết giá thuê rõ ràng theo ngày.
            Khách hàng có thể tìm xe, đặt lịch, thanh toán qua VietQR và quản lý toàn bộ lịch sử chuyến đi trực tuyến.
        </p>
    </div>

    <div class="luoi-3-cot" style="margin-bottom: 24px;">
        <div class="the-noi-dung">
            <div class="buoc-so">1</div>
            <h3 style="margin: 0 0 8px; font-size: 16px;">Chọn xe phù hợp</h3>
            <p style="margin: 0; font-size: 14px; color: var(--mau-chu-phu);">Lọc nhanh theo hãng xe, số chỗ ngồi và mức giá theo nhu cầu đi công tác hay du lịch gia đình.</p>
        </div>
        <div class="the-noi-dung">
            <div class="buoc-so">2</div>
            <h3 style="margin: 0 0 8px; font-size: 16px;">Đặt lịch &amp; Thanh toán</h3>
            <p style="margin: 0; font-size: 14px; color: var(--mau-chu-phu);">Chọn ngày giờ nhận trả xe, xem tổng chi phí minh bạch và xác nhận nhanh bằng VietQR hoặc tiền mặt.</p>
        </div>
        <div class="the-noi-dung">
            <div class="buoc-so">3</div>
            <h3 style="margin: 0 0 8px; font-size: 16px;">Nhận xe &amp; Khởi hành</h3>
            <p style="margin: 0; font-size: 14px; color: var(--mau-chu-phu);">Xuất trình CCCD và bằng lái xe hợp lệ tại điểm nhận xe DKD để ký biên bản và bắt đầu hành trình.</p>
        </div>
    </div>

    <div class="the-noi-dung">
        <h2 style="margin: 0 0 10px; font-size: 18px;">Vị trí bãi xe trung tâm DKD</h2>
        <p style="margin: 0 0 14px; font-size: 14px; color: var(--mau-chu-phu);">254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng</p>
        <div class="ban-do-nho">
            <iframe
                title="Bản đồ bãi xe DKD"
                loading="lazy"
                referrerpolicy="no-referrer-when-downgrade"
                src="https://www.google.com/maps?q=254+Nguyen+Van+Linh,+Thac+Gian,+Thanh+Khe,+Da+Nang&amp;output=embed">
            </iframe>
        </div>
    </div>
</asp:Content>
