<%@ Page Title="Liên hệ - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="LienHe.aspx.cs" Inherits="HeThongDatXeOto.KH.LienHe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .ban-do-khung {
            width: 100%;
            height: 360px;
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-md);
            overflow: hidden;
        }
        .ban-do-khung iframe {
            width: 100%;
            height: 100%;
            border: 0;
        }
        .dong-lien-he {
            padding: 12px 0;
            border-bottom: 1px solid var(--mau-vien);
        }
        .dong-lien-he:last-child { border-bottom: none; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Liên hệ DKD</h1>
    <p class="mo-ta-trang">Đội ngũ tư vấn sẵn sàng hỗ trợ bạn đặt xe, giải đáp thủ tục và hướng dẫn đường đến điểm nhận xe.</p>

    <div class="luoi-2-cot" style="align-items: start; margin-bottom: 24px;">
        <!-- THÔNG TIN LIÊN HỆ -->
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 14px; font-size: 18px;">Thông tin văn phòng &amp; bãi xe</h2>

            <div class="dong-lien-he">
                <div style="font-size: 12px; color: var(--mau-chu-phu);">Điểm nhận và trả xe chính</div>
                <strong>254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng</strong>
            </div>
            <div class="dong-lien-he">
                <div style="font-size: 12px; color: var(--mau-chu-phu);">Tổng đài hỗ trợ 24/7</div>
                <strong>1900 6868 &bull; 0912 345 678</strong>
            </div>
            <div class="dong-lien-he">
                <div style="font-size: 12px; color: var(--mau-chu-phu);">Email chăm sóc khách hàng</div>
                <strong>hotro@dkdcar.vn</strong>
            </div>
            <div class="dong-lien-he">
                <div style="font-size: 12px; color: var(--mau-chu-phu);">Giờ giao nhận xe trực tiếp</div>
                <strong>07:00 – 21:00 tất cả các ngày trong tuần</strong>
            </div>
        </div>

        <!-- BIỂU MẪU GỬI YÊU CẦU -->
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 14px; font-size: 18px;">Gửi lời nhắn cho chúng tôi</h2>

            <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
                <asp:Literal ID="litThanhCong" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
                <asp:Literal ID="litLoi" runat="server" />
            </asp:Panel>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtHoTen.ClientID %>">Họ và tên *</label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="o-nhap" placeholder="Nhập họ tên của bạn" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtSoDienThoai.ClientID %>">Số điện thoại *</label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="o-nhap" placeholder="VD: 0912345678" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtNoiDung.ClientID %>">Nội dung cần hỗ trợ *</label>
                <asp:TextBox ID="txtNoiDung" runat="server" TextMode="MultiLine" CssClass="o-nhap" placeholder="Nhập yêu cầu tư vấn thuê xe..." />
            </div>

            <asp:Button ID="btnGuiLienHe" runat="server" Text="Gửi yêu cầu" CssClass="btn btn-chinh" OnClick="btnGuiLienHe_Click" />
        </div>
    </div>

    <!-- BẢN ĐỒ ĐỊA ĐIỂM NHẬN XE (IFRAME GOOGLE MAPS) -->
    <div class="the-noi-dung">
        <h2 style="margin: 0 0 12px; font-size: 18px;">Bản đồ địa điểm nhận xe DKD</h2>
        <p style="margin: 0 0 14px; font-size: 14px; color: var(--mau-chu-phu);">254 Nguyễn Văn Linh, Phường Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng</p>
        <div class="ban-do-khung">
            <iframe
                title="Bản đồ điểm nhận xe DKD"
                loading="lazy"
                referrerpolicy="no-referrer-when-downgrade"
                src="https://www.google.com/maps?q=254+Nguyen+Van+Linh,+Thac+Gian,+Thanh+Khe,+Da+Nang&amp;output=embed">
            </iframe>
        </div>
    </div>
</asp:Content>
