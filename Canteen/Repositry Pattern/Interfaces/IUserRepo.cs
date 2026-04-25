using Canteen.Models;

namespace Canteen.Repositry_Pattern.Interfaces
{
    public interface IUserRepo
    {
        List<User> GetAll();
        User GetByID(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
