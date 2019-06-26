using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess.Dao;
using DataAccess.Model;

namespace WebApplicationEmpty.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            //KnihovnaUserDao kuDao = new KnihovnaUserDao();
            //KnihovnaUser user = kuDao.GetByLogin(User.Identity.Name);

            return View();
        }
    }
}