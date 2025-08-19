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
        //add
        public void AddMenu(FoodItem item)
        {
            item.Id= DataStore.FoodItems.Max(f=>f.Id)+1;
            DataStore.FoodItems.Add(item);
        }
        //update 
        public bool UpdateMenu(int Id, FoodItem updatedItem)
        {
            var existing = DataStore.FoodItems.First(f => f.Id == Id);
            if (existing != null)
                return false;
            existing .Name= updatedItem.Name;   
            existing .Price = updatedItem.Price;
            return true;    

        }
        public bool DeleteMenu(int Id)
        {
            var item = DataStore.FoodItems.First(f => f.Id == Id);
            if (item != null) return false;

            DataStore.FoodItems.Remove(item);
            return true;
        }

        internal void AddFoodItem(FoodItem item)
        {
            throw new NotImplementedException();
        }

        internal bool UpdateFoodItem(int id, FoodItem item)
        {
            throw new NotImplementedException();
        }

        internal bool DeleteFoodItem(int id)
        {
            throw new NotImplementedException();
        }
    }
}
