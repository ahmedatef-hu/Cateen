using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Repositry_Pattern.Impelementation
{
    public class FoodItemRepo : IFoodItemRepo
    {
        private AppDBContext dp;
        public FoodItemRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<FoodItem> GetAll()
        {
            return dp.FoodItems.Include(u => u.User).ToList();
        }
        public FoodItem GetByID(int id)
        {
            return dp.FoodItems.Find(id);
        }
        public void Add(FoodItem foodItem)
        {
            dp.FoodItems.Add(foodItem);
            dp.SaveChanges();
        }
        public void Update(FoodItem foodItem)
        {
            dp.FoodItems.Update(foodItem);
            dp.SaveChanges();
        }
        public void Delete(int id)
        {
            var s = GetByID(id);
            dp.FoodItems.Remove(s);
            dp.SaveChanges();
        }
    }
}
