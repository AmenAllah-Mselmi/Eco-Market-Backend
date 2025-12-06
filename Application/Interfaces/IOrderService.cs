using ecoMarket.Application.DTOs;
using ecoMarket.Domain.Entities;

namespace ecoMarket.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderDto createOrderDto);
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId);
        Task<List<OrderDto>> GetUserOrdersAsync(Guid userId);
        Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    }
}