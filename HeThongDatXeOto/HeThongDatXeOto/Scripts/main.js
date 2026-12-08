/* ==========================================================================
   DKD - JavaScript thuần dùng chung cho toàn hệ thống
   ========================================================================== */

(function () {
    // 1. Bật/tắt menu di động ở giao diện khách hàng
    var btnMenu = document.getElementById("btnMenuMobile");
    var navMenu = document.getElementById("menuChinhKH");
    if (btnMenu && navMenu) {
        btnMenu.addEventListener("click", function () {
            navMenu.classList.toggle("mo");
        });
    }

    // 2. Bật/tắt sidebar di động ở giao diện quản trị
    var btnSidebar = document.getElementById("btnSidebarMobile");
    var sidebar = document.getElementById("adminSidebar");
    var overlay = document.getElementById("adminOverlay");

    function dongSidebar() {
        if (sidebar) sidebar.classList.remove("mo");
        if (overlay) overlay.classList.remove("hien");
    }

    if (btnSidebar && sidebar) {
        btnSidebar.addEventListener("click", function () {
            sidebar.classList.toggle("mo");
            if (overlay) overlay.classList.toggle("hien");
        });
    }

    if (overlay) {
        overlay.addEventListener("click", dongSidebar);
    }

    // 3. Thanh menu trong suốt ở đầu Trang chủ, trả về màu cũ khi cuộn xuống
    var headerKH = document.getElementById("headerKH");
    if (headerKH && document.body.classList.contains("co-hero-banner")) {
        function capNhatHeaderKhiCuon() {
            if (window.scrollY > 40) {
                headerKH.classList.add("da-cuon");
            } else {
                headerKH.classList.remove("da-cuon");
            }
        }
        window.addEventListener("scroll", capNhatHeaderKhiCuon, { passive: true });
        capNhatHeaderKhiCuon();
    }
    // 4. Nâng cấp thông báo (.thong-bao): thêm nút đóng và chế độ toast nổi tự ẩn sau 5.5 giây
    function khoiTaoThongBao() {
        var danhSach = document.querySelectorAll(".thong-bao");
        for (var i = 0; i < danhSach.length; i++) {
            (function (el) {
                if (el.getAttribute("data-tb-ready") === "1") return;
                if (el.style.display === "none") return;
                if (!el.textContent || !el.textContent.trim()) return;

                el.setAttribute("data-tb-ready", "1");

                // Chỉ đưa lên góc trên phải với thông báo thành công / lỗi không chứa liên kết hành động
                var laToast = (el.classList.contains("thong-bao-thanh-cong") || el.classList.contains("thong-bao-loi"))
                    && !el.querySelector("a");
                if (laToast) {
                    el.classList.add("thong-bao-toast");
                }

                // Thêm nút đóng (×)
                var btnDong = document.createElement("button");
                btnDong.type = "button";
                btnDong.className = "thong-bao-dong";
                btnDong.setAttribute("aria-label", "Đóng thông báo");
                btnDong.textContent = "×";
                btnDong.addEventListener("click", function () {
                    el.classList.add("an-dan");
                    setTimeout(function () { el.style.display = "none"; }, 280);
                });
                el.appendChild(btnDong);

                // Tự động ẩn nhẹ nhàng sau 5.5 giây đối với thông báo thành công dạng toast
                if (laToast && el.classList.contains("thong-bao-thanh-cong")) {
                    setTimeout(function () {
                        if (el.style.display !== "none") {
                            el.classList.add("an-dan");
                            setTimeout(function () { el.style.display = "none"; }, 280);
                        }
                    }, 5500);
                }
            })(danhSach[i]);
        }
    }

    khoiTaoThongBao();

    // Tự chạy lại sau mỗi lần UpdatePanel cập nhật một phần trang
    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            khoiTaoThongBao();
        });
    }
})();

// Hàm định dạng tiền VNĐ dùng ở phía trình duyệt (VD: trang DatXe)
function dinhDangTienVND(soTien) {
    var so = Math.round(Number(soTien) || 0);
    return so.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".") + "đ";
}
