using FoodOrderingAPI.Data;
using FoodOrderingAPI.Models;

namespace FoodOrderingAPI.Services
{
    public class MenuService
    {
        public List<FoodItem> GetMenu()
        {
            return DataStore.FoodItems;
        }
        // Add new item
        public void AddFoodItem(FoodItem item)
        {
            item.Id = DataStore.FoodItems.Any()
                ? DataStore.FoodItems.Max(f => f.Id) + 1
                : 1;                                 // agar empty ho to 1 se start karta hai
            DataStore.FoodItems.Add(item);
        }
        public bool UpdateFoodItem(int id, FoodItem updatedItem)
        {
            var existing = DataStore.FoodItems.FirstOrDefault(f => f.Id == id);
            if (existing == null) return false;
            existing.Name = updatedItem.Name;
            existing.Price = updatedItem.Price;
            return true;
        }
        // Delete item
        public bool DeleteFoodItem(int id)
        {
            var item = DataStore.FoodItems.FirstOrDefault(f => f.Id == id);
            if (item == null) return false;
            DataStore.FoodItems.Remove(item);
            return true;
        }
    }
}
