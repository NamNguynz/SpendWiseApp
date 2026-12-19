# SpendWise
### I. Giới thiệu
- SpendWise là ứng dụng hỗ trợ quản lý chi tiêu cá nhân, được xây dựng bằng **.NET MAUI Blazor Hybrid**, có thể cài đặt và chạy trên trên Windows và Android. Người dùng có thể ghi chép thu chi, phân loại giao dịch, đặt ngân sách tháng và xem báo cáo bằng biểu đồ.
- Ứng dụng hoạt động ngoại tuyến, không cần tài khoản. Dữ liệu được lưu trên chính thiết bị.

### II. Tech Stack
|Thành phần|Công nghệ sử dụng|
|:---|:---|
|Nền tảng|.NET 10 (LTS), .NET MAUI Blazor Hybrid|
|Giao diện|Razor Components, HTML/CSS, TailwindCSS|
|ORM|Entity Framework Core (Microsoft.EntityFrameworkCore.Sqlite)|
|CSDL|SQLite|

### III. Tính năng
1. Tổng quan
- Số dư hiện tại, tổng thu và tổng chi trong tháng.
- Danh sách giao dịch gần đây.
 
2. Giao dịch
- Thêm, xem, sửa, xóa giao dịch thu và chi.
- Tìm theo tên; lọc theo loại, danh mục và khoảng thời gian.
 
3. Danh mục
- Thêm, sửa, xóa danh mục thu và chi.
- Không xóa được danh mục đang có giao dịch hoặc ngân sách.
 
4. Ngân sách
- Đặt hạn mức hàng tháng cho từng danh mục chi.
- Hiển thị số tiền đã chi và tỷ lệ sử dụng.
 
 5. Thống kê
- Cơ cấu chi tiêu theo danh mục.
- Xu hướng thu chi theo tháng.

### IV. Kiến trúc hệ thống
- Mô hình: Đây là ứng dụng quản lý chi tiêu đa nền tảng được xây dựng bằng .NET MAUI Blazor Hybrid, sử dụng Blazor cho giao diện, C# cho xử lý nghiệp vụ, và SQLite để lưu dữ liệu offline trên thiết bị.

### V. Cơ cấu thư mục
```
SpendWiseApp/
├── App.xaml(.cs)
├── MainPage.xaml(.cs)
├── MauiProgram.cs
├── SpendWiseApp.csproj
│
├── Components/                 # Toàn bộ UI Blazor
│   ├── _Imports.razor 
│   ├── Routes.razor
│   ├── Layout/                  # MainLayout, Icon
│   ├── Pages/                   # Trang nghiệp vụ
│   └── Shared/                  # Hỗ trợ hiện thị khác
│
├── Data/
│   ├── AppDBContext.cs
│   ├── AppDBContextFactory.cs
│   └── Migrations/
│
├── Models/Entities/
│
├── Services/                     # Dịch vụ hệ thống
│
├── Shared/
│   └── IconCatalog.cs            # Hỗ trợ truy cập Icon
│
├── Platforms/                    # Code native từng nền tảng 
├── Resources/
├── Properties/launchSettings.json
│
└── wwwroot/                      # Tài nguyên web tĩnh
    ├── index.html                # Host page
    ├── main.css                  # Source Tailwind v4
    ├── tailwind.css              # Output đã biên dịch
    ├── app.css                   # CSS mặc định Blazor
    └── icons/                    # 43 SVG Lucide
```

### VI. Thiết kế CSDL
```mermaid

erDiagram
    Categories ||--|{ Transactions : "phân loại"
    Categories o|--|{ Budgets : "có hạn mức"

    Categories {
        int Id PK
        string Name
        string Type
        string Icon
    }

    Transactions {
        int Id PK
        int CategoryId FK
        string Title
        long Amount
        datetime Date
        string Description
    }

    Budgets {
        int Id PK
        int CategoryId FK
        string Title
        long Amount
        int Month
        int Year
    }
```

1. Categories

| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã danh mục |
| `Name` | TEXT(100) | NOT NULL | Tên danh mục |
| `Type` | INTEGER | NOT NULL | CHECK IN Income, Expense |
| `Icon` | TEXT(50)| NOT NULL | Tên Icon biểu diễn |
 
2. Transactions
 
| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã giao dịch |
| `CategoryId` | INTEGER | FK → `Categories.Id`, NOT NULL, ON DELETE RESTRICT | Danh mục |
| `Title` | TEXT(100) | NOT NULL | Tên giao dịch |
| `Amount` | INTEGER | NOT NULL, > 0 | Số tiền (thu hay chi theo danh mục) |
| `Date` | TEXT | NOT NULL | Ngày phát sinh |
| `Description` | TEXT(500) | NULL | Mô tả |

3. Budgets
 
| Cột | Kiểu | Ràng buộc | Mô tả |
|:---|:---|:---|:---|
| `Id` | INTEGER | PK, AUTOINCREMENT | Mã ngân sách |
| `CategoryId` | INTEGER | FK → `Categories.Id`, NULLABLE, ON DELETE RESTRICT | Danh mục |
| `Title` | TEXT(100) | NOT NULL | Danh mục |
| `Month` | INTEGER | NOT NULL, 1–12 | Tháng áp dụng |
| `Year` | INTEGER | NOT NULL | Năm áp dụng |
| `Amount` | INTEGER | NOT NULL, > 0 | Hạn mức |

### VII. Yêu cầu
1. End User
- Android 7.0 Nougat trở lên
- Windows 10 bản 1809 (10.0.17763) trở lên hoặc Windows 11, x64

2. Bản build
- .NET 10 SDK
- MAUI workloads: maui-android (kèm Android SDK + JDK 21) và maui-windows
- Windows 10/11
- Node.js + npm
- Tailwindcss
- Visual Studio 2024 hoặc 2026

### VIII. Hướng dẫn cài đặt
1. Cài đặt qua Repo
- Clone Repo về máy:
```
git clone https://github.com/NamNguynz/SpendWiseApp.git
```
- Gỡ remote:
```
cd SpendWiseApp
git remote remove origin
```
- Biên dịch lại Tailwindcss mỗi khi có thay đổi:
```
npx @tailwindcss/cli -i ./wwwroot/main.css -o ./wwwroot/tailwind.css
```
- Xuất file .apk:
```
dotnet publish -f net10.0-android -c Release -p:AndroidPackageFormat=apk
```
- Xuất file .msix:
    - Cài đặt certificate trong Platforms/Windows/Package.appxmanifest
    - Xuất file .msix kèm với certificate vừa cài đặt:
```
Export-Certificate -Cert Cert:\CurrentUser\My\33C8D61A402342C451F560BB7786138E6E21306D -FilePath SpendWise.cer

dotnet publish SpendWiseApp/SpendWiseApp.csproj -f net10.0-windows10.0.19041.0 -c Release `
  -p:WindowsPackageType=MSIX -p:GenerateAppxPackageOnBuild=true
```
2. Cài đặt qua file cài đặt
- Android:
    - Bật quyền `Cài đặt các ứng dụng không xác định`.
    - Tải file .apk trong mục release về và tiến hành cài đặt.
- Windows:
    - Tải file .cer trong mục release về thiết bị.
    - Mở file .cer $\rightarrow$ Install Certificate $\rightarrow$ Store Location: Local Machine $\rightarrow$ Place a the certificate in the following store: Trusted People.
    - Tải file .msix trong mục release về và tiến hành cài đặt