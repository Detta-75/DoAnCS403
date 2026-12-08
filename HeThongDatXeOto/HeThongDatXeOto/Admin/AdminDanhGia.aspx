<%@ Page Title="Quản lý đánh giá - DKD Admin" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminDanhGia.aspx.cs" Inherits="HeThongDatXeOto.Admin.AdminDanhGia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContent" runat="server">
    Quản lý đánh giá khách hàng
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upDanhGia" runat="server">
        <ContentTemplate>
    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
    </asp:Panel>

    <!-- BỘ LỌC ĐÁNH GIÁ -->
    <div class="the-noi-dung" style="margin-bottom: 18px; padding: 16px 20px;">
        <div class="luoi-3-cot" style="align-items: end;">
            <div>
                <label class="nhan-form" for="<%= ddlTrangThaiDG.ClientID %>">Trạng thái hiển thị</label>
                <asp:DropDownList ID="ddlTrangThaiDG" runat="server" CssClass="o-nhap">
                    <asp:ListItem Text="-- Tất cả --" Value="" />
                    <asp:ListItem Text="Đang hiển thị (HIEN_THI)" Value="HIEN_THI" />
                    <asp:ListItem Text="Đã ẩn (DA_AN)" Value="DA_AN" />
                </asp:DropDownList>
            </div>
            <div>
                <label class="nhan-form" for="<%= ddlSoSaoLoc.ClientID %>">Số sao</label>
                <asp:DropDownList ID="ddlSoSaoLoc" runat="server" CssClass="o-nhap">
                    <asp:ListItem Text="-- Tất cả số sao --" Value="" />
                    <asp:ListItem Text="5 sao" Value="5" />
                    <asp:ListItem Text="4 sao" Value="4" />
                    <asp:ListItem Text="3 sao" Value="3" />
                    <asp:ListItem Text="2 sao" Value="2" />
                    <asp:ListItem Text="1 sao" Value="1" />
                </asp:DropDownList>
            </div>
            <div style="display: flex; gap: 8px;">
                <asp:Button ID="btnLocDG" runat="server" Text="Lọc" CssClass="btn btn-chinh" OnClick="btnLocDG_Click" />
                <asp:Button ID="btnDatLaiDG" runat="server" Text="Tất cả" CssClass="btn btn-vien" OnClick="btnDatLaiDG_Click" />
            </div>
        </div>
    </div>

    <!-- BẢNG ĐÁNH GIÁ -->
    <div class="khung-bang">
        <table class="bang-du-lieu">
            <thead>
                <tr>
                    <th>STT</th>
                    <th>Khách hàng</th>
                    <th>Xe thuê</th>
                    <th>Đánh giá</th>
                    <th>Ngày tạo</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptDanhGiaAdmin" runat="server" OnItemCommand="rptDanhGiaAdmin_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><strong><%# Container.ItemIndex + 1 %></strong></td>
                            <td><strong><%# Server.HtmlEncode(Eval("tenKhachHang").ToString()) %></strong></td>
                            <td>
                                <div><%# Server.HtmlEncode(Eval("mauXe").ToString()) %></div>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);">Biển số: <%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></div>
                            </td>
                            <td style="max-width: 340px;">
                                <div style="color: #F59E0B; font-size: 14px;"><%# TaoChuoiSao(Convert.ToInt32(Eval("soSao"))) %></div>
                                <div style="font-size: 13px; margin-top: 4px;"><%# Server.HtmlEncode(Convert.ToString(Eval("binhLuan"))) %></div>
                            </td>
                            <td style="font-size: 13px;"><%# Convert.ToDateTime(Eval("ngayTao")).ToString("dd/MM/yyyy") %></td>
                            <td>
                                <span class='<%# Eval("trangThai").ToString() == "HIEN_THI" ? "badge badge-success" : "badge badge-warning" %>'>
                                    <%# Eval("trangThai").ToString() == "HIEN_THI" ? "Hiển thị" : "Đã ẩn" %>
                                </span>
                            </td>
                            <td>
                                <asp:LinkButton ID="btnAnDanhGia" runat="server"
                                    Visible='<%# Eval("trangThai").ToString() == "HIEN_THI" %>'
                                    CommandName="An" CommandArgument='<%# Eval("maDanhGia") + "|" + Eval("tenKhachHang") + "|" + Eval("mauXe") %>'
                                    CssClass="btn btn-nguy-hiem btn-nho">Ẩn đánh giá</asp:LinkButton>

                                <asp:LinkButton ID="btnHienDanhGia" runat="server"
                                    Visible='<%# Eval("trangThai").ToString() == "DA_AN" %>'
                                    CommandName="Hien" CommandArgument='<%# Eval("maDanhGia") + "|" + Eval("tenKhachHang") + "|" + Eval("mauXe") %>'
                                    CssClass="btn btn-thanh-cong btn-nho">Hiện lại</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
    <asp:Panel ID="pnlKhongCoDG" runat="server" Visible="false" CssClass="khung-trong" style="margin-top: 14px; padding: 28px 16px;">
        Không có đánh giá nào phù hợp với điều kiện lọc hiện tại.
    </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
