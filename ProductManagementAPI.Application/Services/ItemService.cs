using AutoMapper;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;
using ProductManagementAPI.Domain.Entities;

namespace ProductManagementAPI.Application.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemService(
            IItemRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ItemResponseDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<ItemResponseDto>>(items);
        }

        public async Task<ItemResponseDto?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);

            if (item == null)
                return null;

            return _mapper.Map<ItemResponseDto>(item);
        }

        public async Task AddAsync(ItemRequestDto itemDto)
        {
            var item = _mapper.Map<Item>(itemDto);

            await _repository.AddAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ItemRequestDto itemDto)
        {
            var item = await _repository.GetByIdAsync(id);

            if (item == null)
                return;

            item.ProductId = itemDto.ProductId;
            item.Quantity = itemDto.Quantity;

            await _repository.UpdateAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);

            if (item == null)
                return;

            await _repository.DeleteAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}