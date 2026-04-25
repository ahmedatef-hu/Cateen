using Canteen.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen.View_Models
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        public string Name { get; set; }
        public string JobTitle { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public string UserName { get; set; }

        public List<Order> orders { get; set; } = new List<Order>();

        public List<SelectListItem> users { get; set; }
    }
}
