using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess.Dao;
using DataAccess.Model;
using WebApplicationEmpty.Class;

namespace WebApplicationEmpty.Controllers
{
    public class BooksController : Controller
    {
        // GET: Books
        public ActionResult Index()
        {
            BookDao bookDao = new BookDao();
            IList<Book> books = bookDao.GetAll();

            return View(books);
        }

        public ActionResult Detail(int id, bool? zobrazPopis)
        {
            // Book b = (from Book book in Books.GetFakeList where book.Id == id select book).FirstOrDefault();
            BookDao bookDao = new BookDao();
            Book b = bookDao.GetById(id);
            if (zobrazPopis != null)
            {
                ViewBag.ZobrazPopis = zobrazPopis;
            }
            else
            {
                ViewBag.ZobrazPopis = false;
            }

            return View(b);
        }
    }
}