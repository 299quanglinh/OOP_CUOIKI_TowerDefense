# OOP_CUOIKI_TowerDefense — Game phòng thủ tháp

**Bài tập cuối kỳ: Lập trình hướng đối tượng — MI4090**  
Nhóm 38 | Mã lớp 174373 | Học kỳ 2026.1

Người chơi đặt tháp dọc con đường để chặn các đợt quái tiến về thành. Vàng kiếm được khi hạ quái dùng để xây, nâng cấp hoặc bán tháp. Trận đấu thắng khi vượt qua toàn bộ các đợt và thua khi máu của thành về 0. Dự án tập trung vào thiết kế và cài đặt hướng đối tượng bằng C# trong Unity.

| Thành viên | MSSV | GitHub | Phần phụ trách |
|---|---|---|---|
| Nguyễn Quang Linh | 202418933 | 299quanglinh | Phòng thủ: tháp, đạn, chiến lược chọn mục tiêu, xây/nâng cấp/bán tháp, ví vàng, bản đồ và HUD |
| Nguyễn Khắc An Phú | 202418961 | phuan-tech | Trận đấu: quái, sinh quái theo đợt, máu thành, thống kê trận, thắng/thua, tạm dừng và chơi lại |

## Trạng thái dự án

Scene chính là `Assets/Scenes/SampleScene.unity` và cũng là scene duy nhất trong cấu hình build. Scene đã nối phân hệ Phòng thủ và Trận đấu cùng giao diện HUD, có thể chơi một trận hoàn chỉnh từ đợt đầu đến khi thắng hoặc thua.

Nội dung hiện có:

- Ba loại tháp: Cung (Arrow), Pháo (Cannon) và Băng (Ice). Tháp Băng làm chậm quái trúng đạn.
- Ba chiến lược chọn mục tiêu theo mẫu Strategy: ít máu nhất, gần nhất và nhiều máu nhất. Khi bằng máu, tháp ưu tiên quái gần hơn.
- Tháp nâng cấp tối đa cấp 4. Bán tháp hoàn lại 50% tổng số vàng đã đầu tư. Ví khởi đầu với 100 vàng.
- 20 đợt quái đọc từ `Assets/StreamingAssets/waves.json`. Nếu đọc file lỗi, game dùng cấu hình mặc định.
- Đợt cao nhất từng đạt được lưu bằng `PlayerPrefs`.

Game hiện có một loại quái và một bản đồ. Chưa có menu chính, âm thanh hay chức năng lưu/tải giữa chừng một trận.

## Mở và chạy dự án

1. Cài Unity Editor **6000.6.8f1** qua Unity Hub. Phiên bản của project được ghi trong `ProjectSettings/ProjectVersion.txt`.
2. Clone repository về máy:
   ```bash
   git clone https://github.com/299quanglinh/OOP_CUOIKI_TowerDefense.git
   ```
3. Trong Unity Hub, chọn **Add project from disk**, trỏ tới thư mục gốc chứa `Assets`, `Packages` và `ProjectSettings`.
4. Mở project và chờ Unity import tài nguyên, khôi phục các package.
5. Mở `Assets/Scenes/SampleScene.unity`, kiểm tra Console rồi nhấn **Play**.

## Kiểm thử

Bộ kiểm thử đơn vị chạy ở chế độ EditMode bằng Unity Test Framework, nằm trong `Assets/Tests/EditMode`:

| File | Phân hệ | Mã kiểm thử |
|---|---|---|
| `DefenseCoreTests.cs` | Phòng thủ | UT_01 – UT_08, UT_L09 – UT_L23 |
| `BattleCoreTests.cs` | Trận đấu | UT_P01 – UT_P10 |

`TestMocks.cs` chứa các đối tượng giả dùng chung cho hai bộ test. Để chạy, mở **Window → General → Test Runner**, chọn tab **EditMode** rồi nhấn **Run All**.

## Cấu trúc thư mục

Cây dưới đây liệt kê các thư mục chính và một số file cần biết. File `.meta`, thư mục do Unity sinh ra và các file cấu hình chi tiết được lược bớt.

```text
OOP_CUOIKI_TowerDefense/
├── Assets/
│   ├── Prefabs/                  # Tháp, đạn và quái dùng lại
│   ├── Scenes/
│   │   └── SampleScene.unity     # Scene chính
│   ├── Scripts/                  # Code game, assembly TowerDefense.Runtime
│   │   ├── Contracts/            # Interface chiến đấu và registry dùng chung
│   │   ├── Core/                 # Chiến lược chọn mục tiêu, cấu hình đợt, thống kê trận
│   │   ├── Domain/               # Chia theo phân hệ
│   │   │   ├── Battle/           # Quái, sinh quái, máu thành, GameManager
│   │   │   └── Defense/          # Tháp, đạn, ô xây, BuildManager, ví vàng
│   │   └── Presentation/         # Các thành phần giao diện và hiệu ứng HUD
│   ├── Settings/                 # Cấu hình URP 2D, input và scene template
│   ├── Sprites/                  # Hình ảnh tháp, đường, môi trường và UI
│   │   ├── Environment/
│   │   ├── MapRoad/
│   │   └── UI/
│   ├── StreamingAssets/
│   │   └── waves.json            # Cấu hình 20 đợt quái
│   ├── Tests/
│   │   └── EditMode/             # Kiểm thử đơn vị
│   └── Welcome/                  # Trang chào mừng của template Unity 2D
├── Docs/                         # Tài liệu dự án
├── Packages/
│   ├── manifest.json             # Danh sách package
│   └── packages-lock.json        # Phiên bản package đã chốt
├── ProjectSettings/              # Cấu hình project Unity
│   └── ProjectVersion.txt        # Phiên bản Unity Editor
├── .gitignore
└── README.md
```

## Làm việc với repository

Giữ file `.meta` đi cùng asset khi đổi tên hoặc di chuyển để bảo toàn tham chiếu trong Unity. Các thư mục `Library`, `Temp`, `Logs`, `UserSettings` và file project do Unity hoặc IDE sinh ra (`*.csproj`, `*.sln`) được bỏ qua trong Git.

Nhánh `main` chứa bản ổn định, `develop` dùng để tích hợp. Mỗi thành viên làm việc trên nhánh `feature/<tên>-<phân hệ>` và gộp vào qua pull request. Commit theo dạng `loại(phạm vi): mô tả`, ví dụ `feat(defense): ...`, `test(battle): ...`.
