using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Loginpage.Models;


namespace Loginpage.Controllers
{
    public class Default1Controller : Controller
    {
        HotelBillEntities db = new HotelBillEntities();
      
        public ActionResult Login() 
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.tbl_login.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
               
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }
	}
}