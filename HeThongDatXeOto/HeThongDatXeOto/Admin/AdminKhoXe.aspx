<%@ Page Title="Quản lý kho xe - DKD Admin" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminKhoXe.aspx.cs" Inherits="HeThongDatXeOto.Admin.AdminKhoXe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="PageTitleContent" runat="server">
    Quản lý kho xe
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- FORM THÊM / SỬA XE (btnLuuXe dùng PostBackTrigger để hỗ trợ upload ảnh) -->
    <asp:UpdatePanel ID="upFormXe" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
                <asp:Literal ID="litThanhCong" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
                <asp:Literal ID="litLoi" runat="server" />
            </asp:Panel>

            <div class="the-noi-dung" style="margin-bottom: 24px;">
                <asp:HiddenField ID="hfMaXeDangSua" runat="server" Value="0" />
                <h2 style="margin: 0 0 18px; font-size: 18px;">
                    <asp:Literal ID="litTieuDeForm" runat="server" Text="Thêm xe mới vào kho" />
                </h2>

                <div class="luoi-3-cot">
                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtBienSo.ClientID %>">Biển số xe *</label>
                        <asp:TextBox ID="txtBienSo" runat="server" CssClass="o-nhap" placeholder="VD: 51H-482.19" MaxLength="20" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtMauXe.ClientID %>">Tên xe (cột mauXe) *</label>
                        <asp:TextBox ID="txtMauXe" runat="server" CssClass="o-nhap" placeholder="VD: Toyota Camry 2.5Q" MaxLength="50" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtGiaThue.ClientID %>">Giá thuê / ngày (VNĐ) *</label>
                        <asp:TextBox ID="txtGiaThue" runat="server" CssClass="o-nhap" placeholder="VD: 1450000" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtHangXe.ClientID %>">Hãng xe</label>
                        <asp:TextBox ID="txtHangXe" runat="server" CssClass="o-nhap" placeholder="VD: Toyota, Kia, Mazda..." MaxLength="50" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtSoCho.ClientID %>">Số chỗ ngồi</label>
                        <asp:TextBox ID="txtSoCho" runat="server" CssClass="o-nhap" placeholder="VD: 5 hoặc 7" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= ddlTrangThaiXe.ClientID %>">Trạng thái xe</label>
                        <asp:DropDownList ID="ddlTrangThaiXe" runat="server" CssClass="o-nhap">
                            <asp:ListItem Text="Sẵn sàng (SAN_SANG)" Value="SAN_SANG" />
                            <asp:ListItem Text="Đang thuê (DANG_THUE)" Value="DANG_THUE" />
                            <asp:ListItem Text="Bảo trì (BAO_TRI)" Value="BAO_TRI" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="luoi-2-cot">
                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtHinhAnh.ClientID %>">Đường dẫn hình ảnh (tùy chọn)</label>
                        <asp:TextBox ID="txtHinhAnh" runat="server" CssClass="o-nhap" placeholder="VD: ~/Images/camry.jpg hoặc URL ảnh" MaxLength="255" />
                    </div>

                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= fuHinhAnh.ClientID %>">Hoặc tải ảnh xe lên (JPG/PNG/WEBP)</label>
                        <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="o-nhap" />
                    </div>
                </div>

                <div class="nhom-form">
                    <label class="nhan-form" for="<%= txtMoTa.ClientID %>">Mô tả ngắn</label>
                    <asp:TextBox ID="txtMoTa" runat="server" TextMode="MultiLine" CssClass="o-nhap" placeholder="Mô tả tiện nghi, tình trạng xe..." MaxLength="500" />
                </div>

                <div style="display: flex; gap: 10px; flex-wrap: wrap;">
                    <asp:Button ID="btnLuuXe" runat="server" Text="Lưu xe" CssClass="btn btn-chinh" OnClick="btnLuuXe_Click" />
                    <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới form" CssClass="btn btn-vien" OnClick="btnLamMoi_Click" />
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnLuuXe" />
        </Triggers>
    </asp:UpdatePanel>

    <!-- BỘ LỌC & BẢNG KHO XE (Cập nhật mượt không tải lại toàn trang) -->
    <asp:UpdatePanel ID="upKhoXe" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlBoLocXe" runat="server" DefaultButton="btnLocXe" CssClass="the-noi-dung" style="margin-bottom: 18px; padding: 16px 20px;">
                <div class="luoi-3-cot" style="align-items: end;">
                    <div>
                        <label class="nhan-form" for="<%= txtTimXe.ClientID %>">Tìm kiếm xe</label>
                        <asp:TextBox ID="txtTimXe" runat="server" CssClass="o-nhap" placeholder="Biển số, tên xe, hãng..." />
                    </div>
                    <div>
                        <label class="nhan-form" for="<%= ddlLocTrangThai.ClientID %>">Lọc trạng thái</label>
                        <asp:DropDownList ID="ddlLocTrangThai" runat="server" CssClass="o-nhap">
                            <asp:ListItem Text="-- Tất cả trạng thái --" Value="" />
                            <asp:ListItem Text="Sẵn sàng" Value="SAN_SANG" />
                            <asp:ListItem Text="Đang thuê" Value="DANG_THUE" />
                            <asp:ListItem Text="Bảo trì" Value="BAO_TRI" />
                        </asp:DropDownList>
                    </div>
                    <div style="display: flex; gap: 8px;">
                        <asp:Button ID="btnLocXe" runat="server" Text="Lọc" CssClass="btn btn-chinh" OnClick="btnLocXe_Click" />
                        <asp:Button ID="btnBoLoc" runat="server" Text="Tất cả" CssClass="btn btn-vien" OnClick="btnBoLoc_Click" />
                    </div>
                </div>
            </asp:Panel>

            <div class="khung-bang">
                <table class="bang-du-lieu">
                    <thead>
                        <tr>
                            <th>STT</th>
                            <th>Biển số</th>
                            <th>Tên xe</th>
                            <th>Hãng / Chỗ</th>
                            <th>Giá thuê / ngày</th>
                            <th>Trạng thái</th>
                            <th>Thao tác</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptKhoXe" runat="server" OnItemCommand="rptKhoXe_ItemCommand">
                            <ItemTemplate>
                                <tr>
                                    <td><strong><%# Container.ItemIndex + 1 %></strong></td>
                                    <td><strong><%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></strong></td>
                                    <td><%# Server.HtmlEncode(Eval("mauXe").ToString()) %></td>
                                    <td>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("hangXe"))) ? "--" : Server.HtmlEncode(Eval("hangXe").ToString()) %>
                                        /
                                        <%# Eval("soCho") == DBNull.Value ? "--" : Eval("soCho") + " chỗ" %>
                                    </td>
                                    <td><strong style="color: var(--mau-chinh);"><%# HeThongDatXeOto.XuLy.DinhDangTien(Eval("giaThue")) %></strong></td>
                                    <td>
                                        <span class='<%# HeThongDatXeOto.XuLy.CssTrangThaiXe(Eval("trangThai").ToString()) %>'>
                                            <%# HeThongDatXeOto.XuLy.TenTrangThaiXe(Eval("trangThai").ToString()) %>
                                        </span>
                                    </td>
                                    <td>
                                        <div style="display: flex; gap: 6px; flex-wrap: wrap;">
                                            <asp:LinkButton ID="btnSuaXe" runat="server" CommandName="SuaXe" CommandArgument='<%# Eval("maXe") %>' CssClass="btn btn-nhat btn-nho">Sửa</asp:LinkButton>
                                            <asp:LinkButton ID="btnXoaXe" runat="server" CommandName="XoaXe" CommandArgument='<%# Eval("maXe") %>' CssClass="btn btn-nguy-hiem btn-nho"
                                                OnClientClick="return confirm('Bạn chắc chắn muốn xóa xe này khỏi kho?');">Xóa</asp:LinkButton>
                                        </div>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <asp:Panel ID="pnlKhongCoXe" runat="server" Visible="false" CssClass="khung-trong" style="margin-top: 14px; padding: 28px 16px;">
                Không tìm thấy xe nào phù hợp với điều kiện lọc hiện tại.
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
