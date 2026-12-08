<%@ Page Title="Lịch sử thuê xe - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="LichSuThue.aspx.cs" Inherits="HeThongDatXeOto.KH.LichSuThue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .khung-danh-gia-box {
            margin-bottom: 24px;
            border: 1px solid #BFDBFE;
            background: #F8FBFF;
        }
        .hanh-dong-nhom {
            display: flex;
            flex-wrap: wrap;
            gap: 6px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Đơn thuê xe của tôi</h1>
    <p class="mo-ta-trang">Theo dõi trạng thái đơn đặt xe, thanh toán nhanh và gửi đánh giá sau khi hoàn thành chuyến đi.</p>

    <asp:Panel ID="pnlThongBao" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThongBao" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <!-- KHUNG ĐÁNH GIÁ CHUYẾN ĐI (HIỂN THỊ KHI KHÁCH NHẤN NÚT ĐÁNH GIÁ) -->
    <asp:Panel ID="pnlFormDanhGia" runat="server" Visible="false" CssClass="the-noi-dung khung-danh-gia-box">
        <asp:HiddenField ID="hfMaDatXeDanhGia" runat="server" />
        <h2 style="margin: 0 0 6px; font-size: 18px;">Đánh giá chuyến đi #<asp:Literal ID="litMaDonDanhGia" runat="server" /></h2>
        <p style="margin: 0 0 16px; font-size: 14px; color: var(--mau-chu-phu);">
            Xe: <strong><asp:Literal ID="litTenXeDanhGia" runat="server" /></strong>
        </p>

        <div class="luoi-2-cot">
            <div class="nhom-form">
                <label class="nhan-form" for="<%= ddlSoSao.ClientID %>">Mức độ hài lòng *</label>
                <asp:DropDownList ID="ddlSoSao" runat="server" CssClass="o-nhap">
                    <asp:ListItem Text="5 sao - Rất hài lòng" Value="5" Selected="True" />
                    <asp:ListItem Text="4 sao - Hài lòng" Value="4" />
                    <asp:ListItem Text="3 sao - Bình thường" Value="3" />
                    <asp:ListItem Text="2 sao - Chưa hài lòng" Value="2" />
                    <asp:ListItem Text="1 sao - Rất tệ" Value="1" />
                </asp:DropDownList>
            </div>
        </div>

        <div class="nhom-form">
            <label class="nhan-form" for="<%= txtBinhLuan.ClientID %>">Nhận xét của bạn *</label>
            <asp:TextBox ID="txtBinhLuan" runat="server" TextMode="MultiLine" CssClass="o-nhap" placeholder="Chia sẻ cảm nhận về chất lượng xe, thủ tục giao nhận..." />
        </div>

        <div style="display: flex; gap: 10px;">
            <asp:Button ID="btnGuiDanhGia" runat="server" Text="Gửi đánh giá" CssClass="btn btn-chinh" OnClick="btnGuiDanhGia_Click" />
            <asp:Button ID="btnDongDanhGia" runat="server" Text="Đóng" CssClass="btn btn-vien" OnClick="btnDongDanhGia_Click" />
        </div>
    </asp:Panel>

    <!-- DANH SÁCH ĐƠN ĐẶT XE -->
    <asp:Panel ID="pnlCoDon" runat="server" CssClass="khung-bang">
        <table class="bang-du-lieu">
            <thead>
                <tr>
                    <th>Mã đơn</th>
                    <th>Xe thuê</th>
                    <th>Thời gian thuê</th>
                    <th>Tổng tiền</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptLichSu" runat="server" OnItemCommand="rptLichSu_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><strong>#<%# Eval("maDatXe") %></strong></td>
                            <td>
                                <div style="font-weight: 600;"><%# Server.HtmlEncode(Eval("mauXe").ToString()) %></div>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></div>
                            </td>
                            <td style="font-size: 13px;">
                                <div>Nhận: <%# Convert.ToDateTime(Eval("ngayBatDau")).ToString("dd/MM/yyyy HH:mm") %></div>
                                <div>Trả: <%# Convert.ToDateTime(Eval("ngayKetThuc")).ToString("dd/MM/yyyy HH:mm") %></div>
                            </td>
                            <td>
                                <strong style="color: var(--mau-chinh);"><%# HeThongDatXeOto.XuLy.DinhDangTien(Eval("tongTien")) %></strong>
                                <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# HeThongDatXeOto.XuLy.TenPhuongThucThanhToan(Convert.ToString(Eval("phuongThucThanhToan"))) %></div>
                            </td>
                            <td>
                                <span class='<%# HeThongDatXeOto.XuLy.CssTrangThaiDon(Eval("trangThai").ToString()) %>'>
                                    <%# HeThongDatXeOto.XuLy.TenTrangThaiDon(Eval("trangThai").ToString()) %>
                                </span>
                                <%# string.IsNullOrEmpty(Convert.ToString(Eval("lyDoHuy"))) ? "" : "<div style='font-size:12px;color:#B91C1C;margin-top:4px;'>Lý do: " + Server.HtmlEncode(Eval("lyDoHuy").ToString()) + "</div>" %>
                            </td>
                            <td>
                                <div class="hanh-dong-nhom">
                                    <asp:HyperLink ID="lnkThanhToan" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "CHO_THANH_TOAN" %>'
                                        NavigateUrl='<%# "~/KH/ThanhToan.aspx?maDatXe=" + Eval("maDatXe") %>'
                                        CssClass="btn btn-chinh btn-nho">Thanh toán</asp:HyperLink>

                                    <asp:LinkButton ID="btnHuyDon" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "CHO_THANH_TOAN" %>'
                                        CommandName="HuyDon"
                                        CommandArgument='<%# Eval("maDatXe") %>'
                                        CssClass="btn btn-nguy-hiem btn-nho"
                                        OnClientClick="return confirm('Bạn chắc chắn muốn hủy đơn đặt xe này?');">Hủy đơn</asp:LinkButton>

                                    <asp:LinkButton ID="btnMoDanhGia" runat="server"
                                        Visible='<%# Eval("trangThai").ToString() == "DA_HOAN_THANH" && Eval("maDanhGia") == DBNull.Value %>'
                                        CommandName="MoDanhGia"
                                        CommandArgument='<%# Eval("maDatXe") + "|" + Eval("mauXe") %>'
                                        CssClass="btn btn-nhat btn-nho">Đánh giá</asp:LinkButton>

                                    <asp:Label ID="lblDaDanhGia" runat="server"
                                        Visible='<%# Eval("maDanhGia") != DBNull.Value %>'
                                        CssClass="badge badge-success"
                                        Text='<%# "Đã đánh giá (" + Eval("saoDaDanhGia") + "★)" %>' />
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </asp:Panel>

    <asp:Panel ID="pnlKhongCoDon" runat="server" Visible="false" CssClass="khung-trong">
        <p style="margin: 0 0 12px; font-size: 16px; font-weight: 600; color: var(--mau-chu);">Bạn chưa có đơn đặt xe nào</p>
        <a href='<%= ResolveUrl("~/KH/TrangChu.aspx") %>' class="btn btn-chinh">Khám phá xe ngay</a>
    </asp:Panel>
</asp:Content>
