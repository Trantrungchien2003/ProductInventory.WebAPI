using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProductInventory.Domain.Entities;
using ProductInventory.Infrastructure.Persistence;
using ProductInventory.Infrastructure.Repositories;
using Xunit;

namespace ProductInventory.Tests.Infrastructure
{
    public class ProductRepositoryNegativeTests
    {
        // KỸ THUẬT 1: Dùng SQLite In-Memory để test Ràng buộc (Unique SKU)
        private AppDbContext GetSqliteDbContext()
        {
            // Tạo kết nối SQLite trên RAM
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new AppDbContext(options);

            // Ép EF tạo bảng thật trên SQLite (Lúc này các ràng buộc Unique sẽ có hiệu lực)
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task AddAsync_KhiTrungSku_PhaiBanRaLoiDbUpdateException()
        {
            // Arrange
            var context = GetSqliteDbContext();
            // Giả sử trong AppDbContext ông đã cấu hình Sku là Unique
            var repo = new ProductRepository(context);

            var p1 = new Product("Máy tính", "SKU-001", 100, 1);
            var p2 = new Product("Laptop", "SKU-001", 200, 2); // Cố tình trùng SKU

            await repo.AddAsync(p1);

            // Act & Assert
            // Kiểm tra xem Database có văng lỗi khi cố tình lưu 2 SKU giống nhau không
            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            {
                await repo.AddAsync(p2);
            });
        }

        // KỸ THUẬT 2: Giả lập lỗi hệ thống (Database Crash)
        [Fact]
        public async Task AddAsync_KhiDatabaseBiLoiKetNoi_PhaiBanRaException()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "ErrorDb")
                .Options;

            // Tạo một class giả lập lỗi (Mock) cho DbContext
            // Lưu ý: Thường ta không mock DbContext nhưng đây là cách test Exception nhanh nhất
            var product = new Product("Test", "T", 1, 1);

            // Ở đây ta dùng một trick: Dispose context ngay trước khi Save
            var context = new AppDbContext(options);
            var repo = new ProductRepository(context);
            context.Dispose(); // Ép lỗi: Đóng kết nối trước khi làm việc

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(async () =>
            {
                await repo.AddAsync(product);
            });
        }

        [Fact]
        public async Task UpdateAsync_KhiEntityBiDoiTruocKhiSave_PhaiXayRaLoi()
        {
            // Arrange
            var context = GetSqliteDbContext();
            var product = new Product("Gốc", "SKU", 100, 1);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            // Act
            // Giả lập trường hợp Entity bị detached hoặc null
            var repo = new ProductRepository(context);

            // Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
#pragma warning disable CS8625 // Cố tình truyền null để test lỗi hệ thống
                await repo.UpdateAsync(null);
#pragma warning restore CS8625
            });
        }
    }
}