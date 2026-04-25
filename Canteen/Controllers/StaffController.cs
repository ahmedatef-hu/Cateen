using Canteen.Models;
using Canteen.Repositry_Pattern.Interfaces;
using Canteen.View_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Canteen.Controllers
{
    public class StaffController : Controller
    {
        private IStaffRepo srepo;
        private IUserRepo urepo;
        public StaffController(IStaffRepo srepo, IUserRepo urepo) 
        {
            this.srepo = srepo;
            this.urepo = urepo;
        }
        // GET: UserController
        public ActionResult Index()
        {
            var data = srepo.GetAll().Select(s => new StaffVM
            {
                StaffId = s.StaffId,
                UserName = s.User.Name,
                Name = s.Name,
                JobTitle = s.JobTitle,
                Phone = s.Phone,
                Status = s.Status,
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
            var vm = new StaffVM
            {
                users = urepo.GetAll().Select(o => new SelectListItem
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
        public ActionResult Create(StaffVM vm)
        {
            srepo.Add(new Staff
            {
                JobTitle = vm.JobTitle,
                Phone = vm.Phone,
                Status = "Avaliable",
                UserId = vm.UserId,
                Name = vm.Name,
            });
            return RedirectToAction("Index");
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = srepo.GetByID(id);

            var vm = new StaffVM
            {
                StaffId = s.StaffId,
                Name = s.Name,
                Phone = s.Phone,
                Status = s.Status,
                JobTitle = s.JobTitle,
                UserId = s.UserId,

                users = urepo.GetAll().Select(o => new SelectListItem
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
        public ActionResult Edit(int id, StaffVM vm)
        {
            var staff = srepo.GetByID(id);

            staff.Name = vm.Name;
            staff.Phone = vm.Phone;
            staff.Status = vm.Status;
            staff.JobTitle = vm.JobTitle;
            staff.UserId = vm.UserId;

            srepo.Update(staff);

            return RedirectToAction("Index");
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var s = srepo.GetByID(id);
            var vm = new StaffVM
            {
                StaffId = s.StaffId,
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
            srepo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
