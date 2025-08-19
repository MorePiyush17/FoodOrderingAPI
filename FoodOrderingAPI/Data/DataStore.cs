using FoodOrderingAPI.Models;
using Microsoft.VisualBasic;

namespace FoodOrderingAPI.Data
{
    public class DataStore
    {
        public static List<FoodItem> FoodItems = new List<FoodItem>()
        {
            new FoodItem {Id =1,Name="Pizza",Price=250 },
            new FoodItem {Id =2,Name="Burger",Price =120},
            new FoodItem {Id =3,Name="Pasta", Price=150 },
            new FoodItem {Id =4,Name="Sandwich",Price=100}
            };
        public static List<DeliveryAgent> DeliveryAgents = new List<DeliveryAgent>()
        {
        new DeliveryAgent {Id=1,Name="Ravi"},
        new DeliveryAgent{Id=2,Name="Bobby" }
        };
        public static List<Order> Orders = new List<Order>(); //order store krne ke liye


    }
}


