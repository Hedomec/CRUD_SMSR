using CRUD_SMSR.Domain.Entities;
using CRUD_SMSR.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Threading.Tasks;

namespace CRUD_SMSRService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController(IUnitOfWork uow): ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await uow.OrderRepository.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order, CancellationToken ct)
        {
            Boolean orderExists = await uow.OrderRepository.GetByIdAsync(order.Id) != null;

            if (orderExists)
            {
                return BadRequest("Order with this ID already exists.");
            }

            await uow.OrderRepository.AddAsync(order, ct);
            await uow.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(GetOrderById), new {id = order.Id}, order);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, [FromBody] Order order)
        {
            await uow.OrderRepository.UpdateAsync(order);
            await uow.SaveChangesAsync();
            return Ok(order);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            uow.OrderRepository.DeleteAsync(id);
            uow.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = uow.OrderRepository.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
    }
}
