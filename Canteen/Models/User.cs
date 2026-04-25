namespace Canteen.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }

        public List<Staff> Staffs { get; set; } = new List<Staff>();
        public List<FoodItem> foodItems { get; set; } = new List<FoodItem>();
        public List<Order> orders { get; set; } = new List<Order>();
    }
}
