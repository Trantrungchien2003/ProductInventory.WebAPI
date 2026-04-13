using System;
using Xunit;
using ProductInventory.Domain.Entities;

namespace ProductInventory.Tests.Domain
{
    public class ProductTests
    {
        [Fact]
        public void Constructor_KhiTaoMoi_KhoiTaoDungGiaTriVaTaoTuDongId_Date()
        {
            // Arrange
            var name = "Bàn phím cơ";
            var sku = "KB-01";
            var price = 1500m;
            var stock = 50;

            // Act
            var product = new Product(name, sku, price, stock);

            // Assert
            // 1. Kiểm tra các giá trị truyền vào có được gán đúng không
            Assert.Equal(name, product.Name);
            Assert.Equal(sku, product.Sku);
            Assert.Equal(price, product.Price);
            Assert.Equal(stock, product.StockQuantity);

            // 2. Kiểm tra các giá trị tự động sinh (Rất quan trọng)
            Assert.NotEqual(Guid.Empty, product.Id); // ID không được để trống

            // Kiểm tra CreatedDate có sát với giờ hiện tại không (chênh lệch dưới 1 giây)
            Assert.True((DateTime.UtcNow - product.CreatedDate).TotalSeconds < 1);
        }

        [Fact]
        public void UpdateInfo_KhiGoi_CapNhatDungVaGiuNguyenCacTruongKhac()
        {
            // Arrange
            var product = new Product("Chuột cũ", "M-01", 100m, 10);

            // Lưu lại các giá trị cũ để lát so sánh
            var originalId = product.Id;
            var originalSku = product.Sku;
            var originalCreatedDate = product.CreatedDate;

            var newName = "Chuột mới";
            var newPrice = 250m;
            var newStock = 20;

            // Act
            product.UpdateInfo(newName, newPrice, newStock);

            // Assert
            // 1. Những trường BỊ ĐỔI phải mang giá trị mới
            Assert.Equal(newName, product.Name);
            Assert.Equal(newPrice, product.Price);
            Assert.Equal(newStock, product.StockQuantity);

            // 2. Những trường KHÔNG ĐƯỢC ĐỔI phải giữ nguyên (Tránh lỗi code nhầm)
            Assert.Equal(originalId, product.Id);
            Assert.Equal(originalSku, product.Sku);
            Assert.Equal(originalCreatedDate, product.CreatedDate);
        }
        [Fact]
        public void Constructor_KhiThamSoKhongHopLe_BanRaLoiArgumentException()
        {
            // Assert Name rỗng
            var exName = Assert.Throws<ArgumentException>(() => new Product("", "SKU-01", 100m, 10));
            Assert.Equal("Tên sản phẩm không được để trống.", exName.Message);

            // Assert Giá âm
            var exPrice = Assert.Throws<ArgumentException>(() => new Product("Laptop", "SKU-02", -50m, 10));
            Assert.Equal("Giá không được âm.", exPrice.Message);

            // Assert Số lượng âm
            var exStock = Assert.Throws<ArgumentException>(() => new Product("Chuột", "SKU-03", 100m, -5));
            Assert.Equal("Số lượng tồn kho không được âm.", exStock.Message);
        }

        [Fact]
        public void UpdateInfo_KhiDuLieuKhongHopLe_BanRaLoiArgumentException_VaKhongCapNhat()
        {
            // Arrange
            var product = new Product("Loa Bluetooth", "L-01", 500m, 10);
            var originalName = product.Name;

            // Act & Assert (Cố tình cập nhật tên rỗng)
            var exName = Assert.Throws<ArgumentException>(() => product.UpdateInfo("", 600m, 15));
            Assert.Equal("Tên sản phẩm không được để trống.", exName.Message);

            // Đảm bảo rằng vì bị lỗi, nên tên cũ vẫn được giữ nguyên
            Assert.Equal(originalName, product.Name);

            // Act & Assert (Cố tình cập nhật giá âm)
            var exPrice = Assert.Throws<ArgumentException>(() => product.UpdateInfo("Loa Xịn", -10m, 15));
            Assert.Equal("Giá không được âm.", exPrice.Message);
        }
    }
}