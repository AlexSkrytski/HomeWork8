using HomeWork8.Domains;
using HomeWork8.Services.Interfaces;

namespace HomeWork8.Repositories
{
    public class ProductRepository : IProductReader, IProductAdder, IProductRemover
    {
        private readonly List<Product> _products = new();

        public Product GetById(int id)
        {
            return _products.Find(p => p.Id == id);
        }

        public void Add(Product product)
        {
            _products.Add(product);
            _products.Sort(); // Сортирует с помощью переопределенного CompareTo
            
        }

        public void Remove(int id)
        {
            var product = GetById(id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public IEnumerable<Product> GetAll() => _products;
    }
}
