using AutoMapper;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductResponseDto>>(products);
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return _mapper.Map<ProductResponseDto>(product);
        }

        public async Task AddAsync(ProductRequestDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);

            product.CreatedOn = DateTime.Now;

            await _repository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ProductRequestDto productDto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return;

            product.ProductName = productDto.ProductName;
            product.CreatedBy = productDto.CreatedBy;
            product.ModifiedBy = productDto.CreatedBy;
            product.ModifiedOn = DateTime.Now;

            await _repository.UpdateAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return;

            await _repository.DeleteAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}