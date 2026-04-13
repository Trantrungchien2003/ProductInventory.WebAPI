using Moq;
using Xunit;
using ProductInventory.Application.Services;
using ProductInventory.Application.Interfaces;
using ProductInventory.Application.DTOs;
using ProductInventory.Domain.Entities;

namespace ProductInventory.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockRepo;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockRepo = new Mock<IProductRepository>();
            _productService = new ProductService(_mockRepo.Object);
        }

        // --- TEST CHO GET BY ID ---

        [Fact]
        public async Task GetProductById_KhiTonTai_TraVeProductDto()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var product = new Product("iPhone 15", "IP15", 1000, 10);
            // Giả lập Repo trả về product khi gọi Id này
            _mockRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(product);

            // Act
            var result = await _productService.GetProductByIdAsync(productId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("iPhone 15", result.Name);
            Assert.Equal("IP15", result.Sku);
        }

        [Fact]
        public async Task GetProductById_KhiKhongTonTai_TraVeNull()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetProductByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }

        // --- TEST CHO CREATE ---

        [Fact]
        public async Task CreateProduct_KhiDuLieuHopLe_TraVeProductDto()
        {
            // Arrange
            var dto = new ProductCreateDto { Name = "Macbook", Sku = "MAC", Price = 2000, StockQuantity = 5 };

            // Act
            var result = await _productService.CreateProductAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.Name, result.Name);
            // Kiểm tra xem Repo có thực sự gọi hàm Add không
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        }

        // --- TEST CHO UPDATE ---

        [Fact]
        public async Task UpdateProduct_KhiKhongThayId_TraVeFalse()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.UpdateProductAsync(Guid.NewGuid(), new ProductUpdateDto());

            // Assert
            Assert.False(result);
            // Repo Update không được phép chạy nếu không tìm thấy ID
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task UpdateProduct_KhiThayId_CapNhatVaTraVeTrue()
        {
            // Arrange
            var id = Guid.NewGuid();
            var existingProduct = new Product("Old Name", "SKU", 100, 1);
            _mockRepo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(existingProduct);

            var updateDto = new ProductUpdateDto { Name = "New Name", Price = 500 };

            // Act
            var result = await _productService.UpdateProductAsync(id, updateDto);

            // Assert
            Assert.True(result);
            Assert.Equal("New Name", existingProduct.Name); // Kiểm tra logic gán lại tên
            Assert.Equal(500, existingProduct.Price);
            _mockRepo.Verify(r => r.UpdateAsync(existingProduct), Times.Once);
        }

        // --- TEST CHO DELETE ---

        [Fact]
        public async Task DeleteProduct_KhiIdTonTai_XoaVaTraVeTrue()
        {
            // Arrange
            var id = Guid.NewGuid();
            var product = new Product("To Delete", "DEL", 0, 0);
            _mockRepo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(product);

            // Act
            var result = await _productService.DeleteProductAsync(id);

            // Assert
            Assert.True(result);
            _mockRepo.Verify(r => r.DeleteAsync(product), Times.Once);
        }

        [Fact]
        public async Task DeleteProduct_KhiIdKhongTonTai_TraVeFalse()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.DeleteProductAsync(Guid.NewGuid());

            // Assert
            Assert.False(result);
            _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Product>()), Times.Never);
        }
    }
}