using HomeWork8.Domains;
using HomeWork8.DTO;
using HomeWork8.Services.Interfaces;

namespace HomeWork8.Services
{
    public class OrderService : IOrderReaderService, IOrderMutationService
    {
        // Имитация базы данных
        private static readonly List<Order> _orders = new();

        public IEnumerable<Order> GetAll() => _orders;

        public Order GetById(int id) => _orders.Find(o => o.Id == id);

        public Order Create(CreateOrderDto dto)
        {
            var order = new Order { Id = _orders.Count + 1, CustomerName = dto.CustomerName, TotalAmount = dto.TotalAmount };
            _orders.Add(order);
            return order;
        }

        public Order Update(int id, UpdateOrderDto dto)
        {
            var order = GetById(id);
            if (order != null)
            {
                order.CustomerName = dto.CustomerName;
                order.TotalAmount = dto.TotalAmount;
            }
            return order;
        }

        public void Delete(int id)
        {
            var order = GetById(id);
            if (order != null) _orders.Remove(order);
        }
    }
}
