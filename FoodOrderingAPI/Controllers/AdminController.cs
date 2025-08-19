using Microsoft.AspNetCore.Mvc;
using FoodOrderingAPI.Services;
using FoodOrderingAPI.Data;
using FoodOrderingAPI.Models;

namespace FoodOrderingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly MenuService _menuService;

        public AdminController()
        {
            _menuService = new MenuService();
        }

        [HttpGet("menu")]
        public IActionResult GetMenu()
        {
            return Ok(_menuService.GetMenu());
        }

        [HttpPost("menu")]
        public IActionResult AddFoodItem([FromBody] FoodItem item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Name) || item.Price <= 0)
                return BadRequest("Invalid food item.");

            _menuService.AddFoodItem(item);
            return Ok("Food item added successfully.");
        }

        //  PUT: api/admin/menu/{id}
        [HttpPut("menu/{id}")]
        public IActionResult UpdateFoodItem(int id, [FromBody] FoodItem item)
        {
            if (item == null) return BadRequest("Invalid request.");

            bool updated = _menuService.UpdateFoodItem(id, item);
            if (!updated) return NotFound("Food item not found.");

            return Ok("Food item updated successfully.");
        }

        //  DELETE: api/admin/menu/{id}
        [HttpDelete("menu/{id}")]
        public IActionResult DeleteFoodItem(int id)
        {
            bool deleted = _menuService.DeleteFoodItem(id);
            if (!deleted) return NotFound("Food item not found.");

            return Ok("Food item deleted successfully.");
        }

        [HttpGet("agents")]
        public IActionResult GetAgents()
        {
            return Ok(DataStore.DeliveryAgents);
        }

        [HttpPost("agent")]
        public IActionResult AddAgent([FromBody] DeliveryAgent agent)
        {
            if (agent == null || string.IsNullOrWhiteSpace(agent.Name))
                return BadRequest("Invalid delivery agent.");

            agent.Id = DataStore.DeliveryAgents.Max(a => a.Id) + 1;
            DataStore.DeliveryAgents.Add(agent);

            return Ok("Delivery agent added successfully.");
        }

        [HttpDelete("agent/{id}")]
        public IActionResult DeleteAgent(int id)
        {
            var agent = DataStore.DeliveryAgents.FirstOrDefault(a => a.Id == id);
            if (agent == null) return NotFound("Delivery agent not found.");

            DataStore.DeliveryAgents.Remove(agent);
            return Ok("Delivery agent deleted successfully.");
        }
    }
}
