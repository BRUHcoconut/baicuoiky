# PROJECT CONTEXT: ĐỘT NHẬP (2D TACTICAL STEALTH)

## 1. Tổng quan & Mục tiêu đồ án
- **Tên game:** ĐỘT NHẬP
- **Thể loại:** 2D Top-Down 3/4 Tactical Stealth (Lén lút giải đố).
- **Mục tiêu:** Hoàn thiện bản build chơi được gồm **7 màn chơi cốt lõi (L01 – L07)** trong vòng 1 tháng để bảo vệ cho **4 môn học**:
  1. **Lập trình cơ bản:** Kiến trúc code hướng mô-đun, tối ưu hiệu năng, AI lính tuần tra/nghi ngờ, camera động, lưu tiến độ màn chơi.
  2. **Màn chơi (Level Design):** Thiết kế theo mô hình **Modular Mechanics** (giao thoa 2–3 cơ chế/màn, không nhồi nhét cộng dồn) và nhịp độ **Sawtooth (răng cưa)** để đảm bảo khả năng mở rộng sau Level 20.
  3. **Giao diện (UI/UX):** Phong cách Tactical Dark (Navy/Slate, nhấn Neon Cyan & Amber/Red), độ phân giải chuẩn `1920x1080` (16:9), ngôn ngữ giao diện và thông báo trong game thống nhất **100% tiếng Việt** theo tên game **ĐỘT NHẬP**.
  4. **Âm thanh (Audio):** Hệ thống `AudioMixer` tách kênh `BGM` và `SFX`, chỉnh âm lượng trong Cài đặt, hiệu ứng lọc âm trầm (Low-pass) khi nhân vật ẩn nấp, và cơ chế âm thanh tương tác trực tiếp với AI.

---

## 2. Kiến trúc Kỹ thuật & Quy tắc Bắt buộc (Coding Standards)
1. **Góc nhìn & Sắp xếp chiều sâu (2D 3/4 Y-Sorting):**
   - Sử dụng góc nhìn nghiêng 2D 3/4 (không dùng top-down thẳng đỉnh đầu).
   - Project dùng `Transparency Sort Mode = Custom Axis (0, 1, 0)`.
   - Collider va chạm vật lý của nhân vật và lính chỉ đặt ở **30% phần chân dưới** để phần đầu có thể đè tự nhiên qua cạnh tường/thùng.
2. **Tối ưu hiệu năng tương tác (Cấm `Update()` thừa):**
   - Các đối tượng `HidingSpot` (thùng gỗ, tủ đồ) **không** được dùng `Update()` để kiểm tra khoảng cách hay phím bấm.
   - `HidingSpot` chỉ dùng `OnTriggerEnter2D` / `OnTriggerExit2D` để báo cho `PlayerController` biết chỗ nấp gần nhất và bật/tắt icon `[E]`.
   - Việc lắng nghe phím `Input.GetKeyDown(KeyCode.E)` chỉ thực hiện duy nhất tại `PlayerController.cs` khi `currentSpot != null`.
3. **Xử lý Pause & Popup Tutorial:**
   - Khi hiện bảng hướng dẫn, Tạm dừng (Pause), Thắng hoặc Thua: dừng game bằng `Time.timeScale = 0f`.
   - Mọi bộ đếm tự đóng popup phải dùng Coroutine với `WaitForSecondsRealtime()`, tuyệt đối không dùng `Invoke()`.
4. **Quy tắc thao tác file của Gemini CLI:**
   - Chỉ tạo/chỉnh sửa các file script `.cs` trong `Assets/Scripts/`.
   - **Không** tự ý sửa trực tiếp nội dung các file nhị phân/YAML của Unity như `.unity`, `.prefab`, `.asset`, `.meta` (hướng dẫn người dùng thao tác kéo thả trong Unity Inspector sau khi viết xong code).
   - Giữ code gọn, tách biệt từng cơ chế thành các Component độc lập để dễ tái sử dụng cho nhiều màn chơi.

---

## 3. Hệ thống Cơ chế Mô-đun (Modular Mechanics) & Lộ trình 7 Màn
- **[A] Guard (Lính gác):** Có nón tầm nhìn (Vision Cone), trạng thái tuần tra/xoay góc và trạng thái **Nghi ngờ (Suspicious ~1s)** trước khi bắt hẳn (tăng dung sai lỗi).
- **[B] Hiding Spot (Điểm nấp):** Thùng gỗ/tủ đồ vô hiệu hóa tầm nhìn của `[A]` khi `PlayerController.isHidden == true`.
- **[C] Surface Sound / Audio Terminal:** Sàn phát tiếng động hoặc thiết bị phát sóng âm dụ `[A]` rời vị trí.
- **[D] Barrier / Keycard:** Thẻ từ và cửa khóa mở lối đi.
- **[E] Static Detection:** Camera an ninh cố định xoay quét theo chu kỳ.

**Danh sách 7 màn cần hoàn thiện:**
- **L01 (Huấn luyện):** `[A] + [B]` — Học di chuyển, nấp thùng, né nón tầm nhìn, 2-trigger exit (`ExitHintTrigger` + cửa `Exit`).
- **L02 (Điểm Mù):** `[A] xoay 90°` — 1 phòng có vách ngăn chữ U, 0 thùng nấp, canh nhịp xoay của lính.
- **L03 (Bóng Ảnh):** `[A] + [B]` — 2 phòng nhỏ thông nhau, 1 lính canh cửa giữa, 2 thùng nấp.
- **L04 (Tuần Hành):** `[A] + [B]` — 2 hành lang, 2 lính tuần tra tuyến tính A–B, 3 điểm nấp.
- **L05 (Chướng Ngại Đầu Tiên - Đỉnh Chap 1):** `[A] + [B] + [D]` — 2 phòng lớn, 3 lính, nhặt Thẻ từ đỏ (Red Keycard) để mở cửa khóa.
- **L06 (Con Mắt Số - Mở Chap 2 / Hạ nhiệt):** `[E]` — 1 sảnh lớn có cột che, 0 lính, 2 Camera quét 60°.
- **L07 (Âm Vang):** `[A] + [C]` — 2 phòng nối qua cửa hẹp, dùng Thiết bị âm thanh (Audio Terminal) phát sóng âm dụ lính rời cửa.

---

## 4. Cấu trúc Script Hiện Có & Tiến độ Hiện tại
### Cấu trúc Script (`Assets/Script/` & `Assets/Scripts/`)
- `Assets/Scripts/Core/`:
  - `GameManager.cs`: Quản lý Countdown Timer (đổi màu đỏ khi `<= 10s`, hết giờ -> Thua), Popup hướng dẫn tiếng Việt (`Time.timeScale = 0f`, `WaitForSecondsRealtime`), Thắng/Thua/Pause/Restart/NextLevel, hỗ trợ Tutorial L01.
  - `LevelManager.cs`: Quản lý 20 màn chơi (`Level_01` – `Level_20`) chia 4 Chương (5 màn/Chương), lưu tiến độ mở khóa & Best Time bằng `PlayerPrefs`, có biến `unlockAllLevelsForTesting` trên Inspector để test toàn bộ 20 màn khi bảo vệ đồ án.
- `Assets/Script/` *(các script gốc đã refactor giữ nguyên GUID liên kết Prefab/Scene)*:
  - `PlayerController.cs`: Di chuyển 8 hướng, xoay 2D, quản lý `isHidden`, tập trung toàn bộ phím `[E]` (ẩn nấp / `AudioTerminal` / giữ 2s `HackServerTerminal`), phím `[F]` hạ gục lén lút, phím giữ `[G]` kéo & giấu xác, thẻ từ phân màu `KeyColor` và tiếng bước chân.
  - `StealthCamera.cs`: Smooth follow, Look-Ahead theo hướng di chuyển, tự zoom cận cảnh (`orthographicSize`) khi `isHidden = true`.
  - `HidingSpot.cs`: Không dùng `Update()`, dùng Trigger bật/tắt icon `[E]`, đăng ký điểm nấp và chứa xác lính bất tỉnh (`maxStoredBodies`).
  - `ExitHintTrigger.cs`, `ExitTrigger.cs`, `DodgeTrigger.cs`: Tương thích cả `GameManager.Instance` và `TutorialManager.Instance`.
  - `ExitDoor.cs`, `TutorialManager.cs`: Script nguyên bản giai đoạn prototype (giữ lại cho Scene mẫu cũ).
  - `VisionCone.cs` *(đã vô hiệu hóa bằng `#if false` để tránh trùng tên class với bản mới ở `Assets/Scripts/AI/VisionCone.cs`)*.
- `Assets/Scripts/AI/`:
  - `GuardAI.cs`: 3 chế độ (`Static`, `RotatingSentry`, `Patrol`), 3 biến thể (`Standard`, `PairedSentry`, `HeavyEnforcer`), trạng thái `Suspicious` (~1.0s), điều tra âm thanh `InvestigateSound()`, bất tỉnh `KnockedOut`, rớt `dropKeycardPrefab` và phát hiện xác đồng đội chưa giấu.
  - `VisionCone.cs`: Gắn trên `Spot Light 2D` (`Light2D` + `Collider2D`), kiểm tra vật cản `obstacleMask`, đổi màu Vàng -> Cam -> Đỏ, phát hiện Player và xác `KnockedOutGuards`, hỗ trợ mở rộng tầm nhìn cho `HeavyEnforcer` và `SecurityCamera`.
  - `SecurityCamera.cs`: Camera gắn tường quét qua lại 60° theo chu kỳ cho L06, tái sử dụng `VisionCone`.
- `Assets/Scripts/Interactables/`:
  - `KeycardItem.cs` & `LockedDoor.cs`: Hệ thống thẻ từ & cửa phân màu theo `KeyColor` (`Red`, `Blue`, `Gold`, `Master`), hỗ trợ liên kết `MultiTriggerDoor` cho L17/L19.
  - `HackServerTerminal.cs`: Giữ `[E]` trong 2 giây để hack máy chủ/công tắc phụ (L08, L10), cập nhật thanh tiến trình UI và kích hoạt `MultiTriggerDoor`.
  - `MultiTriggerDoor.cs`: Cửa đa mục tiêu yêu cầu hoàn thành đủ `requiredCount` (hack hoặc thu thập mảnh dữ liệu) mới mở lối Exit.
  - `AudioTerminal.cs`: Không dùng `Update()`, dùng Trigger bật/tắt `[E]`, phát vòng sóng âm mở rộng và gọi `GuardAI.InvestigateSound()` cho L07.
- `Assets/Scripts/Audio/`:
  - `AudioManager.cs`: Singleton `DontDestroyOnLoad`, kết nối `AudioMixer` (`BGMVolume`, `SFXVolume`), phát đầy đủ SFX gameplay (bước chân, ẩn nấp, nghi ngờ, báo động, hạ gục, hack, thẻ/cửa, Thắng/Thua) và hiệu ứng Low-pass filter bóp nghẹt âm thanh khi Player ẩn nấp.
- `Assets/Scripts/UI/`:
  - `MainMenuUI.cs`: Giao diện Menu chính 100% tiếng Việt (`CHƠI NGAY`, `CHỌN MÀN`, `CÀI ĐẶT`, `THOÁT`) kết nối `AudioManager` và `LevelManager`.
  - `LevelSelectUI.cs`: Hiển thị 20 ô màn chơi chia 4 Chương từ dữ liệu `LevelManager` (mở khóa & Best Time).
  - `HUDController.cs`: Badge `"ĐANG ẨN NẤP"`, badge thẻ từ, tên màn chơi, chuẩn hóa nhãn tiếng Việt (`TẠM DỪNG`, `HOÀN THÀNH NHIỆM VỤ`, `THẤT BẠI`) và thanh trượt âm lượng trong menu Tạm dừng.

### Tiến độ Hiện tại
- **Hoàn thành (Code C#):** Toàn bộ hệ thống Core, Player & Camera, AI lính/Camera, Vật phẩm & Cơ chế tương tác (L01–L20), Audio và UI tiếng Việt đã được viết đầy đủ và đồng bộ.
- **Việc cần làm tiếp trong Unity Editor:**
  1. Xóa file cũ `Assets/Script/VisionCone.cs` trong cửa sổ Project của Unity và gắn `Assets/Scripts/AI/VisionCone.cs` + `GuardAI.cs` vào `Guard.prefab`.
  2. Dựng 20 Scene (`Level_01` – `Level_20`) và `MainMenu`, thêm vào **File -> Build Settings**, rồi kéo thả các tham chiếu UI/Prefab/AudioMixer theo mục **5. Hướng dẫn Kéo thả trong Unity Editor** bên dưới.

---

## 5. Hướng dẫn Kéo thả trong Unity Editor (Inspector)
*(Ghi chú: Thư mục script hiện tại trong project là `Assets/Script/`.)*

### 1. Điểm ẩn nấp (`HidingSpot.cs`)
- **Interact Prompt:** Kéo GameObject icon `[E]` (con của thùng gỗ/tủ đồ hoặc World Space UI) vào ô này để tự động bật/tắt khi `Player` lại gần.
- **Hide Anchor** *(tùy chọn)*: Kéo `Transform` vị trí đặt nhân vật khi ẩn nấp; nếu để trống sẽ mặc định dùng `transform.position` của điểm nấp.
- **Lưu ý Collider2D:** Bắt buộc bật **Is Trigger** trên `Collider2D` của vùng tương tác điểm nấp.

### 2. Nhân vật (`PlayerController.cs`)
- **Tag:** Đảm bảo GameObject của nhân vật mang Tag `Player`.
- **Movement / Rotation Offset:** Chỉnh `Move Speed` (mặc định `4`) và `Rotation Offset` cho khớp hướng sprite.
- **Stealth State:** Chỉnh `Hidden Alpha` (mặc định `0.3`) để điều chỉnh độ mờ của `SpriteRenderer` khi `isHidden = true`.

### 3. Camera chiến thuật (`StealthCamera.cs`)
- Gắn script `StealthCamera` lên `Main Camera` (chế độ `Orthographic`).
- **Target:** Kéo GameObject `Player` (có `PlayerController`) vào ô này *(nếu để trống, script sẽ tự tìm theo Tag `Player` lúc `Start`)*.
- **Offset:** Giữ mặc định `(0, 0, -10)` cho camera 2D.
- **Smooth Follow:** Chỉnh `Follow Smooth Time` (mặc định `0.15`) và bật `Snap On Start` để camera bám ngay khi vào màn.
- **Look-Ahead:** Chỉnh `Look Ahead Distance` (mặc định `2`), `Look Ahead Smooth Time` (mặc định `0.25`) và giữ bật `Reset Look Ahead When Hidden`.
- **Stealth Zoom:** Bật `Use Initial Camera Size` để tự lấy `Orthographic Size` hiện tại của Camera làm mức bình thường, và đặt `Hidden Ortho Size` (ví dụ `3.5`) nhỏ hơn mức bình thường để camera zoom cận cảnh khi `isHidden = true`.

### 4. Quản lý vòng đời màn chơi (`GameManager.cs` - `Assets/Scripts/Core/`)
- Tạo GameObject trống tên `_GameManager` trong mỗi màn chơi và gắn `GameManager`.
- **Countdown Timer & Timer UI:**
  - Chỉnh `Level Time Limit` (mặc định `60` giây), `Warning Threshold` (`10` giây), `Normal Timer Color` (trắng) và `Warning Timer Color` (đỏ).
  - Kéo `TextMeshProUGUI` đồng hồ trên Canvas vào **Timer Text**.
- **Popup Hướng Dẫn (Canvas):**
  - Kéo Panel thông báo vào **Popup Panel** và chữ bên trong vào **Popup Text**.
- **End & Pause Screens (Canvas):**
  - Kéo các Panel tương ứng vào **Win Panel**, **Lose Panel**, **Pause Panel**.
  - Kéo các Text hiển thị kết quả vào **Win Time Text**, **Win Best Time Text** *(tùy chọn)* và **Lose Reason Text** *(tùy chọn)*.
  - Nút UI `OnClick`: Gắn vào các hàm `GameManager.RestartGame()`, `GameManager.NextLevel()`, `GameManager.ResumeGame()`, `GameManager.ReturnToMainMenu(...)`.
- **Tutorial Mode (Chỉ dùng cho L01):**
  - Chỉ tick **Enable Tutorial** ở màn L01, rồi kéo 4 chữ trên sàn/thùng (`Floor Text Move`, `Crate Text Hide`, `Floor Text Dodge`, `Exit Text Goal`) và `Player` vào các ô tương ứng.

### 5. Quản lý 20 màn & Lưu tiến độ (`LevelManager.cs` - `Assets/Scripts/Core/`)
- Tạo GameObject `_LevelManager` (tốt nhất ở Scene khởi đầu / MainMenu vì có `DontDestroyOnLoad`) và gắn `LevelManager`.
- **Levels (L01 – L20 chia 4 Chương):** Script tự tạo sẵn 20 phần tử `L01` đến `L20` với `Scene Name` mặc định `Level_01` đến `Level_20` (`chapter` 1–4, 5 màn/Chương). Kiểm tra lại ô **Scene Name** khớp với tên Scene đã thêm vào **File -> Build Settings**.
- **Unlock All Levels For Testing:** Tick vào ô này trên Inspector khi cần mở khóa tạm thời toàn bộ 20 màn để test bất kỳ màn nào lúc bảo vệ đồ án (không ghi đè dữ liệu lưu của người chơi).
- **Main Menu Scene Name:** Nhập tên Scene Menu chính (mặc định `MainMenu`) để quay về sau khi xong `Level_20`.
- **Gọi từ UI Chọn Màn:** Gắn `OnClick` của từng nút màn chơi vào `LevelManager.LoadLevel(int index)` với `index` từ `0` (L01) đến `19` (L20).
- **Test nhanh trong Editor:** Chuột phải lên tiêu đề component `LevelManager` trong Inspector để dùng các menu **Mở khóa toàn bộ 20 màn (Lưu PlayerPrefs)** hoặc **Xóa toàn bộ tiến độ & Best Time**.

### 6. AI Lính gác & Tầm nhìn (`GuardAI.cs` & `VisionCone.cs` - `Assets/Scripts/AI/`)
- **Cập nhật Prefab `Guard`:** Xóa script cũ `Assets/Script/VisionCone.cs` trong Unity Editor (nếu còn báo Missing Script trên `Spot Light 2D`), rồi gắn `Assets/Scripts/AI/VisionCone.cs` vào `Spot Light 2D` và gắn `Assets/Scripts/AI/GuardAI.cs` lên object cha `Guard`.
- **Chế độ hoạt động (`Behavior Mode`):**
  - `Static`: Đứng cố định tại vị trí đặt ban đầu (L01, L07).
  - `RotatingSentry`: Nhập danh sách góc ở **Scan Angles** (ví dụ `[0, 90]` cho L02) và thời gian dừng **Hold Angle Duration** (`2` giây).
  - `Patrol`: Tạo các Empty GameObject làm mốc tuần tra rồi kéo vào mảng **Waypoints**, chỉnh **Move Speed**, **Waypoint Wait Time**, hoặc tick **Ping Pong Patrol** nếu muốn đi lùi lại theo đường cũ.
- **Nghi ngờ & Báo động (`Suspicious`):**
  - Chỉnh **Suspicious Duration** (mặc định `1.0` giây) và **Suspicion Decay Rate** (`1.5`).
  - Tạo icon `[?]` / `[!]` làm con của `Guard` và kéo vào **Alert Icon** (tự động giữ thẳng đứng ở độ cao **Icon World Offset**).
- **Nón tầm nhìn (`VisionCone.cs`):**
  - **Guard AI:** Kéo `Guard` vào (hoặc để trống để tự tìm ở object cha).
  - **Obstacle Mask:** Chọn Layer tường/thùng cản tầm nhìn (nếu dùng `Walls`) để lính không nhìn xuyên tường.
  - **Màu sắc:** Giữ mặc định `Normal Color` (vàng), `Suspicious Color` (cam) và `Alert Color` (đỏ) — tự động đổi màu `Light2D` của `Spot Light 2D`.
- **Dụ lính ở L07:** Script `AudioTerminal` chỉ cần gọi `guard.InvestigateSound(transform.position)`.

### 7. Vật phẩm & Cơ chế L05 – L07
- **Thẻ từ Đỏ (`KeycardItem.cs` - `Assets/Scripts/Interactables/`):**
  - Gắn `KeycardItem` lên prefab Thẻ từ có `Collider2D` bật **Is Trigger**.
  - Giữ mặc định **Keycard Id** là `"Red"` và **Keycard Display Name** là `"Thẻ từ Đỏ"`.
- **Cửa khóa (`LockedDoor.cs` - `Assets/Scripts/Interactables/`):**
  - Gắn `LockedDoor` lên cánh cửa chắn lối ra của L05.
  - Cần có `Collider2D` **không** tick `Is Trigger` để chặn đường (kéo vào **Solid Collider** hoặc để trống tự nhận), và có thể thêm 1 `Collider2D` bật `Is Trigger` lớn hơn một chút để kích hoạt kiểm tra thẻ trước khi chạm cửa.
  - Đảm bảo **Required Keycard Id** khớp `"Red"` với `KeycardItem`. Kéo **Door Visual** nếu muốn ẩn riêng phần hình ảnh cửa khi mở.
- **Camera an ninh (`SecurityCamera.cs` - `Assets/Scripts/AI/`):**
  - Tạo object cha `SecurityCamera`, gắn `SecurityCamera.cs` và xoay sẵn hướng tâm camera mong muốn trong Scene.
  - Tạo object con `Spot Light 2D` (có `Light2D`, `PolygonCollider2D` bật **Is Trigger** và script `Assets/Scripts/AI/VisionCone.cs`).
  - Chỉnh **Sweep Angle** = `60` (quét `±30°`), **Sweep Speed** (`30`), **Edge Pause Duration** (`0.8`) và kéo **Obstacle Mask** là Layer cột/tường ở L06 để Player núp sau cột không bị camera nhìn thấy.
- **Thiết bị phát âm thanh (`AudioTerminal.cs` - `Assets/Scripts/Interactables/`):**
  - Gắn `AudioTerminal` lên thiết bị ở L07 có `Collider2D` bật **Is Trigger** làm vùng tương tác.
  - Kéo icon `[E]` vào **Interact Prompt**, chỉnh **Sound Radius** (mặc định `8`, có vòng tròn Gizmo màu xanh lam trong Scene để căn chỉnh sao cho phủ tới lính canh cửa hẹp) và **Cooldown Duration** (`4` giây).
  - Nếu để bật **Use Procedural Wave Ring**, khi bấm `[E]` game tự vẽ vòng sóng âm lan tỏa bằng `LineRenderer` mà không cần sprite riêng.

### 8. Âm thanh & Giao diện (`AudioManager.cs`, `MainMenuUI.cs`, `LevelSelectUI.cs`, `HUDController.cs`)
- **Hệ thống Âm thanh (`AudioManager.cs` - `Assets/Scripts/Audio/`):**
  - Tạo GameObject `_AudioManager` ở Scene khởi đầu / `MainMenu` (`DontDestroyOnLoad`) và gắn `AudioManager`.
  - Tạo `AudioMixer` gồm 2 nhóm `BGM` và `SFX`, Expose 2 parameter đặt tên chính xác là **`BGMVolume`** và **`SFXVolume`**. Kéo `AudioMixer` vào ô **Audio Mixer** (nếu gán **Bgm Source** và **Sfx Source** thủ công thì nhớ chọn `Output` tương ứng tới nhóm `BGM` / `SFX`; nếu để trống script tự tạo 2 source con).
  - Kéo các file `.wav`/`.mp3` vào **Default Bgm Clip** và mục **Kho SFX Gameplay** (`Footstep Clips`, `Hide Enter/Exit Clip`, `Suspicious Clip`, `Alert Clip`, `Terminal Hack Clip`, `Win Clip`, `Lose Clip`).
  - Hiệu ứng bóp nghẹt âm thanh khi ẩn nấp (`AudioLowPassFilter` trên `BGM_Source`) tự động hoạt động theo `PlayerController.SetHidden()`, chỉnh độ sâu ở **Hidden Cutoff Frequency** (mặc định `550 Hz`).
- **Menu Chính (`MainMenuUI.cs` - `Assets/Scripts/UI/`):**
  - Gắn lên Canvas của Scene `MainMenu`. Kéo **Main Panel**, **Level Select Panel**, **Settings Panel** và **Level Select UI** vào các ô tương ứng.
  - Kéo 2 thanh trượt **Bgm Slider**, **Sfx Slider** (cùng Text `%` và **Mute Button Text** nếu có) vào mục **Cài đặt Âm thanh**.
  - Gắn nút `OnClick`: `CHƠI NGAY` -> `OnClickPlayNow()`, `CHỌN MÀN` -> `OnClickOpenLevelSelect()`, `CÀI ĐẶT` -> `OnClickOpenSettings()`, `THOÁT` -> `OnClickQuit()`, nút `QUAY LẠI` -> `OnClickBackToMain()`, nút Mute -> `OnClickToggleMute()`.
- **Chọn 20 Màn chia 4 Chương (`LevelSelectUI.cs` - `Assets/Scripts/UI/`):**
  - Gắn lên **Level Select Panel**.
  - **Cách 1 (Khuyên dùng - Tự sinh):** Kéo 1 Prefab Button mẫu vào **Slot Button Prefab** (bên trong Prefab có 2 `TextMeshProUGUI` cho mã màn & kỷ lục, kèm child tên `LockIcon`), rồi kéo 4 Panel Chương (`GridLayoutGroup` 5 cột) vào **Chapter Containers** (`Size = 4`) và 4 tiêu đề Chương vào **Chapter Header Texts**.
  - **Cách 2 (Kéo thủ công):** Kéo đủ 20 nút đã dựng sẵn theo thứ tự `L01`..`L20` vào **Manual Slots**.
- **HUD Trong Màn Chơi (`HUDController.cs` - `Assets/Scripts/UI/`):**
  - Gắn lên Canvas của mỗi màn chơi (`L01`–`L07`).
  - Kéo badge `"ĐANG ẨN NẤP"` vào **Hidden Badge** (và text bên trong vào **Hidden Badge Text**), kéo text tên màn vào **Level Name Text**, kéo badge thẻ đỏ (L05) vào **Keycard Badge**.
  - Kéo **Pause Title Text**, **Win Title Text**, **Lose Title Text** để tự chuẩn hóa tiếng Việt (`TẠM DỪNG`, `HOÀN THÀNH NHIỆM VỤ`, `THẤT BẠI`), và kéo `Pause Bgm Slider` / `Pause Sfx Slider` nếu có thanh chỉnh âm lượng trong menu Tạm dừng.
  - Gắn nút UI `OnClick`: `OnClickPause()`, `OnClickResume()`, `OnClickRestart()`, `OnClickNextLevel()`, `OnClickMainMenu()`, `OnClickToggleMute()`.

### 9. Cơ chế Nâng cao L08 – L15 (`KeyColor`, `HackServerTerminal`, `MultiTriggerDoor`, Biến thể Lính, Takedown & Giấu xác)
- **Thẻ từ & Cửa phân màu (`KeycardItem.cs` & `LockedDoor.cs`):**
  - Chọn **Key Color** (`Red`, `Blue`, `Gold`, `Master`) trên `KeycardItem` khớp với **Required Key Color** trên `LockedDoor` (thẻ màu nào chỉ mở cửa màu đó).
  - Nếu dùng vật phẩm thu thập cho L17/L19, kéo `MultiTriggerDoor` vào **Linked Multi Door** trên `KeycardItem`.
- **Hack Máy chủ giữ `[E]` (`HackServerTerminal.cs` - `Assets/Scripts/Interactables/`):**
  - Gắn lên máy chủ/công tắc phụ có `Collider2D` bật **Is Trigger**, chỉnh **Hack Duration** (`2` giây).
  - Kéo các cửa `MultiTriggerDoor` cần mở vào mảng **Target Doors**.
  - Kéo icon `[E]` vào **Interact Prompt**, và kéo thanh tiến trình UI vào **Progress Bar Root** + **Progress Fill Image** (`Image Type = Filled`) hoặc **Progress Slider**.
- **Cửa đa mục tiêu (`MultiTriggerDoor.cs` - `Assets/Scripts/Interactables/`):**
  - Gắn lên cửa chặn lối ra (có 1 `Collider2D` vật lý không tick `Is Trigger` để chặn đường, có thể thêm 1 `Collider2D` `Is Trigger` để hiện thông báo thiếu mục tiêu).
  - Chỉnh **Required Count** (ví dụ `2` cho L08, `3` cho L10) và kéo `TextMeshProUGUI` tiến độ vào **Progress Text**; kéo cửa Exit (nếu muốn ẩn/hiện cửa Exit khi mở khóa) vào **Exit Trigger To Enable**.
- **Biến thể Lính & Rớt thẻ (`GuardAI.cs`):**
  - Chọn **Guard Type**: `Standard` (lính thường, hạ gục được), `PairedSentry` (đi tuần theo cặp ở L12, có thể kéo đồng đội vào **Partner Guard**), hoặc `HeavyEnforcer` (đi chậm theo `Heavy Speed Multiplier`, tầm nhìn rộng hơn theo `Heavy Vision Width/Range Scale`, miễn nhiễm hoàn toàn với `[F]` ở L14).
  - Kéo Prefab thẻ từ vào **Drop Keycard Prefab** trên lính thường nếu muốn lính rớt thẻ khi bị hạ gục (L14).
- **Hạ gục `[F]` & Kéo/Giấu xác `[G]` (`PlayerController.cs` & `HidingSpot.cs`):**
  - Đứng sau lưng `Standard` / `PairedSentry` (ngoài nón tầm nhìn) và nhấn **`[F]`** để hạ gục bất tỉnh (`KnockedOut`).
  - Nhấn giữ **`[G]`** gần xác bất tỉnh để kéo đi; kéo tới vùng `HidingSpot` rồi nhả **`[G]`** (hoặc nhấn **`[E]`**) để giấu xác vào thùng/tủ (`Max Stored Bodies` mặc định `2`). Nếu để xác lộ thiên trong tầm nhìn lính khác, game sẽ báo động Thua cuộc ngay lập tức.
  - Trên `AudioManager`, kéo thêm clip hạ gục vào **Takedown Clip** (tùy chọn).