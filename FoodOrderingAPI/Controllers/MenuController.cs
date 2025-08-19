using FoodOrderingAPI.Models;
using FoodOrderingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController()
        {
            _menuService = new MenuService();
        }
        // GET: api/menu
        [HttpGet]
        public IActionResult GetMenu()
        {
            return Ok(_menuService.GetMenu());
        }
        // POST: api/menu
        [HttpPost]
        public IActionResult AddFoodItem([FromBody] FoodItem item)
        {   
            _menuService.AddFoodItem(item);
            return Ok(item);
        }
        // PUT: api/menu/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateFoodItem(int id, [FromBody] FoodItem item)
        {
            var updated = _menuService.UpdateFoodItem(id, item);
            if (!updated) return NotFound();
            return Ok(item);
        }
        // DELETE: api/menu/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteFoodItem(int id)
        {
            var deleted = _menuService.DeleteFoodItem(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
