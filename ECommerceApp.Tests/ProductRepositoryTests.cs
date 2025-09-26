using Xunit;
using ECommerceApp.Core.Models;
using ECommerceApp.Data.Repositories;

namespace ECommerceApp.Tests
{
    public class ProductRepositoryTests
    {
        [Fact]
        public void AddProduct_ShouldIncreaseCount()
        {
            // Arrange (Подготовка)
            // Создаем новый пустой репозиторий и тестовый товар
            var repo = new ProductRepository();
            var product = new Product(1, "Laptop", 50000);

            // Act (Действие)
            // Выполняем действие, которое тестируем - добавляем товар
            repo.AddProduct(product);

            // Assert (Проверка)
            // Проверяем, что результат соответствует ожиданиям
            var products = repo.GetAllProducts();
            Assert.Single(products); // Убеждаемся, что в списке ровно один элемент
            Assert.Equal("Laptop", products[0].Name); // Убеждаемся, что у этого элемента правильное имя
        }

        [Fact]
        public void GetById_ShouldReturnCorrectProduct()
        {
            // Arrange (Подготовка)
            var repo = new ProductRepository();
            var p1 = new Product(1, "Laptop", 50000);
            var p2 = new Product(2, "Mouse", 1000);

            repo.AddProduct(p1);
            repo.AddProduct(p2);

            // Act (Действие)
            // Пытаемся найти товар с Id=2
            var result = repo.GetById(2);

            // Assert (Проверка)
            Assert.NotNull(result); // Убеждаемся, что товар найден (результат не NULL)
            Assert.Equal("Mouse", result!.Name); // Убеждаемся, что найден именно "Mouse"
        }
    }
}