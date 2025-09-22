- Các chạy dự án với IDE Visual Studio Code
- Backend
+ Ở phần Backend, nếu muốn chạy hãy vào ~/Authentication/Server/Authentication/API/appsettings.Development.json và thay đổi ConnectionString SqlServer
+ Trỏ terminal tới ~/Authentication/Server/Authentication
+ Sau đó chạy lệnh: dotnet run --project ./API
+ Link Swagger: http://localhost:5180/swagger/index.html
- Ở Frontend
+ Trỏ terminal tới ~/Authentication/Client/Authentication
+ Chạy lệnh để cài đặt thư viện: npm i
+ Sau đó chạy lệnh để chạy: npm run dev
