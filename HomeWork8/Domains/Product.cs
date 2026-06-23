namespace HomeWork8.Domains
{
    public class Product : IComparable<Product>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }

        // Реализация IComparable<T>
        public int CompareTo(Product other)
        {
            if (other == null) return 1;

            // Сначала по дате 
            int dateComparison = other.CreatedDate.CompareTo(this.CreatedDate);

            // Если даты равны, сортируем по имени 
            if (dateComparison == 0)
            {
                return string.Compare(this.Name, other.Name, StringComparison.Ordinal);
            }

            return dateComparison;
        }
    }
}
