using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public class SaleMapper
    {
        public static SaleResponse ToResponse(Sale sale)
        {
            return new SaleResponse
            {
                Id = sale.Id,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                Customer = CustomerMapper.ToResponse(sale.Customer),
                SaleDetails = sale.SaleDetails.Select(SaleDetailMapper.ToResponse).ToList(),
            };
        }
    }
}
