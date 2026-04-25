using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;

namespace Canteen.Repositry_Pattern.Impelementation
{
    public class UserRepo : IUserRepo
    {
        private AppDBContext dp;
        public UserRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<User> GetAll()
        {
            return dp.Users.ToList();
        }
        public User GetByID(int id)
        {
            return dp.Users.Find(id);
        }
        public void Add(User user)
        {
            dp.Users.Add(user);
            dp.SaveChanges();
        }
        public void Update(User user)
        {
            dp.Users.Update(user);
            dp.SaveChanges();
        }
        public void Delete(int id)
        {
            var s = GetByID(id);
            dp.Users.Remove(s);
            dp.SaveChanges();
        }
    }
}
