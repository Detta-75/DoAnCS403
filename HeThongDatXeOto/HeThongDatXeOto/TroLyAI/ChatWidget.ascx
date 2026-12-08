<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ChatWidget.ascx.cs" Inherits="HeThongDatXeOto.TroLyAI.ChatWidget" %>

<!-- HỘP THOẠI TRỢ LÝ AI NỔI GÓC DƯỚI BÊN PHẢI (CHỈ NHÚNG Ở TRANG CHỦ & CHI TIẾT XE) -->
<div id="dkdChatRoot" class="chat-ai-root"
     data-endpoint='<%= ResolveUrl("~/TroLyAI/ChatAIHandler.ashx") %>'
     data-base-kh='<%= ResolveUrl("~/KH/") %>'>
    <!-- Nút mở hộp thoại nổi -->
    <button type="button" id="btnMoChatAI" class="chat-ai-fab" aria-label="Mở Trợ lý AI DKD" title="Tư vấn thuê xe cùng DKD AI">
        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
            <path d="M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z" />
            <circle cx="9" cy="10" r="1" fill="currentColor" stroke="none" />
            <circle cx="12" cy="10" r="1" fill="currentColor" stroke="none" />
            <circle cx="15" cy="10" r="1" fill="currentColor" stroke="none" />
        </svg>
        <span class="chat-ai-fab-text">Tư vấn AI</span>
    </button>

    <!-- Cửa sổ hộp thoại nổi -->
    <section id="hopThoaiChatAI" class="chat-ai-box" aria-label="Trợ lý AI tư vấn DKD" aria-hidden="true">
        <header class="chat-ai-header">
            <div class="chat-ai-header-trai">
                <span class="chat-ai-avatar">AI</span>
                <div>
                    <div class="chat-ai-ten">Trợ lý DKD</div>
                    <div class="chat-ai-trang-thai"><span class="cham-online"></span>Tư vấn xe, lịch trống &amp; đặt xe 24/7</div>
                </div>
            </div>
            <button type="button" id="btnDongChatAI" class="chat-ai-nut-dong" aria-label="Đóng hộp thoại">&times;</button>
        </header>

        <div id="khungTinNhanAI" class="chat-ai-messages">
            <div class="tin-ai">
                <div class="bong-tin">
                    Xin chào! Tôi là <strong>Trợ lý AI DKD</strong>. Bạn có thể hỏi theo ngân sách ("có 3 triệu thuê 2 ngày"), khoảng ngày ("từ 20/12 đến 25/12"), so sánh 2 xe, kiểm tra đơn hoặc thủ tục/bảo hiểm nhé!
                </div>
            </div>
        </div>

        <!-- Các nút câu hỏi gợi ý nhanh (100% tương thích BoNaoAI, tự đổi theo ngữ cảnh) -->
        <div class="chat-ai-goi-y" id="nhomGoiYAI">
            <button type="button" class="chip-goi-y" data-msg="Có 3 triệu thuê 2 ngày chọn xe nào?">3 triệu thuê 2 ngày</button>
            <button type="button" class="chip-goi-y" data-msg="So sánh Toyota Camry 2.5Q và Mazda 3 Premium">So sánh Camry &amp; Mazda 3</button>
            <button type="button" class="chip-goi-y" data-msg="Xe 7 chỗ còn trống cuối tuần này">Xe 7 chỗ cuối tuần</button>
            <button type="button" class="chip-goi-y" data-msg="Đơn của tôi">Đơn của tôi</button>
        </div>

        <!-- Ô nhập tin nhắn (giới hạn 300 ký tự chống spam/tràn dữ liệu) -->
        <div class="chat-ai-input-wrap">
            <input type="text" id="txtTinNhanAI" class="chat-ai-input" maxlength="300" autocomplete="off" placeholder="Hỏi giá, lịch trống, so sánh xe, bảo hiểm..." />
            <button type="button" id="btnGuiTinAI" class="chat-ai-send" aria-label="Gửi tin nhắn">
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
                    <line x1="22" y1="2" x2="11" y2="13" />
                    <polygon points="22 2 15 22 11 13 2 9 22 2" />
                </svg>
            </button>
        </div>
    </section>
</div>
