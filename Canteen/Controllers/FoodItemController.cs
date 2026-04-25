using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;
using Canteen.View_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Canteen.Controllers
{
    public class FoodItemController : Controller
    {
        private IFoodItemRepo frepo;
        private IUserRepo urepo;
        public FoodItemController(IFoodItemRepo frepo, IUserRepo urepo) 
        {
            this.frepo = frepo;
            this.urepo = urepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var data = frepo.GetAll().Select(s => new FoodItemVM
            {
                FoodItemId = s.FoodItemId,
                UserName = s.User.Name,
                Name = s.Name,
                Category = s.Category,
                Price = s.Price,
                UserId = s.UserId,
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
            var vm = new FoodItemVM
            {
                users = urepo.GetAll().Where(o => o.Role=="Admin").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodItemVM vm)
        {
            frepo.Add(new FoodItem
            {
                UserId = vm.UserId,
                Category = vm.Category,
                Price=vm.Price,
                Name = vm.Name,
                
            });
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = frepo.GetByID(id);
            var vm = new FoodItemVM
            {
                FoodItemId = s.FoodItemId,
                users = urepo.GetAll().Where(o => o.Role == "Admin").Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FoodItem foodItem)
        {
            frepo.Update(foodItem);
            return RedirectToAction("Index");
        }
        
        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var s = frepo.GetByID(id);
            var vm = new FoodItemVM
            {
                FoodItemId = s.FoodItemId,
                UserId = s.UserId,
                users = urepo.GetAll().Select(o => new SelectListItem
                {
                    Value = o.UserId.ToString(),
                    Text = o.Name,
                }).ToList()
            };
            return View(vm);
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Staff staff)
        {
            frepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
