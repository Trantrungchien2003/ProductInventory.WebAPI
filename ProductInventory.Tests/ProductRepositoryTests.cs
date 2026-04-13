using Microsoft.EntityFrameworkCore;
using Xunit;
using ProductInventory.Domain.Entities;
using ProductInventory.Infrastructure.Persistence;
using ProductInventory.Infrastructure.Repositories;

namespace ProductInventory.Tests.Infrastructure
{
    public class ProductRepositoryTests
    {
        // Hàm bí mật: Tạo ra một Database ảo trên RAM, mỗi lần gọi là 1 DB mới
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Tên ngẫu nhiên để không đụng hàng
                .Options;

            var context = new AppDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        [Fact]
        public async Task AddAsync_KhiGoi_LuuThanhCongVaoDatabase()
        {
            // Arrange
            var context = GetDbContext();
            var repository = new ProductRepository(context);
            var product = new Product("Tai nghe Bluetooth", "HP-01", 500m, 10);

            // Act
            await repository.AddAsync(product);

            // Assert
            // Mở context ra kiểm tra xem dòng dữ liệu đã chui vào chưa
            var savedProduct = await context.Products.FirstOrDefaultAsync(p => p.Sku == "HP-01");
            Assert.NotNull(savedProduct);
            Assert.Equal("Tai nghe Bluetooth", savedProduct.Name);
        }

        [Fact]
        public async Task GetByIdAsync_KhiTonTai_TraVeDungSanPham()
        {
            // Arrange
            var context = GetDbContext();
            var product = new Product("Màn hình 24inch", "MON-24", 3000m, 5);
            context.Products.Add(product);
            await context.SaveChangesAsync(); // Cấy dữ liệu mồi vào DB ảo

            var repository = new ProductRepository(context);

            // Act
            var result = await repository.GetByIdAsync(product.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(product.Id, result.Id);
            Assert.Equal("Màn hình 24inch", result.Name);
        }

        [Fact]
        public async Task GetAllAsync_TraVeToanBoDanhSach()
        {
            // Arrange
            var context = GetDbContext();
            context.Products.AddRange(
                new Product("SP 1", "SKU1", 100, 1),
                new Product("SP 2", "SKU2", 200, 2)
            );
            await context.SaveChangesAsync(); // Cấy 2 sản phẩm

            var repository = new ProductRepository(context);

            // Act
            var results = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(results);
            Assert.Equal(2, results.Count());
        }

        [Fact]
        public async Task UpdateAsync_CapNhatVaLuuThayDoi()
        {
            // Arrange
            var context = GetDbContext();
            var product = new Product("Đồ cũ", "OLD", 100m, 1);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var repository = new ProductRepository(context);

            // Act
            // Giả lập Service gọi UpdateInfo rồi đẩy xuống Repo
            product.UpdateInfo("Đồ mới", 200m, 5);
            await repository.UpdateAsync(product);

            // Assert
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.NotNull(updatedProduct);
            Assert.Equal("Đồ mới", updatedProduct.Name);
            Assert.Equal(200m, updatedProduct.Price);
        }

        [Fact]
        public async Task DeleteAsync_XoaKhoiDatabase()
        {
            // Arrange
            var context = GetDbContext();
            var product = new Product("Hàng lỗi", "ERR", 0, 0);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var repository = new ProductRepository(context);

            // Act
            await repository.DeleteAsync(product);

            // Assert
            var deletedProduct = await context.Products.FindAsync(product.Id);
            Assert.Null(deletedProduct); // Đảm bảo query không ra gì nữa
        }
    }
}