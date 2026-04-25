using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Repositry_Pattern.Impelementation
{
    public class OrderRepo : IOrderRepo
    {
        private AppDBContext dp;
        public OrderRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<Order> GetAll()
        {
            return dp.Orders
                .Include(u => u.User)
                .Include(f => f.fooditem)
                .Include(s => s.staff)
                .ToList();
        }
        public Order GetByID(int id)
        {
            return dp.Orders
                .Include(o => o.User)
                .Include(o => o.staff)
                .Include(o => o.fooditem)
                .FirstOrDefault(o => o.OrderId == id);
        }
        public void Add(Order order)
        {
            dp.Orders.Add(order);
            dp.SaveChanges();
        }
        public void Update(Order order)
        {
            dp.Orders.Update(order);
            dp.SaveChanges();
        }
        public void Delete(int id)
        {
            var s = GetByID(id);
            dp.Orders.Remove(s);
            dp.SaveChanges();
        }
    }
}
