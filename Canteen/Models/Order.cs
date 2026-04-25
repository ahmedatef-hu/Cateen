using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateOnly OrderDateTime { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; }
        public int StaffId { get; set; }
        [ForeignKey("StaffId")]
        public Staff staff { get; set; }
        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem fooditem { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
