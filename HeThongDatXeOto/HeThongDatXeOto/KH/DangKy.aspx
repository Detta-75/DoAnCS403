<%@ Page Title="Đăng ký tài khoản - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="HeThongDatXeOto.KH.DangKy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .khung-dang-ky {
            max-width: 660px;
            margin: 12px auto;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="khung-dang-ky">
        <div class="the-noi-dung" style="padding: 32px 28px;">
            <h1 class="tieu-de-trang" style="margin-bottom: 4px;">Tạo tài khoản khách hàng</h1>
            <p class="mo-ta-trang" style="margin-bottom: 22px;">Điền thông tin cá nhân và giấy tờ hợp lệ để đặt xe nhanh tại DKD.</p>

            <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
                <asp:Literal ID="litLoi" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
                Đăng ký tài khoản thành công! Bạn có thể
                <a href='<%= ResolveUrl("~/KH/DangNhap.aspx") %>' style="font-weight: 700; text-decoration: underline;">đăng nhập ngay tại đây</a>.
            </asp:Panel>

            <div class="luoi-2-cot">
                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtHoTen.ClientID %>">Họ và tên *</label>
                    <asp:TextBox ID="txtHoTen" runat="server" CssClass="o-nhap" placeholder="VD: Nguyễn Văn An" MaxLength="100" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtTenDangNhap.ClientID %>">Tên đăng nhập *</label>
                    <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="o-nhap" placeholder="VD: nguyenvanan" MaxLength="50" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtSoDienThoai.ClientID %>">Số điện thoại *</label>
                    <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="o-nhap" placeholder="VD: 0912345678" MaxLength="20" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtCCCD.ClientID %>">Số CCCD *</label>
                    <asp:TextBox ID="txtCCCD" runat="server" CssClass="o-nhap" placeholder="12 chữ số CCCD" MaxLength="20" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtBangLaiXe.ClientID %>">Số bằng lái xe *</label>
                    <asp:TextBox ID="txtBangLaiXe" runat="server" CssClass="o-nhap" placeholder="Nhập số giấy phép lái xe" MaxLength="50" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtDiaChi.ClientID %>">Địa chỉ (tùy chọn)</label>
                    <asp:TextBox ID="txtDiaChi" runat="server" CssClass="o-nhap" placeholder="Số nhà, đường, quận/huyện..." MaxLength="255" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtMatKhau.ClientID %>">Mật khẩu *</label>
                    <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" CssClass="o-nhap" placeholder="Tối thiểu 6 ký tự" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtNhapLaiMatKhau.ClientID %>">Nhập lại mật khẩu *</label>
                    <asp:TextBox ID="txtNhapLaiMatKhau" runat="server" TextMode="Password" CssClass="o-nhap" placeholder="Nhập lại mật khẩu" />
                </div>
            </div>

            <div style="margin-top: 10px;">
                <asp:Button ID="btnDangKy" runat="server" Text="Hoàn tất đăng ký" CssClass="btn btn-chinh btn-rong" style="padding: 11px;" OnClick="btnDangKy_Click" />
            </div>

            <div style="text-align: center; margin-top: 18px; font-size: 14px; color: var(--mau-chu-phu);">
                Đã có tài khoản?
                <a href='<%= ResolveUrl("~/KH/DangNhap.aspx") %>' style="font-weight: 600;">Đăng nhập</a>
            </div>
        </div>
    </div>
</asp:Content>
