# SpendWise
### I. Giới thiệu
- SpendWise là ứng dụng hỗ trợ quản lý chi tiêu cá nhân, được xây dựng bằng **.NET MAUI Blazor Hybrid**, có thể cài đặt và chạy trên trên Windows và Android. Người dùng có thể ghi chép thu chi, phân loại giao dịch, đặt ngân sách tháng và xem báo cáo bằng biểu đồ.
- Ứng dụng hoạt động ngoại tuyến, không cần tài khoản. Dữ liệu được lưu trên chính thiết bị.

### II. Tech Stack
|Thành phần|Công nghệ sử dụng|
|:---|:---|
|Nền tảng|.NET 10 (LTS), .NET MAUI Blazor Hybrid|
|Giao diện|Razor Components, HTML/CSS|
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

### V. Cơ cấu thư mục

### VI. Thiết kế CSDL
```mermaid
erDiagram
    Categories ||--|{ Transactions : "phân loại"
    Categories o|--|{ Budgets : "có hạn mức"

    Categories {
        int Id PK
        string Name
        string Type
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
| `Type` | INTEGER | NOT NULL | 0 = Income, 1 = Expense |
 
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
| `Month` | INTEGER | NOT NULL, 1–12 | Tháng áp dụng |
| `Year` | INTEGER | NOT NULL | Năm áp dụng |
| `Amount` | INTEGER | NOT NULL, > 0 | Hạn mức |

### VII. Yêu cầu

### VIII. Hướng dẫn cài đặt
1. Cài đặt qua Repo

2. Cài đặt qua file cài đặt
