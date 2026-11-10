# 🌌 Multiverse Drifter

<p align="center">
  <b>Top-Down Action Roguelike / Shooter Game được phát triển trên nền tảng Unity</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity-6000.3.14f1%20(Unity%206)-blue.svg?logo=unity" alt="Unity Version" />
  <img src="https://img.shields.io/badge/Render%20Pipeline-URP%202D-green.svg" alt="Render Pipeline" />
  <img src="https://img.shields.io/badge/Platform-PC%20Windows-lightgrey.svg" alt="Platform" />
  <img src="https://img.shields.io/badge/License-MIT-orange.svg" alt="License" />
</p>

---

## 📖 1. Giới thiệu tổng quan (Overview)

**Multiverse Drifter** là một tựa game 2D Top-Down Action Roguelike/Shooter, nơi người chơi vào vai một nhà du hành không gian vượt qua các vũ trụ song song đầy cạm bẫy và quái vật. Mục tiêu là sinh tồn, đánh bại thủ lĩnh ở mỗi chiều không gian và kích hoạt các Cổng Dịch Chuyển (Multiverse Portal) để du hành tới các thế giới tiếp theo.

---

## 🎮 2. Các tính năng & Cơ chế đã hoàn thiện (Features)

### 🧑‍🚀 Nhân vật chính (Player Controller & Mechanics)
- **Hệ thống di chuyển 2D mượt mà:** Tích hợp Unity New Input System, tự động xoay lật sprite (FlipX) theo hướng ngắm và di chuyển.
- **Cơ chế Lướt né đòn (Dash):**
  - Lướt nhanh với thời gian bất tử (I-frames) tránh đòn sát thương.
  - Tích hợp nâng cấp **Double Dash** (cho phép lướt 2 lần liên tục).
- **Hệ thống Giáp bảo hộ (Shield Item):** Khi nhặt khiên, player có một lớp bảo vệ chống đòn đánh chí mạng từ Boss và quái vật.
- **Hiệu ứng sát thương chân thực:** Đổi màu đỏ khi trúng đòn (Damage Flash), cơ chế đẩy lùi (Knockback), và âm thanh tiếng bước chân linh hoạt theo nhịp chạy.

### 🔫 Vũ khí & Cơ chế chiến đấu (Combat & Shooting)
- **Súng xoay 360 độ theo chuột:** Nòng súng bám sát con trỏ chuột, xử lý góc lật trên/dưới chính xác.
- **Quản lý đạn dược (Ammo & Reload):**
  - Giới hạn băng đạn, nạp đạn thủ công (`R`) hoặc tự động khi hết đạn.
  - Hiển thị HUD số lượng đạn trực quan qua TextMeshPro.
- **Nâng cấp đạn chùm (Spread Shot):** Bắn cùng lúc 3 viên đạn dạng tỏa quạt (Spread Gun) giúp dọn quái diện rộng.

### 👾 Trí tuệ nhân tạo & Quái vật (Enemy & Boss AI)
- **Điều hướng thông minh với A\* Pathfinding Project:** Quái vật tự động tìm đường né tránh chướng ngại vật trong mê cung để truy đuổi người chơi.
- **Hệ sinh thái quái đa dạng:**
  - **Quái cận chiến (Basic / Advanced Melee):** Lao vào tấn công trực diện.
  - **Quái tầm xa (Ranged / ZombieGun):** Tự giữ khoảng cách và bắn đạn về phía người chơi.
  - **Quái nổ tự sát (Explosion Enemy):** Tiếp cận và kích hoạt vụ nổ AOE gây sát thương diện rộng.
  - **Cây độc (Toxic Plant):** Bắn độc tầm xa gây hiệu ứng trúng độc và làm mờ màn hình (Poison Overlay Effect).
- **Hệ thống Boss chuyên sâu (Đa vũ trụ):**
  - **Glurch Slime Boss:** Dậm nhảy AOE làm rung chấn phòng, trạng thái Cuồng nộ (Enrage Mode) khi còn dưới 30% máu, phân tách và triệu hồi Mini Slime.
  - **Dracula / Vampire Boss:** Tốc biến lướt chém cực nhanh, bắn chùm đạn máu 8 hướng (Blood Projectiles), triệu hồi bầy dơi đệ tử.
  - **Axe Boss (Minotaur):** Đòn chém rìu uy lực phá vỡ giáp của player; Phase 2 sở hữu kỹ năng dịch chuyển tức thời (Teleport).
  - Có thanh máu Boss riêng biệt, nhạc giao tranh riêng và hiệu ứng mở Cổng Đa Vũ Trụ sau khi diệt xong.

### 🏰 Cơ chế Phòng & Màn chơi (Dungeon & Level Mechanics)
- **Hệ thống đa Map (Multi-Verse Maps):** Gồm màn Intro, UI Menu, và 4 Maps khác nhau (Map 1 -> Map 4).
- **Cơ chế Khóa phòng (Room Locker & Spawner):** Cửa phòng tự đóng sập khi Player bước vào; quái xuất hiện theo làn sóng (Wave), tiêu diệt hết quái cửa mới tự mở lại.
- **Phòng Boss & Cutscene:** Cố định camera vào đấu trường Boss (BossRoomCameraFix), kết hợp Timeline chạy phân cảnh giới thiệu Boss.
- **Cổng dịch chuyển đa vũ trụ (Teleport Portal):** Được kích hoạt sau khi hạ Boss để qua chiều không gian mới.
- **Bẫy & Sự kiện QTE (Quick-Time Event):**
  - Bẫy độc làm chậm tốc độ và giảm tầm nhìn.
  - Cơ chế **QTE Click Mashing:** Khi rơi vào bẫy hiểm, người chơi phải liên tục spam chuột trái để làm đầy thanh năng lượng trước khi hết giờ.

### 🎁 Vật phẩm & Rơi đồ (Loot & Items)
- **Loot Table:** Quái vật chết có tỷ lệ rơi các vật phẩm hỗ trợ.
- **Vật phẩm nhặt:** Hồi máu (Health Collectible), Nâng cấp đạn chùm (Spread Ammo), Nhặt Giáp ảo (Shield), Kỹ năng lướt đôi (Double Dash).

### ⚡ Tối ưu hiệu năng & Hệ thống cốt lõi (Performance & Architecture)
- **Object Pooling System (`ObjectPooler.cs`):** Tái sử dụng đối tượng cho toàn bộ đạn bắn, mảnh vỡ và hiệu ứng nổ; hạn chế tối đa việc `Instantiate/Destroy` liên tục gây drop FPS và rác bộ nhớ (GC Alloc).
- **Audio Manager hoàn chỉnh:** Quản lý SFX (bắn, nạp đạn, lướt, trúng đòn, bước chân) và BGM động (chuyển nhạc mượt mà giữa trạng thái bình thường và đánh Boss).
- **Cinemachine 2D:** Camera bám sát chuyển động mượt mà, hỗ trợ rung lắc (Shake) khi nhận sát thương hoặc nổ.

---

## ⌨️ 3. Phím điều khiển (Controls)

| Thao tác | Phím / Chuột |
| :--- | :--- |
| **Di chuyển** | `W`, `A`, `S`, `D` hoặc các phím mũi tên |
| **Ngắm bắn** | Di chuyển chuột |
| **Bắn súng** | `Chuột trái (Left Mouse)` |
| **Lướt né đòn (Dash)** | `Phím Space` |
| **Nạp đạn (Reload)** | `Phím R` |
| **Giải cứu bẫy (QTE)** | `Nhấp liên tục Chuột trái` |

---

## 🛠️ 4. Công nghệ & Thư viện sử dụng (Tech Stack)

- **Engine:** Unity 6 (`6000.3.14f1`)
- **Render Pipeline:** Universal Render Pipeline (URP 2D)
- **Pathfinding:** [A* Pathfinding Project](https://arongranberg.com/astar/)
- **Camera:** Unity Cinemachine 3.x
- **Input:** Unity New Input System
- **UI:** TextMeshPro & Unity UGUI
- **Ngôn ngữ:** C# (.NET)

---

## 🚀 5. Hướng dẫn cài đặt & Khởi chạy (Getting Started)

1. **Clone repository:**
   ```bash
   git clone https://github.com/<your-username>/MultiverseDrifter.git
   ```
2. **Mở dự án:**
   - Cài đặt **Unity Hub**.
   - Thêm dự án và chọn phiên bản **Unity 6 (6000.3.14f1)** hoặc tương thích.
3. **Chạy game:**
   - Trong cửa sổ `Project`, điều hướng đến thư mục `Assets/Scenes/`.
   - Mở scene `StartGameUI.unity` hoặc `Intro.unity` và nhấn nút **Play**.
