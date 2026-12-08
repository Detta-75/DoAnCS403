<%@ Page Title="Chi tiết xe - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ChiTietXe.aspx.cs" Inherits="HeThongDatXeOto.KH.ChiTietXe" %>
<%@ Register Src="~/TroLyAI/ChatWidget.ascx" TagPrefix="uc" TagName="ChatWidget" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .chi-tiet-luoi {
            display: grid;
            grid-template-columns: 1.25fr 1fr;
            gap: 28px;
            align-items: start;
        }
        .khung-anh-lon {
            aspect-ratio: 16 / 10;
            background: linear-gradient(135deg, #EFF6FF, #F1F5F9);
            border-radius: var(--bo-goc-md);
            border: 1px solid var(--mau-vien);
            display: flex;
            align-items: center;
            justify-content: center;
            overflow: hidden;
            margin-bottom: 20px;
        }
        .khung-anh-lon img {
            width: 100%;
            height: 100%;
            object-fit: cover;
        }
        .bang-thong-so {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 12px;
            margin: 18px 0 22px;
        }
        .o-thong-so {
            padding: 12px 14px;
            background: var(--mau-nen);
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-sm);
        }
        .o-thong-so-nhan {
            font-size: 12px;
            color: var(--mau-chu-phu);
            margin-bottom: 2px;
        }
        .o-thong-so-giatri {
            font-size: 14px;
            font-weight: 700;
            color: var(--mau-chu);
        }
        .muc-danh-gia {
            padding: 16px 0;
            border-bottom: 1px solid var(--mau-vien);
        }
        .muc-danh-gia:last-child { border-bottom: none; }
        .sao-vang { color: #F59E0B; letter-spacing: 1px; font-size: 15px; }
        @media (max-width: 860px) {
            .chi-tiet-luoi { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-bottom: 18px;">
        <a href='<%= ResolveUrl("~/KH/TrangChu.aspx") %>' style="font-size: 14px; font-weight: 600;">&larr; Quay lại danh sách xe</a>
    </div>

    <asp:Panel ID="pnlKhongTimThay" runat="server" Visible="false" CssClass="khung-trong">
        <p style="margin: 0 0 12px; font-size: 17px; font-weight: 700; color: var(--mau-chu);">Không tìm thấy thông tin xe</p>
        <a href='<%= ResolveUrl("~/KH/TrangChu.aspx") %>' class="btn btn-chinh">Về trang chủ</a>
    </asp:Panel>

    <asp:Panel ID="pnlChiTiet" runat="server">
        <div class="chi-tiet-luoi">
            <!-- CỘT TRÁI: HÌNH ẢNH + MÔ TẢ + ĐÁNH GIÁ -->
            <div>
                <div class="khung-anh-lon">
                    <asp:Literal ID="litAnhXe" runat="server" />
                </div>

                <div class="the-noi-dung" style="margin-bottom: 24px;">
                    <h2 style="margin: 0 0 10px; font-size: 18px;">Mô tả &amp; Tiện nghi</h2>
                    <p style="margin: 0; color: var(--mau-chu-phu);">
                        <asp:Literal ID="litMoTa" runat="server" />
                    </p>
                </div>

                <!-- ĐÁNH GIÁ CỦA KHÁCH HÀNG -->
                <div class="the-noi-dung">
                    <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 14px; flex-wrap: wrap; gap: 8px;">
                        <h2 style="margin: 0; font-size: 18px;">Đánh giá của khách hàng</h2>
                        <span style="font-size: 14px; color: var(--mau-chu-phu);">
                            <strong style="color: var(--mau-chu);"><asp:Literal ID="litDiemTrungBinh" runat="server" Text="Chưa có đánh giá" /></strong>
                        </span>
                    </div>

                    <asp:Repeater ID="rptDanhGia" runat="server">
                        <ItemTemplate>
                            <div class="muc-danh-gia">
                                <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px; gap: 10px;">
                                    <strong><%# Server.HtmlEncode(Eval("hoTen").ToString()) %></strong>
                                    <span style="font-size: 12px; color: var(--mau-chu-phu);">
                                        <%# Convert.ToDateTime(Eval("ngayTao")).ToString("dd/MM/yyyy") %>
                                    </span>
                                </div>
                                <div class="sao-vang" style="margin-bottom: 6px;"><%# TaoChuoiSao(Convert.ToInt32(Eval("soSao"))) %></div>
                                <p style="margin: 0; font-size: 14px; color: var(--mau-chu);">
                                    <%# Server.HtmlEncode(Convert.ToString(Eval("binhLuan"))) %>
                                </p>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <asp:Panel ID="pnlChuaCoDanhGia" runat="server" Visible="false" style="padding: 16px 0; color: var(--mau-chu-phu); font-size: 14px;">
                        Chưa có đánh giá nào cho xe này. Hãy là người đầu tiên trải nghiệm và để lại nhận xét!
                    </asp:Panel>
                </div>
            </div>

            <!-- CỘT PHẢI: GIÁ THUÊ, THÔNG SỐ & NÚT ĐẶT XE -->
            <aside class="the-noi-dung" style="position: sticky; top: 92px;">
                <div style="margin-bottom: 10px;">
                    <asp:Literal ID="litTrangThaiBadge" runat="server" />
                </div>

                <h1 class="tieu-de-trang" style="margin-bottom: 6px;">
                    <asp:Literal ID="litTenXe" runat="server" />
                </h1>

                <div style="padding: 14px 0; border-top: 1px solid var(--mau-vien); border-bottom: 1px solid var(--mau-vien); margin: 16px 0;">
                    <div style="font-size: 12px; color: var(--mau-chu-phu);">Đơn giá thuê tham khảo</div>
                    <div class="gia-xe" style="font-size: 28px;">
                        <asp:Literal ID="litGiaThue" runat="server" /><span>/ngày</span>
                    </div>
                </div>

                <div class="bang-thong-so">
                    <div class="o-thong-so">
                        <div class="o-thong-so-nhan">Biển số xe</div>
                        <div class="o-thong-so-giatri"><asp:Literal ID="litBienSo" runat="server" /></div>
                    </div>
                    <div class="o-thong-so">
                        <div class="o-thong-so-nhan">Hãng xe</div>
                        <div class="o-thong-so-giatri"><asp:Literal ID="litHangXe" runat="server" /></div>
                    </div>
                    <div class="o-thong-so">
                        <div class="o-thong-so-nhan">Số chỗ ngồi</div>
                        <div class="o-thong-so-giatri"><asp:Literal ID="litSoCho" runat="server" /></div>
                    </div>
                    <div class="o-thong-so">
                        <div class="o-thong-so-nhan">Điểm nhận xe</div>
                        <div class="o-thong-so-giatri">Thanh Khê, TP. Đà Nẵng</div>
                    </div>
                </div>

                <asp:HyperLink ID="lnkDatXe" runat="server" CssClass="btn btn-chinh btn-rong" style="padding: 12px 18px; font-size: 15px;">
                    Đặt xe ngay
                </asp:HyperLink>

                <asp:Panel ID="pnlKhongSanSang" runat="server" Visible="false" CssClass="thong-bao thong-bao-canh-bao" style="margin-top: 14px; margin-bottom: 0;">
                    Xe hiện đang ở trạng thái <strong><asp:Literal ID="litTenTrangThaiKhongSanSang" runat="server" /></strong>, tạm thời không thể đặt ngay.
                </asp:Panel>

                <div style="margin-top: 16px; font-size: 13px; color: var(--mau-chu-phu);">
                    &bull; Thủ tục nhận xe: CCCD + Bằng lái xe hợp lệ.<br />
                    &bull; Thanh toán linh hoạt qua VietQR hoặc khi nhận xe.
                </div>
            </aside>
        </div>
    </asp:Panel>

    <!-- Hộp thoại Chat AI nổi góc dưới bên phải -->
    <uc:ChatWidget ID="ChatWidgetAI" runat="server" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptContent" runat="server">
    <script src='<%= ResolveUrl("~/Scripts/chat-ai.js?v=3") %>'></script>
</asp:Content>
