<%@ Page Title="Đăng nhập - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="HeThongDatXeOto.KH.DangNhap" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .khung-auth {
            max-width: 440px;
            margin: 24px auto;
        }
        .auth-dau {
            text-align: center;
            margin-bottom: 24px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="khung-auth">
        <div class="the-noi-dung" style="padding: 32px 28px;">
            <div class="auth-dau">
                <!-- Logo DKD SVG inline dùng tại trang đăng nhập -->
                <div style="display: inline-flex; justify-content: center; margin-bottom: 12px;">
                    <svg width="56" height="56" viewBox="0 0 44 44" fill="none" xmlns="http://www.w3.org/2000/svg" role="img" aria-label="Logo DKD">
                        <rect width="44" height="44" rx="12" fill="#1D4ED8" />
                        <path d="M9 13H35" stroke="#93C5FD" stroke-width="1.5" stroke-linecap="round" opacity="0.55" />
                        <text x="22" y="28" text-anchor="middle" fill="#FFFFFF" font-family="Segoe UI, Arial, sans-serif" font-size="14" font-weight="800" letter-spacing="0.8">DKD</text>
                        <path d="M13 34H31" stroke="#BFDBFE" stroke-width="2" stroke-linecap="round" />
                    </svg>
                </div>
                <h1 class="tieu-de-trang" style="font-size: 24px; margin-bottom: 4px;">Đăng nhập DKD</h1>
                <p style="margin: 0; font-size: 14px; color: var(--mau-chu-phu);">Đăng nhập để đặt xe và theo dõi chuyến đi của bạn</p>
            </div>

            <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
                <asp:Literal ID="litLoi" runat="server" />
            </asp:Panel>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtTenDangNhap.ClientID %>">Tên đăng nhập</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="o-nhap" placeholder="Nhập tên đăng nhập" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtMatKhau.ClientID %>">Mật khẩu</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" CssClass="o-nhap" placeholder="Nhập mật khẩu" />
            </div>

            <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn btn-chinh btn-rong" style="padding: 11px;" OnClick="btnDangNhap_Click" />

            <div style="text-align: center; margin-top: 20px; font-size: 14px; color: var(--mau-chu-phu);">
                Chưa có tài khoản?
                <a href='<%= ResolveUrl("~/KH/DangKy.aspx") %>' style="font-weight: 600;">Đăng ký ngay</a>
            </div>
        </div>
    </div>
</asp:Content>
