using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess.Dao;
using DataAccess.Model;
using WebApplicationEmpty.Class;

namespace WebApplicationEmpty.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        // GET: Admin/Users
        [Authorize(Roles = "knihovnik")]
        public ActionResult Index()
        {
                KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

                KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
                IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();

                return View("Index", knihovnaUsers);
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult Search()
        {
                KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

                KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
                IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();
                return View("Index", knihovnaUsers);
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult CreateUser()
        {
            KnihovnaRoleDao knihovnaRoleDao = new KnihovnaRoleDao();
            ViewBag.Roles = knihovnaRoleDao.GetAll();
            return View("CreateUser");
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult AddUser(KnihovnaUser knihovnaUser, int roleId)
        {
            knihovnaUser.LastConnection = new DateTime(1905, 05, 11, 11, 0, 0);
            knihovnaUser.Password = EncryptHelper.Encrypt(knihovnaUser.Password);
            knihovnaUser.SshHostKeyFingerprint = "ssh-rsa 2048 06:06:e4:91:28:fa:bb:c6:82:c1:1f:f6:ba:00:6f:fa";

            KnihovnaRoleDao knihovnaRoleDao = new KnihovnaRoleDao();
            KnihovnaRole knihovnaRole = knihovnaRoleDao.GetById(roleId);
            knihovnaUser.Role = knihovnaRole;

            KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
            knihovnaUserDao.Create(knihovnaUser);
            // Send Email to new User
            EmailHelper.SendMail(knihovnaUser.Email, "New user of library EastArcheo",
                "login: " + knihovnaUser.Login /*+ ", Password: " + EncryptHelper.Decrypt(knihovnaUser.Password)*/);
            IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();
            foreach (KnihovnaUser userTemp in knihovnaUsers)
            {
                if (userTemp.Role.Identificator == "knihovnik")
                {
                    EmailHelper.SendMail(userTemp.Email, "New user of library EastArcheo",
                        "Info for Librarian:" + userTemp.Name + " " + userTemp.Surname + "\n" +
                        "Name: " + knihovnaUser.Name + ", Surname: " + knihovnaUser.Surname + 
                        ", login: " + knihovnaUser.Login /*+ ", Password: " + EncryptHelper.Decrypt(knihovnaUser.Password)*/);
                }
            }
            return View("Index", knihovnaUsers);
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult EditUser(int Id)
        {
            KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
            KnihovnaUser b = knihovnaUserDao.GetById(Id);

            return View(b);

        }

        public ActionResult UpdateUser(KnihovnaUser knihovnaUser)
        {
            KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
            //string[] strLastCon;
            //String fullLastCon;
            //String corrLastCon;
            //fullLastCon = String.Copy(knihovnaUser.LastConnection.ToString());
            //strLastCon = fullLastCon.Split(' ');
            //corrLastCon = strLastCon[0] + ", " + strLastCon[1];
            //knihovnaUser.LastConnection = Convert.ToDateTime(corrLastCon);
            knihovnaUserDao.Update(knihovnaUser);
            TempData["message-success"] = "User " + knihovnaUser.Name + ", " 
                + knihovnaUser.Surname + " byla upravena.";

            return RedirectToAction("Index", "Users");
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult DeleteUser(int Id)
        {
            KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
            KnihovnaUser knihovnaUser = knihovnaUserDao.GetById(Id);
            knihovnaUserDao.Delete(knihovnaUser);
            IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();
            return View("Index", knihovnaUsers);
        }

    }
}