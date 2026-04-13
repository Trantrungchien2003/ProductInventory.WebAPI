using System;

namespace ProductInventory.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Sku { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public DateTime CreatedDate { get; private set; }

        private Product() { }

        public Product(string name, string sku, decimal price, int stockQuantity)
        {
          
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU không được để trống.");
            if (price < 0) throw new ArgumentException("Giá không được âm.");
            if (stockQuantity < 0) throw new ArgumentException("Số lượng tồn kho không được âm.");

            Id = Guid.NewGuid();
            CreatedDate = DateTime.UtcNow;
            Name = name;
            Sku = sku;
            Price = price;
            StockQuantity = stockQuantity;
        }

        public void UpdateInfo(string name, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên sản phẩm không được để trống.");
            if (price < 0) throw new ArgumentException("Giá không được âm.");
            if (stockQuantity < 0) throw new ArgumentException("Số lượng tồn kho không được âm.");
            Name = name;
            Price = price;
            StockQuantity = stockQuantity;
        }
    }
}