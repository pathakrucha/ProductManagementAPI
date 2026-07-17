using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Application.Mapping;
using ProductManagementAPI.Application.Services;
using ProductManagementAPI.Domain.Entities;
using Xunit;

namespace ProductManagementAPI.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _productRepository;
        private readonly Mock<IUnitOfWork> _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _productRepository = new Mock<IProductRepository>();
            _unitOfWork = new Mock<IUnitOfWork>();
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ProductProfile>();
            },
NullLoggerFactory.Instance);

            _mapper = mapperConfig.CreateMapper();

            _productService = new ProductService(
                _productRepository.Object,
                _unitOfWork.Object,
                _mapper);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
        {
            // Arrange
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop",
                CreatedBy = "Rucha",
                CreatedOn = DateTime.UtcNow
            };

            _productRepository
                .Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync(product);

            // Act
            var result = await _productService.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.ProductName.Should().Be("Laptop");
        }
        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenProductDoesNotExist()
        {
            // Arrange
            _productRepository
                .Setup(x => x.GetByIdAsync(100))
                .ReturnsAsync((Product?)null);

            // Act
            var result = await _productService.GetByIdAsync(100);

            // Assert
            result.Should().BeNull();
        }
    }
}