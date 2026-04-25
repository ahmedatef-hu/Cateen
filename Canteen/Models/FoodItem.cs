using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class FoodItem
    {
        public int FoodItemId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Order> orders { get; set; } = new List<Order>();

    }
}
