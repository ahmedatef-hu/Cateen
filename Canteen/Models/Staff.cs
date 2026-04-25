using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.Models
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string JobTitle { get; set; }
        public string Phone {  get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Order> orders { get; set; } = new List<Order>();

    }
}
