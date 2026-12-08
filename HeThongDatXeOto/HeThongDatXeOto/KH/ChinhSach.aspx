<%@ Page Title="Chính sách thuê xe - DKD" Language="C#" MasterPageFile="~/MasterPages/Site1.Master" AutoEventWireup="true" CodeBehind="ChinhSach.aspx.cs" Inherits="HeThongDatXeOto.KH.ChinhSach" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .chinh-sach-muc {
            margin-bottom: 18px;
        }
        .chinh-sach-muc h2 {
            margin: 0 0 10px;
            font-size: 18px;
            color: var(--mau-chu);
        }
        .chinh-sach-muc ul {
            margin: 0;
            padding-left: 20px;
            color: var(--mau-chu-phu);
        }
        .chinh-sach-muc li { margin-bottom: 6px; }
        .ban-do-nho {
            width: 100%;
            height: 300px;
            border: 1px solid var(--mau-vien);
            border-radius: var(--bo-goc-md);
            overflow: hidden;
        }
        .ban-do-nho iframe { width: 100%; height: 100%; border: 0; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="tieu-de-trang">Chính sách &amp; Điều khoản thuê xe</h1>
    <p class="mo-ta-trang">Quy định rõ ràng giúp khách hàng yên tâm trong suốt quá trình đặt, nhận và trả xe tại DKD.</p>

    <div class="the-noi-dung chinh-sach-muc">
        <h2>1. Giấy tờ và điều kiện thuê xe</h2>
        <ul>
            <li>Khách hàng có Căn cước công dân (CCCD) gắn chip bản gốc còn hiệu lực.</li>
            <li>Có Giấy phép lái xe ô tô hạng B1/B2 trở lên khớp với thông tin đã đăng ký tài khoản.</li>
            <li>Kiểm tra tình trạng xe và ký biên bản bàn giao trước khi di chuyển.</li>
        </ul>
    </div>

    <div class="the-noi-dung chinh-sach-muc">
        <h2>2. Cách tính giá thuê &amp; Thanh toán</h2>
        <ul>
            <li>Giá thuê được tính theo ngày (mỗi chu kỳ 24 giờ kể từ thời điểm nhận xe, tối thiểu 1 ngày).</li>
            <li>Hỗ trợ thanh toán chuyển khoản VietQR, thẻ ngân hàng, ví điện tử hoặc tiền mặt khi nhận xe.</li>
            <li>Khách hàng có thể chủ động hủy đơn miễn phí khi đơn vẫn đang ở trạng thái <strong>Chờ thanh toán</strong>.</li>
        </ul>
    </div>

    <div class="the-noi-dung chinh-sach-muc">
        <h2>3. Quy định trả xe &amp; Trách nhiệm</h2>
        <ul>
            <li>Trả xe đúng giờ ghi trên hợp đồng và giữ vệ sinh nội thất cơ bản.</li>
            <li>Tuân thủ luật giao thông đường bộ; không sử dụng xe vào mục đích trái pháp luật.</li>
            <li>Trường hợp trả xe trễ hoặc vi phạm điều khoản nhiều lần, tài khoản có thể bị tạm khóa để xác minh.</li>
        </ul>
    </div>

    <div class="the-noi-dung">
        <h2 style="margin: 0 0 10px; font-size: 18px;">4. Địa điểm giao nhận xe</h2>
        <p style="margin: 0 0 14px; font-size: 14px; color: var(--mau-chu-phu);">
            Mọi thủ tục giao và trả xe được thực hiện tại: <strong>254 Nguyễn Văn Linh, P. Thạc Gián, Quận Thanh Khê, TP. Đà Nẵng</strong>.
        </p>
        <div class="ban-do-nho">
            <iframe
                title="Địa điểm giao nhận xe DKD"
                loading="lazy"
                referrerpolicy="no-referrer-when-downgrade"
                src="https://www.google.com/maps?q=254+Nguyen+Van+Linh,+Thac+Gian,+Thanh+Khe,+Da+Nang&amp;output=embed">
            </iframe>
        </div>
    </div>
</asp:Content>
