using Canteen.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.View_Models
{
    public class FoodItemVM
    {
        public int FoodItemId { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Order> orders { get; set; } = new List<Order>();

        public List<SelectListItem> users { get; set; }
    }
}
