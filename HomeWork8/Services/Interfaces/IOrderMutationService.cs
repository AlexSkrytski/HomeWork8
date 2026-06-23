using HomeWork8.Domains;
using HomeWork8.DTO;

namespace HomeWork8.Services.Interfaces
{
    public interface IOrderMutationService
    {

        Order Create(CreateOrderDto dto);
        Order Update(int id, UpdateOrderDto dto);
        void Delete(int id);
    }
}
