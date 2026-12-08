/* ==========================================================================
   DKD - JavaScript thuần điều khiển hộp thoại Chat AI nổi (AJAX không reload)
   - Chống XSS tuyệt đối: 100% dùng textContent / DOM an toàn (không gán HTML thô)
   - Giới hạn 300 ký tự, hỗ trợ truyền sẵn ngày nhận/trả khi bấm "Đặt ngay"
   - Hỗ trợ form để lại SĐT yêu cầu nhân viên gọi lại khi AI chưa hiểu (P3 #13)
   ========================================================================== */

(function () {
    var root = document.getElementById("dkdChatRoot");
    if (!root) return;

    var endpoint = root.getAttribute("data-endpoint");
    var baseKH = root.getAttribute("data-base-kh") || "/KH/";
    var btnMo = document.getElementById("btnMoChatAI");
    var btnDong = document.getElementById("btnDongChatAI");
    var hopThoai = document.getElementById("hopThoaiChatAI");
    var khungTin = document.getElementById("khungTinNhanAI");
    var oNhap = document.getElementById("txtTinNhanAI");
    var btnGui = document.getElementById("btnGuiTinAI");
    var nhomGoiY = document.getElementById("nhomGoiYAI");

    var daTaiLichSu = false;
    var dangGui = false;
    var MAX_LEN = 300;
    var STORAGE_KEY = "dkd_chat_ai_guest_v3";

    function layMaXeDangXem() {
        try {
            var params = new URLSearchParams(window.location.search);
            var ma = parseInt(params.get("maXe"), 10);
            return isNaN(ma) || ma <= 0 ? "" : String(ma);
        } catch (e) {
            return "";
        }
    }

    var maXeHienTai = layMaXeDangXem();

    if (maXeHienTai && nhomGoiY) {
        capNhatGoiY([
            "Xe này còn trống cuối tuần này không?",
            "Xe này thuê 3 ngày bao nhiêu?",
            "Đánh giá xe này",
            "Còn xe nào rẻ hơn không?"
        ]);
    }

    function cuonXuongCuoi() {
        if (khungTin) khungTin.scrollTop = khungTin.scrollHeight;
    }

    function capNhatGoiY(danhSach) {
        if (!nhomGoiY || !danhSach || !danhSach.length) return;
        nhomGoiY.textContent = "";
        for (var i = 0; i < danhSach.length && i < 4; i++) {
            var btn = document.createElement("button");
            btn.type = "button";
            btn.className = "chip-goi-y";
            btn.setAttribute("data-msg", danhSach[i]);
            btn.textContent = danhSach[i];
            nhomGoiY.appendChild(btn);
        }
    }

    function taoDanhSachTheXe(theXeList) {
        if (!theXeList || !theXeList.length) return null;
        var wrap = document.createElement("div");
        wrap.className = "ds-the-xe-ai";

        for (var i = 0; i < theXeList.length; i++) {
            var x = theXeList[i];
            var card = document.createElement("div");
            card.className = "the-xe-ai-item";

            var ten = document.createElement("div");
            ten.className = "the-xe-ai-ten";
            ten.textContent = x.tenXe;

            var phu = document.createElement("div");
            phu.className = "the-xe-ai-phu";
            phu.textContent = x.thongSo + " • " + x.trangThai;

            var chan = document.createElement("div");
            chan.className = "the-xe-ai-chan";

            var gia = document.createElement("span");
            gia.className = "the-xe-ai-gia";
            gia.textContent = x.gia;

            var nutNhom = document.createElement("div");
            nutNhom.className = "the-xe-ai-nut";

            var linkXem = document.createElement("a");
            linkXem.className = "nut-ai-nho";
            linkXem.href = baseKH + "ChiTietXe.aspx?maXe=" + encodeURIComponent(x.maXe);
            linkXem.textContent = "Xem";
            nutNhom.appendChild(linkXem);

            if (x.sanSang) {
                var linkDat = document.createElement("a");
                linkDat.className = "nut-ai-nho chinh";
                var datUrl = baseKH + "DatXe.aspx?maXe=" + encodeURIComponent(x.maXe);
                // P3 #12: Truyền sẵn ngày nhận/trả từ cuộc trò chuyện sang trang DatXe.aspx
                if (x.ngayNhanIso) datUrl += "&ngayNhan=" + encodeURIComponent(x.ngayNhanIso);
                if (x.ngayTraIso) datUrl += "&ngayTra=" + encodeURIComponent(x.ngayTraIso);
                linkDat.href = datUrl;
                linkDat.textContent = "Đặt ngay";
                nutNhom.appendChild(linkDat);
            }

            chan.appendChild(gia);
            chan.appendChild(nutNhom);
            card.appendChild(ten);
            card.appendChild(phu);
            card.appendChild(chan);
            wrap.appendChild(card);
        }
        return wrap;
    }

    // P3 #13: Tạo form để lại số điện thoại + link gọi hotline ngay trong hộp chat
    function taoFormGoiLai(hotline) {
        var box = document.createElement("div");
        box.className = "khung-goi-lai-ai";

        var td = document.createElement("div");
        td.className = "khung-goi-lai-tieu-de";
        td.textContent = "Để lại SĐT để nhân viên DKD gọi lại ngay:";

        var dong = document.createElement("div");
        dong.className = "khung-goi-lai-dong";

        var inputSdt = document.createElement("input");
        inputSdt.type = "tel";
        inputSdt.className = "o-nhap-sdt-ai";
        inputSdt.placeholder = "VD: 0912345678";
        inputSdt.maxLength = 15;

        var btnGuiSdt = document.createElement("button");
        btnGuiSdt.type = "button";
        btnGuiSdt.className = "nut-gui-sdt-ai";
        btnGuiSdt.textContent = "Gọi lại tôi";

        btnGuiSdt.addEventListener("click", function () {
            var sdt = inputSdt.value.trim();
            if (!/^0[0-9]{9,10}$/.test(sdt)) {
                themBongTin("ai", "Số điện thoại chưa hợp lệ (gồm 10–11 chữ số, bắt đầu bằng 0).", "");
                return;
            }
            btnGuiSdt.disabled = true;
            btnGuiSdt.textContent = "Đang gửi...";

            fetch(endpoint + "?action=callback", {
                method: "POST",
                credentials: "same-origin",
                headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
                body: "sdt=" + encodeURIComponent(sdt)
            })
                .then(function (r) { return r.json(); })
                .then(function (data) {
                    if (data && data.ok) {
                        inputSdt.disabled = true;
                        btnGuiSdt.textContent = "Đã gửi";
                        themBongTin("ai", data.phanHoi, data.thoiGian || "");
                    } else {
                        btnGuiSdt.disabled = false;
                        btnGuiSdt.textContent = "Gọi lại tôi";
                        themBongTin("ai", (data && data.loi) ? data.loi : "Không thể gửi yêu cầu lúc này.", "");
                    }
                })
                .catch(function () {
                    btnGuiSdt.disabled = false;
                    btnGuiSdt.textContent = "Gọi lại tôi";
                    themBongTin("ai", "Mất kết nối máy chủ, bạn vui lòng gọi trực tiếp Hotline " + (hotline || "1900 6868") + ".", "");
                });
        });

        dong.appendChild(inputSdt);
        dong.appendChild(btnGuiSdt);

        var linkGoi = document.createElement("a");
        linkGoi.className = "hotline-link-ai";
        linkGoi.href = "tel:" + String(hotline || "19006868").replace(/\s+/g, "");
        linkGoi.textContent = "Gọi ngay Hotline: " + (hotline || "1900 6868");

        box.appendChild(td);
        box.appendChild(dong);
        box.appendChild(linkGoi);
        return box;
    }

    function themBongTin(loai, noiDung, thoiGian, theXeList, hienFormGoiLai, hotline) {
        var wrapper = document.createElement("div");
        wrapper.className = loai === "khach" ? "tin-khach" : "tin-ai";

        var bong = document.createElement("div");
        bong.className = "bong-tin";
        // Dùng textContent chống XSS 100% ở phía DOM
        bong.textContent = noiDung;
        wrapper.appendChild(bong);

        if (loai === "ai" && theXeList && theXeList.length > 0) {
            var cards = taoDanhSachTheXe(theXeList);
            if (cards) wrapper.appendChild(cards);
        }

        if (loai === "ai" && hienFormGoiLai) {
            wrapper.appendChild(taoFormGoiLai(hotline));
        }

        if (thoiGian) {
            var gio = document.createElement("div");
            gio.className = "gio-tin";
            gio.textContent = thoiGian;
            wrapper.appendChild(gio);
        }

        khungTin.appendChild(wrapper);
        cuonXuongCuoi();
        return wrapper;
    }

    function luuPhienVangLai(tinNhan, phanHoi, thoiGian, theXeList) {
        try {
            var ds = JSON.parse(sessionStorage.getItem(STORAGE_KEY) || "[]");
            ds.push({ tinNhan: tinNhan, phanHoi: phanHoi, thoiGian: thoiGian, theXe: theXeList || [] });
            if (ds.length > 20) ds = ds.slice(ds.length - 20);
            sessionStorage.setItem(STORAGE_KEY, JSON.stringify(ds));
        } catch (e) { }
    }

    function taiLichSuNeuCan() {
        if (daTaiLichSu) return;
        daTaiLichSu = true;

        fetch(endpoint + "?action=history", { credentials: "same-origin" })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                if (!data || !data.ok) return;

                if (data.daDangNhap && data.lichSu && data.lichSu.length > 0) {
                    for (var i = 0; i < data.lichSu.length; i++) {
                        var item = data.lichSu[i];
                        themBongTin("khach", item.tinNhan, item.thoiGian);
                        if (item.phanHoi) themBongTin("ai", item.phanHoi, "");
                    }
                } else if (!data.daDangNhap) {
                    try {
                        var ds = JSON.parse(sessionStorage.getItem(STORAGE_KEY) || "[]");
                        for (var j = 0; j < ds.length; j++) {
                            themBongTin("khach", ds[j].tinNhan, ds[j].thoiGian);
                            if (ds[j].phanHoi) themBongTin("ai", ds[j].phanHoi, "", ds[j].theXe);
                        }
                    } catch (e) { }
                }
            })
            .catch(function () { });
    }

    function moHopThoai() {
        root.classList.add("mo");
        if (hopThoai) hopThoai.setAttribute("aria-hidden", "false");
        taiLichSuNeuCan();
        if (oNhap) setTimeout(function () { oNhap.focus(); }, 100);
    }

    function dongHopThoai() {
        root.classList.remove("mo");
        if (hopThoai) hopThoai.setAttribute("aria-hidden", "true");
    }

    function guiTinNhan(noiDungTuyChon) {
        if (dangGui) return;
        var tin = (typeof noiDungTuyChon === "string" ? noiDungTuyChon : oNhap.value).trim();
        if (!tin) return;

        if (tin.length > MAX_LEN) {
            themBongTin("ai", "Tin nhắn tối đa " + MAX_LEN + " ký tự. Bạn vui lòng viết ngắn gọn hơn nhé.", "");
            return;
        }

        dangGui = true;
        btnGui.disabled = true;
        if (typeof noiDungTuyChon !== "string") oNhap.value = "";

        var lucNay = new Date();
        var gioHienTai = ("0" + lucNay.getHours()).slice(-2) + ":" + ("0" + lucNay.getMinutes()).slice(-2);
        themBongTin("khach", tin, gioHienTai);
        var dangGo = themBongTin("ai", "Đang tra cứu dữ liệu DKD...", "");

        var body = "tinNhan=" + encodeURIComponent(tin);
        if (maXeHienTai) {
            body += "&maXe=" + encodeURIComponent(maXeHienTai);
        }

        fetch(endpoint, {
            method: "POST",
            credentials: "same-origin",
            headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
            body: body
        })
            .then(function (r) { return r.json(); })
            .then(function (data) {
                if (dangGo && dangGo.parentNode) dangGo.parentNode.removeChild(dangGo);
                if (data && data.ok) {
                    themBongTin("ai", data.phanHoi, data.thoiGian || "", data.theXe, data.hienFormGoiLai, data.hotline);
                    if (data.goiY && data.goiY.length > 0) {
                        capNhatGoiY(data.goiY);
                    }
                    luuPhienVangLai(tin, data.phanHoi, data.thoiGian || gioHienTai, data.theXe);
                } else {
                    themBongTin("ai", (data && data.loi) ? data.loi : "Không thể nhận phản hồi lúc này.", "");
                }
            })
            .catch(function () {
                if (dangGo && dangGo.parentNode) dangGo.parentNode.removeChild(dangGo);
                themBongTin("ai", "Mất kết nối đến máy chủ. Vui lòng thử lại.", "");
            })
            .finally(function () {
                dangGui = false;
                btnGui.disabled = false;
                if (oNhap) oNhap.focus();
            });
    }

    if (btnMo) btnMo.addEventListener("click", moHopThoai);
    if (btnDong) btnDong.addEventListener("click", dongHopThoai);
    if (btnGui) btnGui.addEventListener("click", function () { guiTinNhan(); });

    if (oNhap) {
        oNhap.addEventListener("keydown", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
                e.stopPropagation();
                guiTinNhan();
            }
        });
    }

    if (nhomGoiY) {
        nhomGoiY.addEventListener("click", function (e) {
            var nut = e.target.closest(".chip-goi-y");
            if (nut) {
                var cauHoi = nut.getAttribute("data-msg") || nut.textContent;
                guiTinNhan(cauHoi);
            }
        });
    }
})();
