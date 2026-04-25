using Canteen.Models;
using Canteen.Repositry_Pattern.Impelementation;
using Canteen.Repositry_Pattern.Interfaces;
using Canteen.View_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Canteen.Controllers
{
    public class OrderController : Controller
    {
        private IOrderRepo orepo;
        private IFoodItemRepo frepo;
        private IUserRepo urepo;
        private IStaffRepo srepo;
        public OrderController(IFoodItemRepo frepo, IUserRepo urepo, IStaffRepo srepo, IOrderRepo orepo) 
        {
            this.frepo = frepo;
            this.urepo = urepo;
            this.srepo = srepo;
            this.orepo = orepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var data = orepo.GetAll().Select(s => new OrderVM
            {
                OrderId = s.OrderId,
                FoodItemId = s.FoodItemId,
                UserName = s.User.Name,
                StaffName = s.staff.Name,
                StaffId = s.StaffId,
                Status = s.Status,
                TotalPrice = s.TotalPrice,
                UserId = s.UserId,
                FoodItemName = s.fooditem.Name,
                OrderDateTime = s.OrderDateTime,
            }).ToList();
            return View(data);
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var vm = new OrderVM
            {
                users = urepo.GetAll().Where(o => o.Role == "Customer").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList(),
                fooditems = frepo.GetAll().Select(o => new SelectListItem
                {
                    Value = o.FoodItemId.ToString(),
                    Text = o.Name,
                }).ToList(),
                staffs = srepo.GetAll().Where(o => o.Status == "Avaliable").Select(o => new SelectListItem
                {
                    Value = o.StaffId.ToString(),
                    Text = o.Name,
                }).ToList(),

            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderVM vm)
        {
            var food = frepo.GetByID(vm.FoodItemId);

            orepo.Add(new Order
            {
                UserId = vm.UserId,
                Status = "Requested",
                TotalPrice = food != null ? food.Price : 0,
                OrderDateTime = vm.OrderDateTime,
                StaffId = vm.StaffId,
                FoodItemId = vm.FoodItemId,
            });
            var s = srepo.GetByID(vm.StaffId);
            s.Status = "Busy";
            srepo.Update(s);
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = orepo.GetByID(id);
            var vm = new OrderVM
            {
                OrderId = s.OrderId,
                UserId = s.UserId,
                StaffId = s.StaffId,
                users = urepo.GetAll().Where(o => o.Role == "Customer").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList(),
                fooditems = frepo.GetAll().Select(o => new SelectListItem
                {
                    Value = o.FoodItemId.ToString(),
                    Text = o.Name,
                }).ToList(),
                staffs = srepo.GetAll().Where(o => o.Status == "Available").Select(o => new SelectListItem
                {
                    Value = o.StaffId.ToString(),
                    Text = o.Name,
                }).ToList(),

            };
            return View(vm);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Order order)
        {
            orepo.Update(order);
            return RedirectToAction("Index");
        }
        public ActionResult com(int id)
        {
            var o = orepo.GetAll().FirstOrDefault(x => x.OrderId == id);
            if (o == null) return NotFound();

            o.Status = "Completed";

            var s = srepo.GetAll().FirstOrDefault(x => x.StaffId == o.StaffId);
            if (s != null)
            {
                s.Status = "Available";
            }

            orepo.Update(o);
            srepo.Update(s);

            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var s = orepo.GetByID(id);
            var vm = new OrderVM
            {
                OrderId = s.OrderId,
                UserId = s.UserId,
                StaffId = s.StaffId,
                users = urepo.GetAll().Where(o => o.Role == "Customer").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList(),
                fooditems = frepo.GetAll().Select(o => new SelectListItem
                {
                    Value = o.FoodItemId.ToString(),
                    Text = o.Name,
                }).ToList(),
                staffs = srepo.GetAll().Where(o => o.Status == "Avaliable").Select(o => new SelectListItem
                {
                    Value = o.StaffId.ToString(),
                    Text = o.Name,
                }).ToList(),

            };
            return View(vm);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Order order)
        {
            orepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
