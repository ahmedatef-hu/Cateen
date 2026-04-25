using Canteen.Models;

namespace Canteen.Repositry_Pattern.Interfaces
{
    public interface IOrderRepo
    {
        List<Order> GetAll();
        Order GetByID(int id);
        void Add(Order user);
        void Update(Order user);
        void Delete(int id);
    }
}
