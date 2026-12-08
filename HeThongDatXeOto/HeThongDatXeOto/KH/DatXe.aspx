<%@ Page Title="Đặt xe - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="DatXe.aspx.cs" Inherits="HeThongDatXeOto.KH.DatXe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .dat-xe-luoi {
            display: grid;
            grid-template-columns: 1.3fr 0.9fr;
            gap: 24px;
            align-items: start;
        }
        .dong-tong-ket {
            display: flex;
            justify-content: space-between;
            align-items: center;
            padding: 10px 0;
            border-bottom: 1px solid var(--mau-vien);
            font-size: 14px;
        }
        .dong-tong-ket:last-child { border-bottom: none; }
        .tong-tien-lon {
            font-size: 24px;
            font-weight: 800;
            color: var(--mau-chinh);
        }
        @media (max-width: 820px) {
            .dat-xe-luoi { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-bottom: 16px;">
        <asp:HyperLink ID="lnkQuayLaiXe" runat="server" NavigateUrl="~/KH/TrangChu.aspx" style="font-size: 14px; font-weight: 600;">&larr; Quay lại thông tin xe</asp:HyperLink>
    </div>

    <h1 class="tieu-de-trang">Đặt thuê xe</h1>
    <p class="mo-ta-trang">Chọn thời gian nhận và trả xe để hệ thống tự động tính chi phí thuê.</p>

    <asp:Panel ID="pnlLoi" runat="server" Visible="false" CssClass="thong-bao thong-bao-loi">
        <asp:Literal ID="litLoi" runat="server" />
    </asp:Panel>

    <asp:Panel ID="pnlFormDatXe" runat="server">
        <asp:HiddenField ID="hfMaXe" runat="server" />
        <asp:HiddenField ID="hfGiaThue" runat="server" />

        <div class="dat-xe-luoi">
            <!-- BIỂU MẪU CHỌN NGÀY GIỜ -->
            <div class="the-noi-dung">
                <h2 style="margin: 0 0 18px; font-size: 18px;">Thời gian nhận &amp; trả xe</h2>

                <div class="luoi-2-cot">
                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtNgayNhan.ClientID %>">Ngày giờ nhận xe *</label>
                        <asp:TextBox ID="txtNgayNhan" runat="server" TextMode="DateTimeLocal" CssClass="o-nhap" />
                    </div>
                    <div class="nhom-form">
                        <label class="nhan-form" for="<%= txtNgayTra.ClientID %>">Ngày giờ trả xe *</label>
                        <asp:TextBox ID="txtNgayTra" runat="server" TextMode="DateTimeLocal" CssClass="o-nhap" />
                    </div>
                </div>

                <div id="canhBaoNgayClient" class="thong-bao thong-bao-canh-bao" style="display: none;"></div>

                <div class="nhom-form" style="margin-top: 8px;">
                    <label class="nhan-form">Địa điểm nhận và trả xe</label>
                    <input type="text" class="o-nhap" value="254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng" readonly="readonly" />
                </div>

                <div style="margin-top: 20px; display: flex; gap: 12px; flex-wrap: wrap;">
                    <asp:Button ID="btnXacNhanDatXe" runat="server" Text="Tiếp tục đến thanh toán" CssClass="btn btn-chinh" OnClick="btnXacNhanDatXe_Click" />
                    <a href='<%= ResolveUrl("~/KH/TrangChu.aspx") %>' class="btn btn-vien">Hủy bỏ</a>
                </div>
            </div>

            <!-- TÓM TẮT CHI PHÍ -->
            <aside class="the-noi-dung">
                <h2 style="margin: 0 0 14px; font-size: 18px;">Tóm tắt đơn đặt xe</h2>

                <div style="padding: 14px; background: var(--mau-nen); border-radius: var(--bo-goc-sm); border: 1px solid var(--mau-vien); margin-bottom: 16px;">
                    <div style="font-size: 16px; font-weight: 700; color: var(--mau-chu);">
                        <asp:Literal ID="litTenXe" runat="server" />
                    </div>
                    <div style="font-size: 13px; color: var(--mau-chu-phu); margin-top: 4px;">
                        Biển số: <strong><asp:Literal ID="litBienSo" runat="server" /></strong>
                    </div>
                </div>

                <div class="dong-tong-ket">
                    <span style="color: var(--mau-chu-phu);">Đơn giá thuê</span>
                    <strong><asp:Literal ID="litGiaNgay" runat="server" /> / ngày</strong>
                </div>

                <div class="dong-tong-ket">
                    <span style="color: var(--mau-chu-phu);">Số ngày thuê dự kiến</span>
                    <strong id="lblSoNgayClient">1 ngày</strong>
                </div>

                <div class="dong-tong-ket" style="padding-top: 14px;">
                    <span style="font-weight: 700;">Tổng tiền tạm tính</span>
                    <span id="lblTongTienClient" class="tong-tien-lon"><asp:Literal ID="litTongTienBanDau" runat="server" /></span>
                </div>

                <p style="margin: 14px 0 0; font-size: 12px; color: var(--mau-chu-phu);">
                    * Số ngày thuê được tính làm tròn lên theo từng chu kỳ 24 giờ (tối thiểu 1 ngày). Hệ thống sẽ xác thực lại thời gian và lịch trống khi bạn xác nhận.
                </p>
            </aside>
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptContent" runat="server">
    <script>
        (function () {
            var inputNhan = document.getElementById("<%= txtNgayNhan.ClientID %>");
            var inputTra = document.getElementById("<%= txtNgayTra.ClientID %>");
            var hfGia = document.getElementById("<%= hfGiaThue.ClientID %>");
            var lblSoNgay = document.getElementById("lblSoNgayClient");
            var lblTongTien = document.getElementById("lblTongTienClient");
            var canhBao = document.getElementById("canhBaoNgayClient");

            if (!inputNhan || !inputTra || !hfGia) return;

            function tinhTienTuDong() {
                var giaNgay = parseFloat(hfGia.value) || 0;
                var bd = new Date(inputNhan.value);
                var kt = new Date(inputTra.value);

                if (isNaN(bd.getTime()) || isNaN(kt.getTime())) {
                    lblSoNgay.textContent = "--";
                    lblTongTien.textContent = "0đ";
                    return;
                }

                var hieuMs = kt.getTime() - bd.getTime();
                if (hieuMs < 3600000) {
                    canhBao.style.display = "block";
                    canhBao.textContent = "Thời gian trả xe phải sau thời gian nhận xe ít nhất 1 giờ.";
                    lblSoNgay.textContent = "Không hợp lệ";
                    lblTongTien.textContent = "0đ";
                    return;
                }

                canhBao.style.display = "none";
                var soNgay = Math.max(1, Math.ceil(hieuMs / 86400000));
                lblSoNgay.textContent = soNgay + " ngày";
                lblTongTien.textContent = dinhDangTienVND(soNgay * giaNgay);
            }

            inputNhan.addEventListener("change", tinhTienTuDong);
            inputTra.addEventListener("change", tinhTienTuDong);
            tinhTienTuDong();
        })();
    </script>
</asp:Content>
