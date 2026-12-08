<%@ Page Title="Quản lý đơn hàng - DKD Admin" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDonHang.aspx.cs" Inherits="HeThongDatXeOto.Admin.AdminDonHang" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContent" runat="server">
    Quản lý đơn đặt xe
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upDonHang" runat="server">
        <ContentTemplate>
    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <!-- HỘP THOẠI NHẬP LÝ DO HỦY ĐƠN (NỔI GIỮA MÀN HÌNH) -->
    <asp:Panel ID="pnlHuyDon" runat="server" Visible="false" CssClass="admin-modal-nen">
        <div class="admin-modal-hop nho">
            <asp:HiddenField ID="hfMaDonHuy" runat="server" />
            <div class="admin-modal-dau">
                <h3 style="margin: 0; font-size: 17px; color: var(--mau-nguy-hiem);">
                    Hủy đơn thuê xe: <asp:Literal ID="litMaDonHuy" runat="server" />
                </h3>
            </div>
            <div class="nhom-form">
                <label class="nhan-form" for="<%= txtLyDoHuy.ClientID %>">Lý do hủy đơn *</label>
                <asp:TextBox ID="txtLyDoHuy" runat="server" CssClass="o-nhap" placeholder="Nhập lý do hủy để thông báo cho khách hàng..." MaxLength="255" />
            </div>
            <div style="display: flex; gap: 10px; justify-content: flex-end;">
                <asp:Button ID="btnDongHuy" runat="server" Text="Quay lại" CssClass="btn btn-vien" OnClick="btnDongHuy_Click" />
                <asp:Button ID="btnXacNhanHuy" runat="server" Text="Xác nhận hủy đơn" CssClass="btn btn-nguy-hiem" OnClick="btnXacNhanHuy_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- BỘ LỌC ĐƠN HÀNG -->
    <asp:Panel ID="pnlBoLocDon" runat="server" DefaultButton="btnLocDon" CssClass="the-noi-dung" style="margin-bottom: 18px; padding: 16px 20px;">
        <div class="luoi-3-cot" style="align-items: end;">
            <div>
                <label class="nhan-form" for="<%= txtTimDon.ClientID %>">Tìm kiếm đơn</label>
                <asp:TextBox ID="txtTimDon" runat="server" CssClass="o-nhap" placeholder="Tên khách, SĐT, tên xe, biển số..." />
            </div>
            <div>
                <label class="nhan-form" for="<%= ddlTrangThaiDon.ClientID %>">Trạng thái đơn</label>
                <asp:DropDownList ID="ddlTrangThaiDon" runat="server" CssClass="o-nhap">
                    <asp:ListItem Text="-- Tất cả trạng thái --" Value="" />
                    <asp:ListItem Text="Chờ thanh toán" Value="CHO_THANH_TOAN" />
                    <asp:ListItem Text="Đã xác nhận" Value="DA_XAC_NHAN" />
                    <asp:ListItem Text="Đang di chuyển" Value="DANG_DI_CHUYEN" />
                    <asp:ListItem Text="Đã hoàn thành" Value="DA_HOAN_THANH" />
                    <asp:ListItem Text="Đã hủy" Value="DA_HUY" />
                </asp:DropDownList>
            </div>
            <div style="display: flex; gap: 8px;">
                <asp:Button ID="btnLocDon" runat="server" Text="Lọc đơn" CssClass="btn btn-chinh" OnClick="btnLocDon_Click" />
                <asp:Button ID="btnDatLaiDon" runat="server" Text="Tất cả" CssClass="btn btn-vien" OnClick="btnDatLaiDon_Click" />
            </div>
        </div>
    </asp:Panel>

    <!-- BẢNG DANH SÁCH ĐƠN HÀNG -->
    <div class="khung-bang">
        <table class="bang-du-lieu">
            <thead>
                <tr>
                    <th>STT</th>
                    <th>Khách hàng</th>
                    <th>Xe thuê</th>
                    <th>Thời gian</th>
                    <th>Tổng tiền</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptDonHang" runat="server" OnItemCommand="rptDonHang_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><strong><%# Container.ItemIndex + 1 %></strong></td>
                            <td>
                                <div style="font-weight: 600;"><%# Server.HtmlEncode(Eval("hoTen").ToString()) %></div>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# Server.HtmlEncode(Eval("soDienThoai").ToString()) %></div>
                            </td>
                            <td>
                                <div style="font-weight: 600;"><%# Server.HtmlEncode(Eval("mauXe").ToString()) %></div>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></div>
                            </td>
                            <td style="font-size: 13px;">
                                <div><%# Convert.ToDateTime(Eval("ngayBatDau")).ToString("dd/MM/yy HH:mm") %></div>
                                <div style="color: var(--mau-chu-phu);">&rarr; <%# Convert.ToDateTime(Eval("ngayKetThuc")).ToString("dd/MM/yy HH:mm") %></div>
                            </td>
                            <td>
                                <strong style="color: var(--mau-chinh);"><%# HeThongDatXeOto.XuLy.DinhDangTien(Eval("tongTien")) %></strong>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# HeThongDatXeOto.XuLy.TenPhuongThucThanhToan(Convert.ToString(Eval("phuongThucThanhToan"))) %></div>
                            </td>
                            <td>
                                <span class='<%# HeThongDatXeOto.XuLy.CssTrangThaiDon(Eval("trangThai").ToString()) %>'>
                                    <%# HeThongDatXeOto.XuLy.TenTrangThaiDon(Eval("trangThai").ToString()) %>
                                </span>
                                <%# string.IsNullOrEmpty(Convert.ToString(Eval("lyDoHuy"))) ? "" : "<div style='font-size:12px;color:#B91C1C;margin-top:4px;'>" + Server.HtmlEncode(Eval("lyDoHuy").ToString()) + "</div>" %>
                            </td>
                            <td>
                                <div style="display: flex; gap: 6px; flex-wrap: wrap;">
                                    <asp:LinkButton ID="btnDuyet" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "CHO_THANH_TOAN" %>'
                                        CommandName="Duyet" CommandArgument='<%# Eval("maDatXe") %>'
                                        CssClass="btn btn-nhat btn-nho">Duyệt</asp:LinkButton>

                                    <asp:LinkButton ID="btnGiaoXe" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "DA_XAC_NHAN" %>'
                                        CommandName="GiaoXe" CommandArgument='<%# Eval("maDatXe") %>'
                                        CssClass="btn btn-vien btn-nho">Giao xe</asp:LinkButton>

                                    <asp:LinkButton ID="btnHoanThanh" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "DA_XAC_NHAN" || Eval("trangThai").ToString() == "DANG_DI_CHUYEN" %>'
                                        CommandName="HoanThanh" CommandArgument='<%# Eval("maDatXe") %>'
                                        CssClass="btn btn-thanh-cong btn-nho">Hoàn thành</asp:LinkButton>

                                    <asp:LinkButton ID="btnMoHuy" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "CHO_THANH_TOAN" || Eval("trangThai").ToString() == "DA_XAC_NHAN" %>'
                                        CommandName="MoHuy" CommandArgument='<%# Eval("maDatXe") %>'
                                        CssClass="btn btn-nguy-hiem btn-nho">Hủy</asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
    <asp:Panel ID="pnlKhongCoDon" runat="server" Visible="false" CssClass="khung-trong" style="margin-top: 14px; padding: 28px 16px;">
        Không tìm thấy đơn đặt xe nào phù hợp với điều kiện lọc hiện tại.
    </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
