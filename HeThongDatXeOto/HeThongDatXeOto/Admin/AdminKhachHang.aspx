<%@ Page Title="Quản lý khách hàng - DKD Admin" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminKhachHang.aspx.cs" Inherits="HeThongDatXeOto.Admin.AdminKhachHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContent" runat="server">
    Quản lý khách hàng
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upKhachHang" runat="server">
        <ContentTemplate>
    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <!-- HỘP THOẠI KHÓA / MỞ KHÓA TÀI KHOẢN (NỔI GIỮA MÀN HÌNH) -->
    <asp:Panel ID="pnlKhoaMo" runat="server" Visible="false" CssClass="admin-modal-nen">
        <div class="admin-modal-hop nho">
            <asp:HiddenField ID="hfMaKHKhoaMo" runat="server" />
            <asp:HiddenField ID="hfHanhDongKhoa" runat="server" />
            <div class="admin-modal-dau">
                <h3 style="margin: 0; font-size: 17px;">
                    <asp:Literal ID="litTieuDeKhoaMo" runat="server" />
                </h3>
            </div>
            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtLyDoKhoaMo.ClientID %>">Lý do thực hiện (ghi vào NhatKyKhoaTaiKhoan) *</label>
                <asp:TextBox ID="txtLyDoKhoaMo" runat="server" CssClass="o-nhap" placeholder="Nhập lý do khóa hoặc mở khóa tài khoản..." MaxLength="255" />
            </div>
            <div style="display: flex; gap: 10px; justify-content: flex-end;">
                <asp:Button ID="btnDongKhoaMo" runat="server" Text="Đóng" CssClass="btn btn-vien" OnClick="btnDongKhoaMo_Click" />
                <asp:Button ID="btnXacNhanKhoaMo" runat="server" Text="Xác nhận" CssClass="btn btn-chinh" OnClick="btnXacNhanKhoaMo_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- HỘP THOẠI XEM HỒ SƠ CHI TIẾT & NHẬT KÝ KHÓA (NỔI GIỮA MÀN HÌNH) -->
    <asp:Panel ID="pnlHoSoChiTiet" runat="server" Visible="false" CssClass="admin-modal-nen">
        <div class="admin-modal-hop">
            <div class="admin-modal-dau">
                <h3 style="margin: 0; font-size: 18px;">Hồ sơ khách hàng: <asp:Literal ID="litHoTenChiTiet" runat="server" /></h3>
                <asp:Button ID="btnDongHoSo" runat="server" Text="Đóng" CssClass="btn btn-vien btn-nho" OnClick="btnDongHoSo_Click" />
            </div>

            <div class="luoi-2-cot" style="margin-bottom: 18px; font-size: 14px; background: var(--mau-nen); padding: 14px 16px; border-radius: 10px; border: 1px solid var(--mau-vien);">
                <div><span style="color: var(--mau-chu-phu);">Tên đăng nhập:</span> <strong><asp:Literal ID="litTenDNChiTiet" runat="server" /></strong></div>
                <div><span style="color: var(--mau-chu-phu);">Số điện thoại:</span> <strong><asp:Literal ID="litSDTChiTiet" runat="server" /></strong></div>
                <div><span style="color: var(--mau-chu-phu);">CCCD:</span> <strong><asp:Literal ID="litCCCDChiTiet" runat="server" /></strong></div>
                <div><span style="color: var(--mau-chu-phu);">Bằng lái xe:</span> <strong><asp:Literal ID="litBangLaiChiTiet" runat="server" /></strong></div>
                <div style="grid-column: 1 / -1;"><span style="color: var(--mau-chu-phu);">Địa chỉ:</span> <strong><asp:Literal ID="litDiaChiChiTiet" runat="server" /></strong></div>
            </div>

            <h4 style="margin: 0 0 10px; font-size: 15px;">Nhật ký khóa / mở khóa tài khoản</h4>
            <div class="khung-bang">
                <table class="bang-du-lieu">
                    <thead>
                        <tr>
                            <th>Thời gian</th>
                            <th>Hành động</th>
                            <th>Lý do</th>
                            <th>Quản trị viên</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptNhatKy" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Convert.ToDateTime(Eval("thoiGian")).ToString("dd/MM/yyyy HH:mm") %></td>
                                    <td>
                                        <span class='<%# Eval("hanhDong").ToString() == "KHOA" ? "badge badge-danger" : "badge badge-success" %>'>
                                            <%# Eval("hanhDong").ToString() == "KHOA" ? "Khóa tài khoản" : "Mở khóa" %>
                                        </span>
                                    </td>
                                    <td><%# Server.HtmlEncode(Convert.ToString(Eval("lyDo"))) %></td>
                                    <td><%# Server.HtmlEncode(Eval("tenQuanTri").ToString()) %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlKhongCoNhatKy" runat="server" Visible="false" style="padding: 12px 0; font-size: 13px; color: var(--mau-chu-phu);">
                Tài khoản này chưa có lịch sử khóa hoặc mở khóa nào.
            </asp:Panel>
        </div>
    </asp:Panel>

    <!-- BỘ LỌC KHÁCH HÀNG -->
    <asp:Panel ID="pnlBoLocKH" runat="server" DefaultButton="btnTimKH" CssClass="the-noi-dung" style="margin-bottom: 18px; padding: 16px 20px;">
        <div class="luoi-3-cot" style="align-items: end;">
            <div>
                <label class="nhan-form" for="<%= txtTimKH.ClientID %>">Tìm khách hàng</label>
                <asp:TextBox ID="txtTimKH" runat="server" CssClass="o-nhap" placeholder="Họ tên, tên đăng nhập, SĐT, CCCD..." />
            </div>
            <div>
                <label class="nhan-form" for="<%= ddlTrangThaiKH.ClientID %>">Trạng thái tài khoản</label>
                <asp:DropDownList ID="ddlTrangThaiKH" runat="server" CssClass="o-nhap">
                    <asp:ListItem Text="-- Tất cả --" Value="" />
                    <asp:ListItem Text="Hoạt động (HOAT_DONG)" Value="HOAT_DONG" />
                    <asp:ListItem Text="Bị khóa (BI_KHOA)" Value="BI_KHOA" />
                </asp:DropDownList>
            </div>
            <div style="display: flex; gap: 8px;">
                <asp:Button ID="btnTimKH" runat="server" Text="Tìm kiếm" CssClass="btn btn-chinh" OnClick="btnTimKH_Click" />
                <asp:Button ID="btnDatLaiKH" runat="server" Text="Tất cả" CssClass="btn btn-vien" OnClick="btnDatLaiKH_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- BẢNG DANH SÁCH KHÁCH HÀNG -->
    <div class="khung-bang">
        <table class="bang-du-lieu">
            <thead>
                <tr>
                    <th>STT</th>
                    <th>Khách hàng</th>
                    <th>SĐT / CCCD</th>
                    <th>Bằng lái</th>
                    <th>Số đơn</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptKhachHang" runat="server" OnItemCommand="rptKhachHang_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><strong><%# Container.ItemIndex + 1 %></strong></td>
                            <td>
                                <div style="font-weight: 600;"><%# Server.HtmlEncode(Eval("hoTen").ToString()) %></div>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);">@<%# Server.HtmlEncode(Eval("tenDangNhap").ToString()) %></div>
                            </td>
                            <td style="font-size: 13px;">
                                <div><%# Server.HtmlEncode(Eval("soDienThoai").ToString()) %></div>
                                <div style="color: var(--mau-chu-phu);">CCCD: <%# Server.HtmlEncode(Eval("cccd").ToString()) %></div>
                            </td>
                            <td><%# Server.HtmlEncode(Eval("bangLaiXe").ToString()) %></td>
                            <td><strong><%# Eval("soDonThue") %></strong></td>
                            <td>
                                <span class='<%# Eval("trangThai").ToString() == "HOAT_DONG" ? "badge badge-success" : "badge badge-danger" %>'>
                                    <%# Eval("trangThai").ToString() == "HOAT_DONG" ? "Hoạt động" : "Bị khóa" %>
                                </span>
                                <%# Eval("trangThai").ToString() == "BI_KHOA" && !string.IsNullOrEmpty(Convert.ToString(Eval("lyDoKhoa"))) ? "<div style='font-size:12px;color:#B91C1C;margin-top:4px;max-width:220px;'>" + Server.HtmlEncode(Eval("lyDoKhoa").ToString()) + "</div>" : "" %>
                            </td>
                            <td>
                                <div style="display: flex; gap: 6px; flex-wrap: wrap;">
                                    <asp:LinkButton ID="btnXemHoSo" runat="server" CommandName="XemHoSo" CommandArgument='<%# Eval("maNguoiDung") %>' CssClass="btn btn-vien btn-nho">Hồ sơ</asp:LinkButton>

                                    <asp:LinkButton ID="btnMoKhoaForm" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "HOAT_DONG" %>'
                                        CommandName="MoFormKhoa" CommandArgument='<%# Eval("maNguoiDung") + "|" + Eval("hoTen") %>'
                                        CssClass="btn btn-nguy-hiem btn-nho">Khóa</asp:LinkButton>

                                    <asp:LinkButton ID="btnMoFormMoKhoa" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "BI_KHOA" %>'
                                        CommandName="MoFormMoKhoa" CommandArgument='<%# Eval("maNguoiDung") + "|" + Eval("hoTen") %>'
                                        CssClass="btn btn-thanh-cong btn-nho">Mở khóa</asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
    <asp:Panel ID="pnlKhongCoKH" runat="server" Visible="false" CssClass="khung-trong" style="margin-top: 14px; padding: 28px 16px;">
        Không tìm thấy khách hàng nào phù hợp với điều kiện tìm kiếm.
    </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
