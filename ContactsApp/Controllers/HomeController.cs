using ContactsApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContactsApp.Controllers
{
    public class HomeController : Controller
    {
        private ContactContext context {  get; set; }

        public HomeController(ContactContext ctx)
        {
            context = ctx; 
        }
        public IActionResult Index()
        {
            var phoneNumbers = context.PhoneNumbers.OrderBy(m => m.ContactName).ToList();
            return View(phoneNumbers);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("Edit", new PhoneNumber());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
                ViewBag.Action = "Edit";
                var phoneNumber = this.context.PhoneNumbers.Find(id);
                return View(phoneNumber);
        }

        [HttpPost]
        public IActionResult Edit(PhoneNumber phoneNumber)
        {
            if (ModelState.IsValid)
            {
                if (phoneNumber.PhoneNumberID == 0)
                {
                    this.context.PhoneNumbers.Add(phoneNumber);
                }
                else
                {
                    this.context.PhoneNumbers.Update(phoneNumber);
                }
                this.context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action = (phoneNumber.PhoneNumberID == 0) ? "Add" : "Edit";
                return View(phoneNumber);
            }
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var phoneNumber = context.PhoneNumbers.Find(id);
            return View(phoneNumber);
        }
        [HttpPost]
        public IActionResult Delete(PhoneNumber phoneNumber)
        {
            context.PhoneNumbers.Remove(phoneNumber);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        
    }
}
