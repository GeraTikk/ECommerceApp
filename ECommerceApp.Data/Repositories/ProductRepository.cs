using ECommerceApp.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Data.Repositories
{
    public class ProductRepository
    {
        // Внутри репозитория есть "список" товаров. Пока он просто хранится в памяти.
        private readonly List<Product> _products = new();

        // Метод добавить товар
        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        // Метод получить все товары
        public List<Product> GetAllProducts()
        {
            return _products;
        }

        // Метод найти товар по ID
        public Product? GetById(int id)
        {
            // Ищем в списке первый товар, у которого Id совпадает с переданным id
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}