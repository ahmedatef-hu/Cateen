using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Repositry_Pattern.Impelementation
{
    public class StaffRepo : IStaffRepo
    {
        private AppDBContext dp;
        public StaffRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<Staff> GetAll()
        {
            return dp.Staffs.Include(u => u.User).ToList();
        }
        public Staff GetByID(int id)
        {
            return dp.Staffs.Find(id);
        }
        public void Add(Staff staff)
        {
            dp.Staffs.Add(staff);
            dp.SaveChanges();
        }
        public void Update(Staff staff)
        {
            dp.Staffs.Update(staff);
            dp.SaveChanges();
        }
        public void Delete(int id)
        {
            var s = GetByID(id);
            dp.Staffs.Remove(s);
            dp.SaveChanges();
        }
    }
}
