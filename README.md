# OOP_CUOIKI_TowerDefense — Game phòng thủ tháp

![Unity](https://img.shields.io/badge/Unity-6000.6.8f1-black?logo=unity)
![C#](https://img.shields.io/badge/Language-C%23-512BD4)
![Architecture](https://img.shields.io/badge/Architecture-Layered-blue)
![Unit Tests](https://img.shields.io/badge/Unit%20Tests-42-blue)

**Bài tập cuối kỳ: Lập trình hướng đối tượng — MI4090**

| Thông tin | Chi tiết |
|---|---|
| Học phần | Lập trình hướng đối tượng |
| Mã học phần | MI4090 |
| Mã lớp | 174373 |
| Nhóm | 38 |
| Học kỳ | 2026.1 |
| Ngôn ngữ | C# |
| Game Engine | Unity |

## 1. Giới thiệu

Tower Defense là trò chơi phòng thủ tháp 2D, trong đó người chơi xây dựng và nâng cấp các tháp phòng thủ dọc đường di chuyển của quái vật nhằm bảo vệ căn cứ.

Người chơi nhận vàng khi tiêu diệt quái và sử dụng vàng để xây dựng, nâng cấp tháp. Trận đấu kết thúc với chiến thắng khi vượt qua toàn bộ các đợt quái hoặc thất bại khi máu của căn cứ giảm về 0.

Dự án tập trung vào việc vận dụng lập trình hướng đối tượng (OOP), các nguyên lý SOLID, Design Pattern và kiểm thử đơn vị để xây dựng một hệ thống có khả năng bảo trì, kiểm thử và mở rộng.

## 2. Thành viên và phân công

| Thành viên | MSSV | GitHub | Phân hệ phụ trách |
|---|---|---|---|
| Nguyễn Quang Linh | 202418933 | [299quanglinh](https://github.com/299quanglinh) | Defense |
| Nguyễn Khắc An Phú | 202418961 | [phuan-tech](https://github.com/phuan-tech) | Battle |

### Nguyễn Quang Linh — Defense

- Hệ thống tháp phòng thủ và đạn.
- Chiến lược lựa chọn mục tiêu.
- Xây dựng, nâng cấp và bán tháp.
- Quản lý vàng và giao dịch.
- Bản đồ, ô xây dựng và giao diện phòng thủ.
- Kiểm thử đơn vị phân hệ Defense.

### Nguyễn Khắc An Phú — Battle

- Hệ thống quái vật và di chuyển.
- Sinh quái theo từng đợt.
- Quản lý máu căn cứ.
- Thống kê trận đấu.
- Quản lý trạng thái thắng, thua, tạm dừng và chơi lại.
- Kiểm thử đơn vị phân hệ Battle.

## 3. Tính năng hiện có

### 3.1. Hệ thống phòng thủ (Defense)

| Loại tháp | Đặc điểm |
|---|---|
| Arrow Tower — Tháp Cung | Gây sát thương lên một mục tiêu. |
| Cannon Tower — Tháp Pháo | Gây sát thương diện rộng trong bán kính vụ nổ. |
| Ice Tower — Tháp Băng | Gây sát thương kết hợp hiệu ứng làm chậm quái. |

Các chức năng:

- Xây dựng tháp tại những vị trí được quy định trên bản đồ.
- Nâng cấp tháp tối đa đến cấp 4.
- Bán tháp và nhận lại một phần chi phí đã đầu tư.
- Tự động tìm kiếm và tấn công mục tiêu trong phạm vi hoạt động.
- Ưu tiên quái có lượng máu thấp nhất. Nếu các mục tiêu có cùng lượng máu, ưu tiên quái gần tháp hơn.

Kiến trúc lựa chọn mục tiêu được triển khai theo Strategy Pattern, hỗ trợ ba thuật toán:

- LowestHealthStrategy: Ưu tiên quái ít máu nhất.
- NearestStrategy: Ưu tiên quái gần nhất.
- HighestHealthStrategy: Ưu tiên quái nhiều máu nhất.

Phiên bản hiện tại mặc định sử dụng LowestHealthStrategy. Hai chiến lược còn lại được triển khai trong mã nguồn nhằm hỗ trợ khả năng mở rộng.

### 3.2. Hệ thống kinh tế (Economy)

- Người chơi khởi đầu với 100 vàng.
- Nhận vàng thưởng khi tiêu diệt quái.
- Sử dụng vàng để xây dựng và nâng cấp tháp.
- Hoàn lại 50% tổng số vàng đã đầu tư khi bán tháp.
- Kiểm tra số dư trước khi thực hiện giao dịch.
- Ngăn chặn các thao tác xây dựng, nâng cấp và bán tháp không hợp lệ.
- Tự động cập nhật số dư vàng trên giao diện thông qua sự kiện.

### 3.3. Hệ thống chiến đấu (Battle)

- Quái vật di chuyển theo tuyến đường định trước về phía căn cứ.
- Quản lý máu, sát thương và trạng thái sống của quái.
- Tổ chức trận đấu thành 20 đợt quái (Wave).
- Đọc cấu hình đợt quái từ `Assets/StreamingAssets/waves.json`.
- Sử dụng cấu hình mặc định nếu không thể đọc dữ liệu hợp lệ.
- Quản lý thời gian chờ giữa các đợt.
- Theo dõi số lượng quái còn sống.
- Đếm ngược 5 giây trước mỗi đợt; người chơi có thể bấm «Ra quái ngay» để bỏ qua đếm ngược hoặc «Gọi đợt tiếp» sau khi dọn sạch một đợt.
- Xác định điều kiện chiến thắng và thất bại.
- Màn hình chờ với hai nút Bắt đầu / Thoát; hỗ trợ tạm dừng và chơi lại trận đấu (chơi lại sẽ tự vào trận mới).

### 3.4. Giao diện và thống kê

- Hiển thị số vàng hiện tại.
- Hiển thị máu căn cứ bằng chữ và thanh máu đổi màu theo lượng máu còn lại (xanh > 50%, vàng 25–50%, đỏ < 25%).
- Hiển thị thông tin đợt quái và thời gian đếm ngược.
- Giao diện xây dựng, nâng cấp và bán tháp.
- Giao diện tạm dừng, chiến thắng và thất bại.
- Thống kê cuối trận: đợt cao nhất, số quái đã tiêu diệt, tổng vàng kiếm được và máu căn cứ còn lại.
- Lưu đợt quái cao nhất từng đạt được (kỷ lục) bằng `PlayerPrefs`; kỷ lục hiển thị ở màn hình chờ và trên bảng kết thúc trận (kèm thông báo khi lập kỷ lục mới).

## 4. Kiến trúc phần mềm

Dự án tổ chức mã nguồn theo hướng kiến trúc phân tầng (Layered Architecture), kết hợp phân chia nghiệp vụ thành hai phân hệ chính: Defense và Battle.

| Tầng | Trách nhiệm |
|---|---|
| Presentation | Xử lý giao diện, tương tác người chơi và hiển thị trạng thái game. |
| Domain | Triển khai các nghiệp vụ phòng thủ và chiến đấu. |
| Core | Cung cấp thuật toán lựa chọn mục tiêu, cấu hình đợt quái và thống kê. |
| Contracts | Định nghĩa interface và cơ chế giao tiếp dùng chung giữa các phân hệ. |

Hai phân hệ Defense và Battle giao tiếp thông qua các interface và sự kiện dùng chung tại Contracts, hạn chế sự phụ thuộc trực tiếp vào các lớp triển khai cụ thể.

Các thành phần quan trọng:

| Thành phần | Vai trò |
|---|---|
| `IDamageable` | Định nghĩa hợp đồng của đối tượng có thể nhận sát thương. |
| `ISlowable` | Định nghĩa khả năng tiếp nhận hiệu ứng làm chậm. |
| `ITargetingStrategy` | Định nghĩa hợp đồng cho thuật toán lựa chọn mục tiêu. |
| `CombatRegistry` | Quản lý danh sách quái và cung cấp cơ chế truyền sự kiện giữa các phân hệ. |

## 5. Lập trình hướng đối tượng (OOP)

Dự án vận dụng bốn tính chất cơ bản của lập trình hướng đối tượng:

| Tính chất | Ứng dụng trong dự án |
|---|---|
| Encapsulation — Đóng gói | Bảo vệ trạng thái nội bộ của Wallet, Tower và CombatRegistry thông qua các trường dữ liệu private và phương thức truy cập. |
| Abstraction — Trừu tượng hóa | Sử dụng các interface IDamageable, ISlowable, ITargetingStrategy và lớp trừu tượng Projectile. |
| Inheritance — Kế thừa | Các lớp ArrowProjectile, CannonProjectile và IceProjectile kế thừa Projectile. |
| Polymorphism — Đa hình | Thực thi các thuật toán SelectTarget và hành vi OnHitTarget khác nhau thông qua kiểu dữ liệu trừu tượng. |

## 6. Design Pattern

Dự án sử dụng bốn Design Pattern kinh điển thuộc GoF và hai pattern bổ trợ.

### 6.1. Các Design Pattern chính

| Design Pattern | Phân loại | Thành phần triển khai | Mục đích |
|---|---|---|---|
| Singleton | Creational | Wallet, BuildManager, GameManager, EnemySpawner | Quản lý instance dùng chung của các hệ thống. |
| Observer | Behavioral | CombatRegistry, BaseHealth, EnemySpawner, GameManager, Wallet (Subject); BattleStatisticsObserver, WalletUI, BaseHealthUI, WaveUI, GameStateUI (Observer) | Thông báo sự kiện và đồng bộ trạng thái giữa các đối tượng. |
| Strategy | Behavioral | Tower, ITargetingStrategy, TargetingStrategies | Đóng gói và hoán đổi thuật toán lựa chọn mục tiêu. |
| Template Method | Behavioral | Projectile, ArrowProjectile, CannonProjectile, IceProjectile | Tái sử dụng quy trình di chuyển và va chạm của đạn, đồng thời cho phép triển khai hiệu ứng riêng. |

### 6.2. Các Pattern bổ trợ

| Design Pattern | Thành phần triển khai | Mục đích |
|---|---|---|
| Registry | CombatRegistry | Quản lý tập trung danh sách quái đang sống. |
| Event Bus | CombatRegistry | Truyền sự kiện giữa hai phân hệ Defense và Battle, giảm sự phụ thuộc trực tiếp. |

Ngoài ra, dự án vận dụng một số kỹ thuật thiết kế bổ trợ như Static Factory Method trong WaveConfig và giao diện nghiệp vụ mang đặc điểm Facade trong BuildManager.

## 7. Nguyên lý SOLID

Thiết kế mã nguồn được định hướng theo các nguyên lý SOLID:

| Nguyên lý | Biểu hiện trong dự án |
|---|---|
| SRP — Single Responsibility Principle | Phân chia trách nhiệm quản lý vàng, sinh quái, lựa chọn mục tiêu, xử lý đạn và giao diện thành các class riêng biệt. |
| OCP — Open/Closed Principle | Cho phép bổ sung thuật toán lựa chọn mục tiêu hoặc loại đạn mới mà không cần sửa đổi bộ khung xử lý hiện có. |
| LSP — Liskov Substitution Principle | Các lớp đạn và chiến lược lựa chọn mục tiêu được thiết kế để có thể sử dụng thông qua kiểu dữ liệu cơ sở tương ứng. |
| ISP — Interface Segregation Principle | Tách riêng các interface IDamageable, ISlowable và ITargetingStrategy theo từng nhóm chức năng. |
| DIP — Dependency Inversion Principle | Các thành phần chiến đấu sử dụng interface chung thay vì phụ thuộc hoàn toàn vào các class cụ thể. |

## 8. Kiểm thử đơn vị (Unit Testing)

Dự án sử dụng NUnit và Unity Test Framework để kiểm thử các nghiệp vụ trong chế độ EditMode.

### 8.1. Thống kê kiểm thử

| File kiểm thử | Phân hệ | Số Test Case |
|---|---|---:|
| `DefenseCoreTests.cs` | Defense | 23 |
| `BattleCoreTests.cs` | Battle | 19 |
| **Tổng cộng** | | **42** |

### 8.2. Phạm vi kiểm thử

**Defense:**

- Thuật toán lựa chọn mục tiêu.
- Kiểm tra phạm vi tấn công.
- Xử lý mục tiêu không hợp lệ.
- Quản lý danh sách quái.
- Quản lý vàng và sự kiện thay đổi số dư.
- Xây dựng, nâng cấp và bán tháp.
- Kiểm tra giao dịch không hợp lệ.
- Kiểm soát trạng thái khóa thao tác.

**Battle:**

- Khởi tạo cấu hình đợt quái.
- Thống kê trận đấu.
- Đăng ký và gỡ đăng ký quái.
- Kiểm tra điều kiện sinh quái.
- Quản lý trạng thái của EnemySpawner.
- Xử lý sát thương lên căn cứ.
- Xử lý sự kiện căn cứ bị phá hủy.
- Kiểm soát việc phát thưởng khi tiêu diệt quái.
- Thống kê máu căn cứ còn lại.
- Gọi đợt tiếp và bỏ qua đếm ngược.
- Trạng thái của GameManager: màn hình chờ, bắt đầu trận, tạm dừng và tự vào trận sau khi chơi lại.

File `TestMocks.cs` cung cấp các đối tượng giả phục vụ kiểm thử độc lập với những thành phần cụ thể của game.

Bộ kiểm thử sử dụng các kỹ thuật như:

- Mock Object.
- Parameterized Testing.
- NUnit Assertions.
- SetUp và TearDown.
- Reflection.

### 8.3. Hướng dẫn chạy kiểm thử

1. Mở project trong Unity Editor.
2. Chọn **Window → General → Test Runner**.
3. Chọn tab **EditMode**.
4. Nhấn **Run All** để thực thi toàn bộ bộ kiểm thử.
5. Kiểm tra kết quả Passed hoặc Failed của từng Test Case.

## 9. Cấu trúc thư mục

```text
OOP_CUOIKI_TowerDefense/
├── Assets/
│   ├── Prefabs/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Scripts/
│   │   ├── Contracts/
│   │   │   ├── CombatInterfaces.cs
│   │   │   └── CombatRegistry.cs
│   │   ├── Core/
│   │   │   ├── TargetingStrategies.cs
│   │   │   ├── WaveConfig.cs
│   │   │   └── BattleStatisticsObserver.cs
│   │   ├── Domain/
│   │   │   ├── Battle/
│   │   │   │   ├── BaseHealth.cs
│   │   │   │   ├── EnemyHealth.cs
│   │   │   │   ├── EnemyMovement.cs
│   │   │   │   ├── EnemySpawner.cs
│   │   │   │   └── GameManager.cs
│   │   │   └── Defense/
│   │   │       ├── Tower.cs
│   │   │       ├── Projectile.cs
│   │   │       ├── ArrowProjectile.cs
│   │   │       ├── CannonProjectile.cs
│   │   │       ├── IceProjectile.cs
│   │   │       ├── BuildManager.cs
│   │   │       ├── BuildNode.cs
│   │   │       └── Wallet.cs
│   │   └── Presentation/
│   ├── Settings/
│   ├── Sprites/
│   ├── StreamingAssets/
│   │   └── waves.json
│   ├── Tests/
│   │   └── EditMode/
│   │       ├── DefenseCoreTests.cs
│   │       ├── BattleCoreTests.cs
│   │       └── TestMocks.cs
│   └── Welcome/
├── Docs/
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/
│   └── ProjectVersion.txt
├── .gitignore
└── README.md
```

Các file `.meta`, thư mục tài nguyên chi tiết, assembly definition và file cấu hình Unity được lược bỏ khỏi sơ đồ để tập trung vào cấu trúc mã nguồn chính.

## 10. Hướng dẫn cài đặt và chạy dự án

### Yêu cầu môi trường

- Unity Hub.
- Unity Editor phiên bản **6000.6.8f1**.
- Git.
- IDE hỗ trợ C#, chẳng hạn Visual Studio hoặc Visual Studio Code.

Phiên bản Unity chính thức của project được ghi trong `ProjectSettings/ProjectVersion.txt`.

### Cài đặt

**Bước 1.** Clone repository:

```bash
git clone https://github.com/299quanglinh/OOP_CUOIKI_TowerDefense.git
```

**Bước 2.** Mở Unity Hub, chọn **Add project from disk**.

**Bước 3.** Chọn thư mục gốc của dự án chứa `Assets`, `Packages` và `ProjectSettings`.

**Bước 4.** Mở project và chờ Unity import tài nguyên, khôi phục các package cần thiết.

**Bước 5.** Mở scene chính:

```text
Assets/Scenes/SampleScene.unity
```

**Bước 6.** Kiểm tra Console và nhấn **Play** để bắt đầu trò chơi.

## 11. Quy trình quản lý mã nguồn

Dự án sử dụng Git và GitHub để quản lý phiên bản và phối hợp phát triển.

| Nhánh | Mục đích |
|---|---|
| `main` | Lưu trữ phiên bản ổn định. |
| `develop` | Tích hợp và phát triển hệ thống. |
| `feature/*` | Phát triển chức năng theo từng phân hệ. |
| `integration/defense-battle` | Tích hợp và kiểm thử hai phân hệ Defense và Battle. |

Các thay đổi được tích hợp thông qua Pull Request.

Quy ước đặt tên commit:

```text
feat(scope): mô tả chức năng mới
fix(scope): mô tả lỗi được sửa
refactor(scope): mô tả thay đổi cấu trúc
test(scope): mô tả nội dung kiểm thử
docs(scope): cập nhật tài liệu
```

Ví dụ:

```text
feat(defense): implement tower upgrade system
feat(battle): implement enemy wave spawning
test(defense): add wallet and tower economy tests
docs(readme): update project architecture
```

Khi làm việc với Unity, cần giữ các file `.meta` đi cùng asset để bảo toàn tham chiếu. Không đưa các thư mục cache và file được Unity hoặc IDE tự động sinh ra vào repository.

## 12. Trạng thái và giới hạn hiện tại

Scene chính `SampleScene.unity` đã tích hợp hai phân hệ Defense và Battle cùng hệ thống HUD, hỗ trợ một trận đấu hoàn chỉnh từ đợt đầu tiên đến khi chiến thắng hoặc thất bại.

Phạm vi hiện tại:

- 3 loại tháp phòng thủ.
- 1 loại quái vật.
- 1 bản đồ.
- 20 đợt quái.
- 42 Unit Test Case.

Các chức năng chưa được triển khai:

- Menu chính.
- Hệ thống âm thanh.
- Lưu và tải trạng thái giữa trận đấu.
- Nhiều bản đồ và nhiều loại quái vật.
- Giao diện thay đổi chiến lược lựa chọn mục tiêu.

## 13. Hướng phát triển

- Bổ sung các loại quái vật và bản đồ mới.
- Mở rộng hệ thống tháp và hiệu ứng chiến đấu.
- Cho phép người chơi thay đổi chiến lược lựa chọn mục tiêu.
- Bổ sung menu chính và âm thanh.
- Áp dụng Object Pooling để tối ưu việc khởi tạo và hủy quái, đạn.
- Mở rộng phạm vi Unit Test và PlayMode Test.
- Tiếp tục cải thiện kiến trúc và giảm sự phụ thuộc giữa các thành phần.

---

**Nhóm 38 — Lập trình hướng đối tượng MI4090 — Học kỳ 2026.1**

Dự án được xây dựng nhằm phục vụ mục đích học tập và thực hành thiết kế phần mềm hướng đối tượng bằng C# và Unity.
