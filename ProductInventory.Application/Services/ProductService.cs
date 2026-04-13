using ProductInventory.Application.DTOs;
using ProductInventory.Application.Interfaces;
using ProductInventory.Domain.Entities;

namespace ProductInventory.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Sku = p.Sku,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            });
        }

        public async Task<ProductDto?> GetProductByIdAsync(Guid id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Price = product.Price,
                StockQuantity = product.StockQuantity
            };
        }

        public async Task<ProductDto> CreateProductAsync(ProductCreateDto dto)
        {
            var newProduct = new Product(dto.Name, dto.Sku, dto.Price, dto.StockQuantity);

            await _repository.AddAsync(newProduct);

            return new ProductDto
            {
                Id = newProduct.Id,
                Name = newProduct.Name,
                Sku = newProduct.Sku,
                Price = newProduct.Price,
                StockQuantity = newProduct.StockQuantity
            };
        }

        public async Task<bool> UpdateProductAsync(Guid id, ProductUpdateDto dto)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return false;

            var newName = dto.Name ?? product.Name;
            var newPrice = dto.Price ?? product.Price;
            var newStockQuantity = dto.StockQuantity ?? product.StockQuantity;
            product.UpdateInfo(newName, newPrice, newStockQuantity);
            await _repository.UpdateAsync(product);

            return true;
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _repository.GetByIdAsync(id); 
            if (product == null) return false;

            await _repository.DeleteAsync(product);
            return true;
        }
    }
}