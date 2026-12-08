<%@ Page Title="Trang chủ - DKD Cho thuê xe ô tô" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="HeThongDatXeOto.KH.TrangChu" %>
<%@ Register Src="~/TroLyAI/ChatWidget.ascx" TagPrefix="uc" TagName="ChatWidget" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        /* THANH MENU TRONG SUỐT KHI Ở ĐẦU TRANG CHỦ, CUỘN XUỐNG TRẢ VỀ MÀU TRẮNG GỐC */
        #headerKH.header-kh {
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            background: transparent;
            backdrop-filter: none;
            border-bottom-color: transparent;
            box-shadow: none;
            transition: background-color 0.28s ease, border-color 0.28s ease, box-shadow 0.28s ease;
        }
        #headerKH.header-kh:not(.da-cuon) .logo-dkd-ten {
            color: #FFFFFF;
        }
        #headerKH.header-kh:not(.da-cuon) .logo-dkd-phu {
            color: rgba(226, 232, 240, 0.88);
        }
        #headerKH.header-kh:not(.da-cuon) .menu-link {
            color: rgba(241, 245, 249, 0.92);
        }
        #headerKH.header-kh:not(.da-cuon) .menu-link:hover {
            color: #FFFFFF;
            background-color: rgba(255, 255, 255, 0.14);
        }
        #headerKH.header-kh:not(.da-cuon) .menu-link.active {
            color: #FFFFFF;
            background-color: rgba(255, 255, 255, 0.22);
        }
        #headerKH.header-kh:not(.da-cuon) .btn-vien {
            background: rgba(255, 255, 255, 0.12);
            border-color: rgba(255, 255, 255, 0.36);
            color: #FFFFFF;
        }
        #headerKH.header-kh:not(.da-cuon) .btn-vien:hover {
            background: rgba(255, 255, 255, 0.24);
            border-color: rgba(255, 255, 255, 0.6);
            color: #FFFFFF;
        }
        #headerKH.header-kh:not(.da-cuon) .nguoi-dung-pill,
        #headerKH.header-kh:not(.da-cuon) .nut-menu-mobile {
            background: rgba(255, 255, 255, 0.14);
            border-color: rgba(255, 255, 255, 0.34);
            color: #FFFFFF;
        }
        #headerKH.header-kh.da-cuon {
            background: rgba(255, 255, 255, 0.97);
            backdrop-filter: blur(10px);
            border-bottom-color: var(--mau-vien);
            box-shadow: 0 4px 18px rgba(15, 23, 42, 0.08);
        }
        @media (max-width: 768px) {
            #headerKH.header-kh:not(.da-cuon) .menu-chinh.mo .menu-link {
                color: var(--mau-chu-phu);
            }
            #headerKH.header-kh:not(.da-cuon) .menu-chinh.mo .menu-link.active {
                color: var(--mau-chinh);
                background-color: var(--mau-chinh-nhat);
            }
        }

        /* HERO BANNER TRÀN VIỀN 100% DÙNG ẢNH Images/Banner.jpg */
        .banner-hero {
            position: relative;
            width: 100%;
            overflow: hidden;
            background-size: cover;
            background-position: center 62%;
            background-repeat: no-repeat;
            min-height: 560px;
            padding-top: 72px; /* Chừa khoảng trống cho thanh menu trong suốt ở trên cùng */
            display: flex;
            align-items: center;
        }
        .banner-hero::before {
            content: "";
            position: absolute;
            inset: 0;
            background: linear-gradient(
                95deg,
                rgba(15, 23, 42, 0.90) 0%,
                rgba(15, 23, 42, 0.72) 48%,
                rgba(15, 23, 42, 0.34) 100%
            );
            z-index: 1;
        }
        .banner-hero-khung {
            position: relative;
            z-index: 2;
            width: 100%;
        }
        .banner-hero-noi-dung {
            padding: 56px 0 48px;
            max-width: 660px;
            color: #FFFFFF;
        }
        .banner-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 6px 14px;
            border-radius: 999px;
            background: rgba(255, 255, 255, 0.12);
            border: 1px solid rgba(255, 255, 255, 0.22);
            backdrop-filter: blur(6px);
            color: #F8FAFC;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: 0.05em;
            text-transform: uppercase;
            margin-bottom: 20px;
        }
        .banner-badge-cham {
            width: 8px;
            height: 8px;
            border-radius: 50%;
            background: #60A5FA;
            box-shadow: 0 0 0 3px rgba(96, 165, 250, 0.28);
        }
        .banner-tieu-de {
            margin: 0 0 16px;
            font-size: 42px;
            line-height: 1.18;
            font-weight: 800;
            letter-spacing: -0.02em;
            color: #FFFFFF;
        }
        .banner-tieu-de-nhan {
            display: block;
            color: #60A5FA;
        }
        .banner-mo-ta {
            margin: 0 0 26px;
            color: rgba(226, 232, 240, 0.92);
            font-size: 15px;
            line-height: 1.65;
            max-width: 540px;
        }
        .banner-hanh-dong {
            display: flex;
            align-items: center;
            gap: 12px;
            flex-wrap: wrap;
            margin-bottom: 34px;
        }
        .btn-banner-chinh {
            background: var(--mau-chinh);
            color: #FFFFFF;
            padding: 12px 22px;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 700;
            border: 1px solid rgba(255, 255, 255, 0.14);
            box-shadow: 0 8px 20px rgba(29, 78, 216, 0.35);
        }
        .btn-banner-chinh:hover {
            background: var(--mau-chinh-hover);
            color: #FFFFFF;
            transform: translateY(-1px);
        }
        .btn-banner-phu {
            background: rgba(15, 23, 42, 0.55);
            color: #F8FAFC;
            padding: 12px 20px;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 600;
            border: 1px solid rgba(255, 255, 255, 0.28);
            backdrop-filter: blur(6px);
        }
        .btn-banner-phu:hover {
            background: rgba(255, 255, 255, 0.16);
            color: #FFFFFF;
        }
        .banner-chi-so {
            display: flex;
            align-items: center;
            gap: 36px;
            flex-wrap: wrap;
            padding-top: 20px;
            border-top: 1px solid rgba(255, 255, 255, 0.16);
        }
        .chi-so-item strong {
            display: block;
            font-size: 22px;
            font-weight: 800;
            color: #FFFFFF;
            line-height: 1.2;
        }
        .chi-so-item.nhan strong {
            color: #60A5FA;
        }
        .chi-so-item span {
            font-size: 12px;
            color: rgba(226, 232, 240, 0.82);
        }

        /* KHUNG TÌM KIẾM & BỘ LỌC */
        .bo-loc-khung {
            background: var(--mau-be-mat);
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-md);
            padding: 18px 20px;
            margin-bottom: 26px;
            box-shadow: var(--bong-nhe);
        }
        .bo-loc-luoi {
            display: grid;
            grid-template-columns: 1.5fr 1fr 0.9fr 1.1fr auto;
            gap: 12px;
            align-items: end;
        }
        .thong-so-xe {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin: 10px 0 14px;
        }
        .chip-thong-so {
            padding: 3px 10px;
            background: var(--mau-nen);
            border: 1px solid var(--mau-vien);
            border-radius: 999px;
            font-size: 12px;
            color: var(--mau-chu-phu);
            font-weight: 500;
        }
        .chan-the-xe {
            margin-top: auto;
            padding-top: 14px;
            border-top: 1px solid var(--mau-vien);
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
        }
        .badge-tren-anh {
            position: absolute;
            top: 12px;
            right: 12px;
        }
        @media (max-width: 1024px) {
            .bo-loc-luoi { grid-template-columns: repeat(2, minmax(0, 1fr)); }
        }
        @media (max-width: 640px) {
            .banner-hero { min-height: 480px; }
            .banner-hero-noi-dung { padding: 34px 0 30px; }
            .banner-tieu-de { font-size: 30px; }
            .banner-chi-so { gap: 22px; }
            .bo-loc-luoi { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="ContentHero" ContentPlaceHolderID="HeroContent" runat="server">
    <!-- HERO BANNER TRÀN VIỀN 100% TỪ Images/Banner.jpg -->
    <section class="banner-hero" style='background-image: url("<%= ResolveUrl("~/Images/Banner.jpg") %>");'>
        <div class="khung-chinh banner-hero-khung">
            <div class="banner-hero-noi-dung">
                <div class="banner-badge">
                    <span class="banner-badge-cham"></span>
                    <span>Thương hiệu cho thuê xe DKD chuẩn 5 sao</span>
                </div>

                <h1 class="banner-tieu-de">
                    Thuê xe dễ dàng &ndash;
                    <span class="banner-tieu-de-nhan">Hành trình thoải mái</span>
                </h1>

                <p class="banner-mo-ta">
                    Hệ thống cho thuê xe tự lái DKD tại TP. Đà Nẵng. Đa dạng mẫu xe 4&ndash;7 chỗ đời mới,
                    kiểm định an toàn 160 bước, thủ tục CCCD nhanh gọn trong 3 phút.
                </p>

                <div class="banner-hanh-dong">
                    <a href="#khuVucBoLoc" class="btn btn-banner-chinh" onclick="cuonDenTimXe(event)">
                        <span>Tìm xe ngay</span>
                        <span aria-hidden="true">&rarr;</span>
                    </a>
                    <a href="#danhSachXe" class="btn btn-banner-phu">
                        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                            <path d="M20.59 13.41l-7.17 7.17a2 2 0 0 1-2.83 0L2 12V2h10l8.59 8.59a2 2 0 0 1 0 2.82z" />
                            <line x1="7" y1="7" x2="7.01" y2="7" />
                        </svg>
                        <span>Bảng giá ưu đãi</span>
                    </a>
                </div>

                <div class="banner-chi-so">
                    <div class="chi-so-item">
                        <strong>500+</strong>
                        <span>Chuyến đi an toàn</span>
                    </div>
                    <div class="chi-so-item nhan">
                        <strong>99.8%</strong>
                        <span>Khách hàng hài lòng</span>
                    </div>
                    <div class="chi-so-item">
                        <strong>160+</strong>
                        <span>Bước kiểm định xe</span>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upTrangChu" runat="server">
        <ContentTemplate>
            <asp:Panel ID="pnlTimLocTrangChu" runat="server" DefaultButton="btnApDungLoc">
                <!-- BỘ LỌC & TÌM KIẾM THEO TỪ KHÓA, HÃNG, SỐ CHỖ, MỨC GIÁ -->
                <section id="khuVucBoLoc" class="bo-loc-khung">
                    <div class="bo-loc-luoi">
                        <div>
                            <label class="nhan-form" for="<%= txtTuKhoa.ClientID %>">Tìm kiếm nhanh</label>
                            <asp:TextBox ID="txtTuKhoa" runat="server" CssClass="o-nhap" placeholder="Tên xe, hãng hoặc biển số..." />
                        </div>

                        <div>
                            <label class="nhan-form" for="<%= ddlHangXe.ClientID %>">Hãng xe</label>
                            <asp:DropDownList ID="ddlHangXe" runat="server" CssClass="o-nhap" />
                        </div>

                        <div>
                            <label class="nhan-form" for="<%= ddlSoCho.ClientID %>">Số chỗ ngồi</label>
                            <asp:DropDownList ID="ddlSoCho" runat="server" CssClass="o-nhap" />
                        </div>

                        <div>
                            <label class="nhan-form" for="<%= ddlKhoangGia.ClientID %>">Mức giá / ngày</label>
                            <asp:DropDownList ID="ddlKhoangGia" runat="server" CssClass="o-nhap">
                                <asp:ListItem Text="-- Tất cả mức giá --" Value="" />
                                <asp:ListItem Text="Dưới 1.000.000đ" Value="0-1000000" />
                                <asp:ListItem Text="Từ 1.000.000đ - 1.500.000đ" Value="1000000-1500000" />
                                <asp:ListItem Text="Từ 1.500.000đ - 2.000.000đ" Value="1500000-2000000" />
                                <asp:ListItem Text="Trên 2.000.000đ" Value="2000000-999999999" />
                            </asp:DropDownList>
                        </div>

                        <div style="display: flex; gap: 8px;">
                            <asp:Button ID="btnApDungLoc" runat="server" Text="Lọc xe" CssClass="btn btn-chinh" OnClick="btnLocXe_Click" />
                            <asp:Button ID="btnDatLaiLoc" runat="server" Text="Đặt lại" CssClass="btn btn-vien" OnClick="btnDatLaiLoc_Click" />
                        </div>
                    </div>
                </section>

                <!-- TIÊU ĐỀ DANH SÁCH XE -->
                <div id="danhSachXe" style="display: flex; align-items: baseline; justify-content: space-between; margin-bottom: 18px; flex-wrap: wrap; gap: 8px;">
                    <h2 style="margin: 0; font-size: 22px; font-weight: 700;">Danh sách xe hiện có</h2>
                    <span style="font-size: 14px; color: var(--mau-chu-phu);">
                        Tìm thấy <strong><asp:Literal ID="litTongSoXe" runat="server" Text="0" /></strong> xe phù hợp
                    </span>
                </div>

                <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
                    <asp:Literal ID="litLoi" runat="server" />
                </asp:Panel>

                <!-- DANH SÁCH XE DẠNG THẺ -->
                <div class="luoi-3-cot">
                    <asp:Repeater ID="rptDanhSachXe" runat="server">
                        <ItemTemplate>
                            <article class="the-xe">
                                <div class="anh-xe-khung">
                                    <a href='<%# ResolveUrl("~/KH/ChiTietXe.aspx?maXe=" + Eval("maXe")) %>' class="anh-xe-link" aria-label='<%# Server.HtmlEncode(Eval("mauXe").ToString()) %>'>
                                        <%# HienThiAnhHoacSvg(Eval("hinhAnh"), Eval("mauXe")) %>
                                    </a>
                                    <span class='<%# HeThongDatXeOto.XuLy.CssTrangThaiXe(Eval("trangThai").ToString()) %> badge-tren-anh'>
                                        <%# HeThongDatXeOto.XuLy.TenTrangThaiXe(Eval("trangThai").ToString()) %>
                                    </span>
                                </div>

                                <div class="than-the-xe">
                                    <h3 style="margin: 0 0 4px; font-size: 17px; font-weight: 700;">
                                        <a href='<%# ResolveUrl("~/KH/ChiTietXe.aspx?maXe=" + Eval("maXe")) %>' style="color: var(--mau-chu);">
                                            <%# Server.HtmlEncode(Eval("mauXe").ToString()) %>
                                        </a>
                                    </h3>
                                    <div style="font-size: 13px; color: var(--mau-chu-phu);">
                                        Biển số: <strong><%# Server.HtmlEncode(Eval("bienSoXe").ToString()) %></strong>
                                    </div>

                                    <div class="thong-so-xe">
                                        <span class="chip-thong-so"><%# string.IsNullOrEmpty(Convert.ToString(Eval("hangXe"))) ? "Đa hãng" : Server.HtmlEncode(Eval("hangXe").ToString()) %></span>
                                        <span class="chip-thong-so"><%# Eval("soCho") == DBNull.Value ? "Tiêu chuẩn" : Eval("soCho") + " chỗ" %></span>
                                    </div>

                                    <div class="chan-the-xe">
                                        <div class="gia-xe">
                                            <%# HeThongDatXeOto.XuLy.DinhDangTien(Eval("giaThue")) %><span>/ngày</span>
                                        </div>
                                        <a href='<%# ResolveUrl("~/KH/ChiTietXe.aspx?maXe=" + Eval("maXe")) %>' class="btn btn-nhat btn-nho">Xem chi tiết</a>
                                    </div>
                                </div>
                            </article>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>

                <!-- KHI KHÔNG CÓ XE PHÙ HỢP -->
                <asp:Panel ID="pnlKhongCoXe" runat="server" Visible="false" CssClass="khung-trong">
                    <p style="margin: 0 0 10px; font-size: 16px; font-weight: 600; color: var(--mau-chu);">Không tìm thấy xe phù hợp với tiêu chí lọc</p>
                    <p style="margin: 0; font-size: 14px;">Bạn hãy thử thay đổi từ khóa, khoảng giá hoặc nhấn "Đặt lại" để xem toàn bộ xe.</p>
                </asp:Panel>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- Hộp thoại Chat AI nổi góc dưới bên phải (nằm ngoài UpdatePanel để không bị gián đoạn khi lọc xe) -->
    <uc:ChatWidget ID="ChatWidgetAI" runat="server" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptContent" runat="server">
    <script src='<%= ResolveUrl("~/Scripts/chat-ai.js?v=3") %>'></script>
    <script>
        (function () {
            var header = document.getElementById("headerKH");
            if (!header) return;

            function capNhatMenuTrongSuot() {
                if (window.scrollY > 40) {
                    header.classList.add("da-cuon");
                } else {
                    header.classList.remove("da-cuon");
                }
            }

            window.addEventListener("scroll", capNhatMenuTrongSuot, { passive: true });
            capNhatMenuTrongSuot();
        })();

        function cuonDenTimXe(e) {
            e.preventDefault();
            var boLoc = document.getElementById("khuVucBoLoc");
            var oTim = document.getElementById("<%= txtTuKhoa.ClientID %>");
            if (boLoc) boLoc.scrollIntoView({ behavior: "smooth", block: "center" });
            if (oTim) setTimeout(function () { oTim.focus(); }, 320);
        }
    </script>
</asp:Content>
