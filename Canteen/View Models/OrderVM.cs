using Canteen.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.View_Models
{
    public class OrderVM
    {
        public int OrderId { get; set; }
        public DateOnly OrderDateTime { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; }
        public string StaffName { get; set; }
        public int StaffId { get; set; }
        [ForeignKey("StaffId")]
        public Staff staff { get; set; }
        public string FoodItemName { get; set; }
        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem fooditem { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<SelectListItem> users { get; set; }
        public List<SelectListItem> staffs { get; set; }
        public List<SelectListItem> fooditems { get; set; }

    }
}
