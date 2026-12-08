<%@ Page Title="Thanh toán đơn thuê xe - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ThanhToan.aspx.cs" Inherits="HeThongDatXeOto.KH.ThanhToan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .thanh-toan-luoi {
            display: grid;
            grid-template-columns: 1.15fr 1fr;
            gap: 24px;
            align-items: start;
        }
        .ds-phuong-thuc table { width: 100%; border-collapse: separate; border-spacing: 0 10px; }
        .ds-phuong-thuc td {
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-sm);
            padding: 12px 14px;
            background: var(--mau-nen);
        }
        .ds-phuong-thuc label {
            margin-left: 8px;
            font-weight: 600;
            cursor: pointer;
        }
        .khung-qr {
            text-align: center;
            padding: 20px;
            background: var(--mau-nen);
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-md);
        }
        .khung-qr img {
            width: 230px;
            height: 230px;
            object-fit: contain;
            margin: 0 auto 14px;
            border-radius: var(--bo-goc-sm);
            background: #FFFFFF;
            padding: 8px;
            border: 1px solid var(--mau-vien);
        }
        .dong-tt {
            display: flex;
            justify-content: space-between;
            padding: 9px 0;
            border-bottom: 1px solid var(--mau-vien);
            font-size: 14px;
            gap: 12px;
        }
        .dong-tt:last-child { border-bottom: none; }
        @media (max-width: 820px) {
            .thanh-toan-luoi { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Thanh toán đơn thuê xe</h1>
    <p class="mo-ta-trang">Chọn phương thức thanh toán phù hợp hoặc quét mã VietQR để xác nhận đơn nhanh chóng.</p>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
        <div style="margin-top: 10px;">
            <a href='<%= ResolveUrl("~/KH/LichSuThue.aspx") %>' class="btn btn-chinh btn-nho">Xem đơn của tôi</a>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlNoiDungThanhToan" runat="server">
        <asp:HiddenField ID="hfMaDatXe" runat="server" />

        <div class="thanh-toan-luoi">
            <!-- CỘT TRÁI: THÔNG TIN ĐƠN & CHỌN HÌNH THỨC THANH TOÁN -->
            <div class="the-noi-dung">
                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 14px; gap: 10px;">
                    <h2 style="margin: 0; font-size: 18px;">Đơn #<asp:Literal ID="litMaDatXe" runat="server" /></h2>
                    <asp:Literal ID="litTrangThaiBadge" runat="server" />
                </div>

                <div class="dong-tt">
                    <span style="color: var(--mau-chu-phu);">Xe thuê</span>
                    <strong><asp:Literal ID="litTenXe" runat="server" /> (<asp:Literal ID="litBienSo" runat="server" />)</strong>
                </div>
                <div class="dong-tt">
                    <span style="color: var(--mau-chu-phu);">Thời gian nhận</span>
                    <span><asp:Literal ID="litNgayBatDau" runat="server" /></span>
                </div>
                <div class="dong-tt">
                    <span style="color: var(--mau-chu-phu);">Thời gian trả</span>
                    <span><asp:Literal ID="litNgayKetThuc" runat="server" /></span>
                </div>
                <div class="dong-tt">
                    <span style="font-weight: 700;">Số tiền cần thanh toán</span>
                    <strong style="font-size: 20px; color: var(--mau-chinh);"><asp:Literal ID="litTongTien" runat="server" /></strong>
                </div>

                <h3 style="margin: 22px 0 8px; font-size: 16px;">Chọn hình thức thanh toán</h3>
                <div class="ds-phuong-thuc">
                    <asp:RadioButtonList ID="rblPhuongThuc" runat="server" RepeatDirection="Vertical">
                        <asp:ListItem Text="Chuyển khoản ngân hàng (Quét mã VietQR)" Value="CHUYEN_KHOAN" Selected="True" />
                        <asp:ListItem Text="Thẻ ngân hàng nội địa / Quốc tế" Value="THE" />
                        <asp:ListItem Text="Ví điện tử (MoMo / ZaloPay)" Value="VI_DIEN_TU" />
                        <asp:ListItem Text="Thanh toán tiền mặt khi nhận xe" Value="TIEN_MAT" />
                    </asp:RadioButtonList>
                </div>

                <div style="margin-top: 18px; display: flex; gap: 10px; flex-wrap: wrap;">
                    <asp:Button ID="btnXacNhanThanhToan" runat="server" Text="Xác nhận đã thanh toán" CssClass="btn btn-chinh" OnClick="btnXacNhanThanhToan_Click" />
                    <a href='<%= ResolveUrl("~/KH/LichSuThue.aspx") %>' class="btn btn-vien">Quay lại đơn của tôi</a>
                </div>
            </div>

            <!-- CỘT PHẢI: MÃ VIETQR -->
            <div class="the-noi-dung">
                <h2 style="margin: 0 0 14px; font-size: 18px;">Mã QR chuyển khoản VietQR</h2>

                <div class="khung-qr">
                    <img id="imgVietQR" src="<%= UrlVietQR %>" alt="Mã QR VietQR DKD"
                         onerror="this.style.display='none'; document.getElementById('qrFallbackSvg').style.display='inline-block';" />

                    <!-- QR SVG dự phòng khi chạy offline không có Internet -->
                    <svg id="qrFallbackSvg" style="display:none; background:#fff; padding:12px; border-radius:8px; border:1px solid #E2E8F0; margin-bottom:14px;" width="210" height="210" viewBox="0 0 100 100" xmlns="http://www.w3.org/2000/svg">
                        <rect width="100" height="100" fill="#FFFFFF" />
                        <rect x="6" y="6" width="26" height="26" fill="none" stroke="#0F172A" stroke-width="5" />
                        <rect x="13" y="13" width="12" height="12" fill="#1D4ED8" />
                        <rect x="68" y="6" width="26" height="26" fill="none" stroke="#0F172A" stroke-width="5" />
                        <rect x="75" y="13" width="12" height="12" fill="#1D4ED8" />
                        <rect x="6" y="68" width="26" height="26" fill="none" stroke="#0F172A" stroke-width="5" />
                        <rect x="13" y="75" width="12" height="12" fill="#1D4ED8" />
                        <rect x="40" y="12" width="8" height="8" fill="#0F172A" />
                        <rect x="52" y="20" width="8" height="8" fill="#0F172A" />
                        <rect x="40" y="38" width="20" height="20" rx="4" fill="#1D4ED8" />
                        <text x="50" y="51" text-anchor="middle" fill="#FFFFFF" font-size="7" font-weight="800" font-family="Segoe UI,Arial">DKD</text>
                        <rect x="42" y="68" width="8" height="8" fill="#0F172A" />
                        <rect x="56" y="68" width="10" height="10" fill="#0F172A" />
                        <rect x="72" y="72" width="16" height="16" fill="#0F172A" />
                    </svg>

                    <div style="text-align: left; background: #FFFFFF; border: 1px solid var(--mau-vien); border-radius: var(--bo-goc-sm); padding: 14px;">
                        <div class="dong-tt">
                            <span style="color: var(--mau-chu-phu);">Ngân hàng</span>
                            <strong>BIDV</strong>
                        </div>
                        <div class="dong-tt">
                            <span style="color: var(--mau-chu-phu);">Số tài khoản</span>
                            <strong>5650539990</strong>
                        </div>
                        <div class="dong-tt">
                            <span style="color: var(--mau-chu-phu);">Chủ tài khoản</span>
                            <strong>LE TRAN CONG DAT</strong>
                        </div>
                        <div class="dong-tt">
                            <span style="color: var(--mau-chu-phu);">Nội dung CK</span>
                            <strong style="color: var(--mau-chinh);"><asp:Literal ID="litNoiDungCK" runat="server" /></strong>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
