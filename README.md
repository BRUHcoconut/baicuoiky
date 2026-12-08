# ĐỘT NHẬP (2D Top-down Stealth-Puzzle Game)

Đồ án môn học **Lập trình Game cơ bản** & **Lập trình Âm thanh** — Học viện Công nghệ Bưu chính Viễn thông (PTIT).

* **Sinh viên thực hiện:** Nguyễn Bá Hùng — B24DCGA058
* **Lớp hành chính:** D24CQGA02-B
* **Đơn vị:** Viện Công nghệ Thông tin và Truyền thông (CDIT)
* **Nền tảng phát triển:** Unity Engine (C#, URP 2D, TextMeshPro)

---

## Giới thiệu trò chơi

**Đột Nhập** là trò chơi hành động lén lút kết hợp giải đố không gian góc nhìn từ trên xuống (2D Top-down Stealth-Puzzle). Người chơi vào vai một đặc vụ thâm nhập vào các khu căn cứ an ninh nghiêm ngặt, tận dụng điểm mù tầm nhìn, thùng ẩn nấp, thiết bị phát sóng âm đánh lạc hướng và kỹ năng hack hệ thống để vượt qua lính gác trước khi hết giờ.

Phiên bản hiện tại hoàn thiện trọn vẹn **15 màn chơi đầu tiên (Level 01 – Level 15)** chia thành 3 chương với độ khó tăng tiến theo đường cong răng cưa (Sawtooth Curve).

## Tính năng & Cơ chế chính

* **Hệ thống AI Lính gác (FSM) & Báo động mất tích:** 4 nhóm lính gác (`Static/Rotating Sentry`, `Patrol Guard`, `Paired Sentry`, `Heavy Enforcer`) với nón tầm nhìn kiểm tra vật cản theo thời gian thực. Lính tuần tra sẽ kích hoạt báo động nếu phát hiện đồng đội biến mất khỏi chốt cũ.
* **Tương tác môi trường & Bẫy an ninh:** Thùng ẩn nấp, bẫy tia Laser cố định/nhấp nháy, Camera quét góc, trạm máy chủ Hack ngắt nguồn và hệ thống thẻ từ phân màu hiển thị đa thẻ trên HUD.
* **Lập trình Âm thanh gắn kết gameplay:**
  * Bộ lọc thông thấp động (`AudioLowPassFilter`) tạo hiệu ứng âm thanh bóp nghẹt khi nhân vật ẩn nấp trong thùng kín.
  * Định thời âm thanh bước chân theo chu kỳ vận tốc di chuyển.
  * Âm thanh vòng lặp theo trạng thái giữ phím khi hack máy chủ.
  * Thiết bị `AudioTerminal` mô phỏng bán kính lan truyền sóng âm kéo lính gác rời vị trí chốt.

## Phím điều khiển

| Phím | Chức năng |
| :--- | :--- |
| **`W` `A` `S` `D`** / **Phím mũi tên** | Di chuyển nhân vật 8 hướng |
| **`E`** (Nhấn) | Chui vào / Thoát khỏi thùng ẩn nấp; Kích hoạt trạm phát sóng âm |
| **`E`** (Nhấn giữ) | Hack trạm máy chủ để ngắt lưới Laser / mở khóa cửa |
| **`F`** | Hạ gục lén lút từ phía sau lưng lính thường |
| **`Esc`** | Tạm dừng trò chơi & điều chỉnh âm lượng BGM / SFX |

1. Truy cập mục **Releases** ở cột bên phải của repository này và tải file nén bản build Windows (`.zip`).
2. Giải nén toàn bộ thư mục ra máy tính (giữ nguyên file `.exe` cùng thư mục `_Data` và các file `.dll` đi kèm).
3. Mở file `.exe` để trải nghiệm trực tiếp từ **Level 01 đến Level 15**.
