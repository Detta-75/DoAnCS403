<%@ Page Title="Thống kê & Báo cáo - DKD Admin" Language="C#" MasterPageFile="~/MasterPages/Admin.Master" AutoEventWireup="true" CodeBehind="AdminThongKe.aspx.cs" Inherits="HeThongDatXeOto.Admin.AdminThongKe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .bieu-do-khung {
            width: 100%;
            overflow-x: auto;
        }
        .thanh-tien-do-nen {
            height: 8px;
            background: #E2E8F0;
            border-radius: 999px;
            overflow: hidden;
            margin-top: 6px;
        }
        .thanh-tien-do-muc {
            height: 100%;
            border-radius: 999px;
            background: var(--mau-chinh);
        }
        .muc-trang-thai-don {
            margin-bottom: 14px;
        }
        .muc-trang-thai-don:last-child { margin-bottom: 0; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">
    Thống kê &amp; Báo cáo doanh thu
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Panel ID="pnlThanhCong" runat="server" Visible="false" CssClass="thong-bao thong-bao-thanh-cong">
        <asp:Literal ID="litThanhCong" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <!-- BỘ LỌC KHOẢNG THỜI GIAN & LƯU BÁO CÁO -->
    <div class="the-noi-dung" style="margin-bottom: 22px; padding: 18px 20px;">
        <div class="luoi-4-cot" style="align-items: end;">
            <div>
                <label class="nhan-form" for="<%= txtTuNgay.ClientID %>">Từ ngày</label>
                <asp:TextBox ID="txtTuNgay" runat="server" TextMode="Date" CssClass="o-nhap" />
            </div>
            <div>
                <label class="nhan-form" for="<%= txtDenNgay.ClientID %>">Đến ngày</label>
                <asp:TextBox ID="txtDenNgay" runat="server" TextMode="Date" CssClass="o-nhap" />
            </div>
            <div>
                <label class="nhan-form" for="<%= txtTenBaoCao.ClientID %>">Tên báo cáo cần lưu</label>
                <asp:TextBox ID="txtTenBaoCao" runat="server" CssClass="o-nhap" placeholder="VD: Doanh thu Quý 4/2026" MaxLength="100" />
            </div>
            <div style="display: flex; gap: 8px; flex-wrap: wrap;">
                <asp:Button ID="btnXemThongKe" runat="server" Text="Xem thống kê" CssClass="btn btn-chinh" OnClick="btnXemThongKe_Click" />
                <asp:Button ID="btnLuuBaoCao" runat="server" Text="Lưu báo cáo" CssClass="btn btn-nhat" OnClick="btnLuuBaoCao_Click" />
            </div>
        </div>
    </div>

    <!-- 4 THẺ TỔNG QUAN -->
    <div class="luoi-4-cot" style="margin-bottom: 24px;">
        <div class="the-thong-ke">
            <div class="the-thong-ke-nhan">Tổng doanh thu (đã thanh toán)</div>
            <div class="the-thong-ke-so" style="color: var(--mau-chinh);"><asp:Literal ID="litTongDoanhThu" runat="server" Text="0đ" /></div>
        </div>
        <div class="the-thong-ke">
            <div class="the-thong-ke-nhan">Tổng đơn đặt xe</div>
            <div class="the-thong-ke-so"><asp:Literal ID="litTongDon" runat="server" Text="0" /></div>
        </div>
        <div class="the-thong-ke">
            <div class="the-thong-ke-nhan">Đơn đã hoàn thành</div>
            <div class="the-thong-ke-so" style="color: var(--mau-thanh-cong);"><asp:Literal ID="litDonHoanThanh" runat="server" Text="0" /></div>
        </div>
        <div class="the-thong-ke">
            <div class="the-thong-ke-nhan">Kho xe / Khách hàng</div>
            <div class="the-thong-ke-so"><asp:Literal ID="litXeVaKhach" runat="server" Text="0 / 0" /></div>
        </div>
    </div>

    <!-- BIỂU ĐỒ DOANH THU SVG & PHÂN BỔ TRẠNG THÁI ĐƠN -->
    <div class="luoi-2-cot" style="margin-bottom: 24px; align-items: start;">
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 14px; font-size: 18px;">Biểu đồ doanh thu theo tháng</h2>
            <div class="bieu-do-khung">
                <asp:Literal ID="litBieuDoSvg" runat="server" EnableViewState="false" />
            </div>
        </div>

        <div class="the-noi-dung">
            <h2 style="margin: 0 0 16px; font-size: 18px;">Số đơn theo trạng thái</h2>
            <asp:Literal ID="litTrangThaiDonHtml" runat="server" EnableViewState="false" />
        </div>
    </div>

    <!-- TOP XE ĐƯỢC THUÊ NHIỀU & BÁO CÁO ĐÃ LƯU -->
    <div class="luoi-2-cot" style="align-items: start;">
        <div class="the-noi-dung">
            <h2 style="margin: 0 0 14px; font-size: 18px;">Xe được thuê nhiều nhất</h2>
            <div class="khung-bang">
                <table class="bang-du-lieu">
                    <thead>
                        <tr>
                            <th>Xe</th>
                            <th>Lượt thuê</th>
                            <th>Doanh thu</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptXeThueNhieu" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <div style="font-weight: 600;"><%# Server.HtmlEncode(Eval("mauXe").ToString()) %></div>
                                        <div style="font-size: 12px; color: var(--mau-chu-phu);"><%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></div>
                                    </td>
                                    <td><strong><%# Eval("soLuotThue") %> lượt</strong></td>
                                    <td><strong style="color: var(--mau-chinh);"><%# HeThongDatXeOto.XuLy.DinhDangTien(Eval("tongDoanhThu")) %></strong></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <asp:Panel ID="pnlChuaCoXeThue" runat="server" Visible="false" style="padding-top: 12px; font-size: 13px; color: var(--mau-chu-phu);">
                Chưa có dữ liệu thuê xe trong khoảng thời gian đã chọn.
            </asp:Panel>
        </div>

        <div class="the-noi-dung">
            <h2 style="margin: 0 0 14px; font-size: 18px;">Lịch sử báo cáo đã lưu</h2>
            <div class="khung-bang">
                <table class="bang-du-lieu">
                    <thead>
                        <tr>
                            <th>STT</th>
                            <th>Loại báo cáo</th>
                            <th>Người lập</th>
                            <th>Ngày tạo</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptBaoCaoDaLuu" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><strong><%# Container.ItemIndex + 1 %></strong></td>
                                    <td><strong><%# Server.HtmlEncode(Eval("loaiBaoCao").ToString()) %></strong></td>
                                    <td><%# Server.HtmlEncode(Eval("tenNhanVien").ToString()) %></td>
                                    <td style="font-size: 13px;"><%# Convert.ToDateTime(Eval("ngayTao")).ToString("dd/MM/yyyy HH:mm") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>
    </div>
</asp:Content>
