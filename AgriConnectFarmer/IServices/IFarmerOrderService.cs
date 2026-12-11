using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnectFarmer.DTOs;

namespace AgriConnectFarmer.IServices
{
    public interface IFarmerOrderService
    {
        Task<IEnumerable<FarmerOrderResponseDto>> GetAllOrdersAsync();

        Task<FarmerOrderResponseDto?> GetOrderByIdAsync(int id);

        Task<FarmerOrderResponseDto> CreateOrderAsync(
            CreateFarmerOrderDto dto);

        Task<bool> UpdateOrderAsync(
            int id, UpdateFarmerOrderDto dto);

        Task<bool> UpdateOrderStatusAsync(
            int id,
            int farmerId,
            UpdateFarmerOrderStatusDto dto);

        Task<bool> DeleteOrderAsync(int id);
    }
}