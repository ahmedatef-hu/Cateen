using Canteen.Models;

namespace Canteen.Repositry_Pattern.Interfaces
{
    public interface IFoodItemRepo
    {
        List<FoodItem> GetAll();
        FoodItem GetByID(int id);
        void Add(FoodItem foodItem);
        void Update(FoodItem foodItem);
        void Delete(int id);
    }
}
