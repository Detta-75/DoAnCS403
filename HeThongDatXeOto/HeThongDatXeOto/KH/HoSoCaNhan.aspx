<%@ Page Title="Hồ sơ cá nhân - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="HoSoCaNhan.aspx.cs" Inherits="HeThongDatXeOto.KH.HoSoCaNhan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Hồ sơ cá nhân</h1>
    <p class="mo-ta-trang">Xem và cập nhật thông tin liên hệ, giấy tờ thuê xe cũng như mật khẩu đăng nhập.</p>

    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <div class="luoi-2-cot" style="align-items: start;">
        <!-- CẬP NHẬT THÔNG TIN HỒ SƠ -->
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 18px; font-size: 18px;">Thông tin cá nhân</h2>

            <div class="nhom-form">
                <label class="nhan-form">Tên đăng nhập</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="o-nhap" ReadOnly="true" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtHoTen.ClientID %>">Họ và tên *</label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="o-nhap" MaxLength="100" />
            </div>

            <asp:Panel ID="pnlThongTinKhachHang" runat="server">
                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtSoDienThoai.ClientID %>">Số điện thoại *</label>
                    <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="o-nhap" MaxLength="20" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtCCCD.ClientID %>">Số CCCD *</label>
                    <asp:TextBox ID="txtCCCD" runat="server" CssClass="o-nhap" MaxLength="20" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtBangLaiXe.ClientID %>">Số bằng lái xe *</label>
                    <asp:TextBox ID="txtBangLaiXe" runat="server" CssClass="o-nhap" MaxLength="50" />
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtDiaChi.ClientID %>">Địa chỉ</label>
                    <asp:TextBox ID="txtDiaChi" runat="server" CssClass="o-nhap" MaxLength="255" />
                </div>
            </asp:Panel>

            <asp:Button ID="btnLuuHoSo" runat="server" Text="Lưu thay đổi" CssClass="btn btn-chinh" OnClick="btnLuuHoSo_Click" />
        </div>

        <!-- ĐỔI MẬT KHẨU -->
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 18px; font-size: 18px;">Đổi mật khẩu</h2>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtMatKhauCu.ClientID %>">Mật khẩu hiện tại *</label>
                <asp:TextBox ID="txtMatKhauCu" runat="server" TextMode="Password" CssClass="o-nhap" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtMatKhauMoi.ClientID %>">Mật khẩu mới *</label>
                <asp:TextBox ID="txtMatKhauMoi" runat="server" TextMode="Password" CssClass="o-nhap" placeholder="Tối thiểu 6 ký tự" />
            </div>

            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtXacNhanMatKhau.ClientID %>">Xác nhận mật khẩu mới *</label>
                <asp:TextBox ID="txtXacNhanMatKhau" runat="server" TextMode="Password" CssClass="o-nhap" />
            </div>

            <asp:Button ID="btnDoiMatKhau" runat="server" Text="Cập nhật mật khẩu" CssClass="btn btn-vien" OnClick="btnDoiMatKhau_Click" />
        </div>
    </div>
</asp:Content>
