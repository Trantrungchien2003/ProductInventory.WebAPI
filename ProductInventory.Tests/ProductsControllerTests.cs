using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using ProductInventory.WebAPI.Controllers;
using ProductInventory.Application.Interfaces;
using ProductInventory.Application.DTOs;

namespace ProductInventory.Tests.Controllers
{
    public class ProductsControllerTests
    {
        private readonly Mock<IProductService> _mockService;
        private readonly ProductsController _controller;

        public ProductsControllerTests()
        {
            _mockService = new Mock<IProductService>();
            _controller = new ProductsController(_mockService.Object);
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_LuonTraVeOkVoiDanhSachProduct()
        {
            // Arrange
            var mockProducts = new List<ProductDto>
            {
                new ProductDto { Id = Guid.NewGuid(), Name = "SP 1" },
                new ProductDto { Id = Guid.NewGuid(), Name = "SP 2" }
            };
            _mockService.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(mockProducts);

            // Act
            var result = await _controller.GetAll();

            // Assert
            // Kiểm tra xem có trả về HTTP 200 (OkObjectResult) không
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            // Kiểm tra xem dữ liệu đính kèm có phải là List<ProductDto> không
            var returnData = Assert.IsAssignableFrom<IEnumerable<ProductDto>>(okResult.Value);
            Assert.Equal(2, returnData.Count());
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_KhiKhongTonTai_TraVeNotFound_404()
        {
            // Arrange
            _mockService.Setup(s => s.GetProductByIdAsync(It.IsAny<Guid>())).ReturnsAsync((ProductDto?)null);

            // Act
            var result = await _controller.GetById(Guid.NewGuid());

            // Assert
            // Kiểm tra xem có trả về HTTP 404 (NotFoundObjectResult) không
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetById_KhiTonTai_TraVeOk_200()
        {
            // Arrange
            var id = Guid.NewGuid();
            var mockProduct = new ProductDto { Id = id, Name = "Laptop" };
            _mockService.Setup(s => s.GetProductByIdAsync(id)).ReturnsAsync(mockProduct);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnData = Assert.IsType<ProductDto>(okResult.Value);
            Assert.Equal(id, returnData.Id);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_KhiThanhCong_TraVeCreatedAtAction_201()
        {
            // Arrange
            var requestDto = new ProductCreateDto { Name = "New Product" };
            var createdDto = new ProductDto { Id = Guid.NewGuid(), Name = "New Product" };

            _mockService.Setup(s => s.CreateProductAsync(requestDto)).ReturnsAsync(createdDto);

            // Act
            var result = await _controller.Create(requestDto);

            // Assert
            // Kiểm tra xem có trả về HTTP 201 (CreatedAtActionResult) không
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(_controller.GetById), createdResult.ActionName);
            Assert.Equal(createdDto.Id, createdResult.RouteValues?["id"]);
            Assert.Equal(createdDto, createdResult.Value);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task Update_KhiKhongTonTai_TraVeNotFound_404()
        {
            // Arrange
            _mockService.Setup(s => s.UpdateProductAsync(It.IsAny<Guid>(), It.IsAny<ProductUpdateDto>()))
                        .ReturnsAsync(false); // Service báo lỗi (không tìm thấy)

            // Act
            var result = await _controller.Update(Guid.NewGuid(), new ProductUpdateDto());

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Update_KhiThanhCong_TraVeOk_200()
        {
            // Arrange
            _mockService.Setup(s => s.UpdateProductAsync(It.IsAny<Guid>(), It.IsAny<ProductUpdateDto>()))
                        .ReturnsAsync(true); // Service báo thành công

            // Act
            var result = await _controller.Update(Guid.NewGuid(), new ProductUpdateDto());

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_KhiKhongTonTai_TraVeNotFound_404()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteProductAsync(It.IsAny<Guid>())).ReturnsAsync(false);

            // Act
            var result = await _controller.Delete(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task Delete_KhiThanhCong_TraVeContent()
        {
            // Arrange
            _mockService.Setup(s => s.DeleteProductAsync(It.IsAny<Guid>())).ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(Guid.NewGuid());

            // Assert
            // Kiểm tra xem có trả về ContentResult (như ông viết return Content("")) không
            Assert.IsType<ContentResult>(result);
        }

        #endregion
    }
}