using EquinoxBE.Dto;
using EquinoxBE.Entities;

namespace EquinoxBE.Mappers
{
    public class SaleDetailMapper
    {
        public static SaleDetail ToEntity(SaleDetailRequest request)
        {
            return new SaleDetail
            {
                Quantity = request.Quantity
            };
        }

        public static SaleDetailResponse ToResponse(SaleDetail saleDetail)
        {
            return new SaleDetailResponse
            {
                Id = saleDetail.Id,
                Quantity = saleDetail.Quantity,
                UnitPrice = saleDetail.UnitPrice,
                Subtotal = saleDetail.Subtotal,
                Product = ProductMapper.ToResponse(saleDetail.Product)
            };
        }
    }
}
