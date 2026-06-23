using HomeWork8.Domains;

namespace HomeWork8.Services.Interfaces
{
    public interface IOrderReaderService
    {

        IEnumerable<Order> GetAll();
        Order GetById(int id);
    }
}
