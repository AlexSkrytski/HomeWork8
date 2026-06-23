using HomeWork8.DTO;
using HomeWork8.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HomeWork8.Controllers
{
    // Контроллер 2: Отвечает за Добавление, Изменение и Удаление
    [ApiController]
    [Route("api/orders")]
    public class OrderMutationController : ControllerBase
    {
        private readonly IOrderMutationService _orderService;

        public OrderMutationController(IOrderMutationService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateOrderDto dto)
        {
            var createdOrder = _orderService.Create(dto);
            return CreatedAtAction(
        "GetById", //Имя метода
        "OrderRead", //Имя контроллера, где этот метод находится (без слова Controller)
        new { id = createdOrder.Id }, //Параметры маршрута
        createdOrder); //Сам созданный объект
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateOrderDto dto)
        {
            var updatedOrder = _orderService.Update(id, dto);
            if (updatedOrder == null) return NotFound();
            return Ok(updatedOrder);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _orderService.Delete(id);
            return NoContent();
        }
    }
}
