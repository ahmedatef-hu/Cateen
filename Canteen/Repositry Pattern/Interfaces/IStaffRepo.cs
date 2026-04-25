using Canteen.Models;

namespace Canteen.Repositry_Pattern.Interfaces
{
    public interface IStaffRepo
    {
        List<Staff> GetAll();
        Staff GetByID(int id);
        void Add(Staff user);
        void Update(Staff user);
        void Delete(int id);
    }
}
