using HomeWork8.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HomeWork8.Controllers
{
    //Контроллер 1: Отвечает за Чтение
    [ApiController]
    [Route("api/orders")]
    public class OrderReadController : ControllerBase
    {
        private readonly IOrderReaderService _orderService;

        public OrderReadController(IOrderReaderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_orderService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var order = _orderService.GetById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
