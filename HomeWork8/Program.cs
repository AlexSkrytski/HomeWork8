
using HomeWork8.Repositories;
using HomeWork8.Services;
using HomeWork8.Services.Interfaces;

namespace HomeWork8
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // --- 1. РЕГИСТРАЦИЯ ДЛЯ ПРОДУКТОВ ---
            // Singleton, чтобы данные коллекции (List) сохранялись между запросами.
            // Регистрируем один и тот же экземпляр класса для всех трех интерфейсов.
            builder.Services.AddSingleton<ProductRepository>();
            builder.Services.AddSingleton<IProductReader>(sp => sp.GetRequiredService<ProductRepository>());
            builder.Services.AddSingleton<IProductAdder>(sp => sp.GetRequiredService<ProductRepository>());
            builder.Services.AddSingleton<IProductRemover>(sp => sp.GetRequiredService<ProductRepository>());

            //Связывание интерфейсов (sp => sp.GetRequiredService<...>): Мы не регистрируем сервисы
            //через стандартный AddSingleton<IInterface, Implementation>() несколько раз.
            //Если сделать так, .NET создаст три разных экземпляра ProductRepository и OrderService.
            //Контроллер чтения не увидит данные, которые добавил контроллер мутаций.
            //Данный паттерн гарантирует, что создается ровно один объект, который "отдает"
            //себя под разными интерфейсами.


            // --- 2. РЕГИСТРАЦИЯ ДЛЯ ОРДЕРОВ ---
            // Если OrderService использует in-memory коллекцию, нужен Singleton.
            // Если в будущем добавится база данных (EF Core), замените на .AddScoped.
            builder.Services.AddSingleton<OrderService>();
            builder.Services.AddSingleton<IOrderReaderService>(sp => sp.GetRequiredService<OrderService>());
            builder.Services.AddSingleton<IOrderMutationService>(sp => sp.GetRequiredService<OrderService>());

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddOpenApi();

            var app = builder.Build();
                       
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
