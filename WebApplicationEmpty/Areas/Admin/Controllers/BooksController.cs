using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccess.Dao;
using DataAccess.Model;
using SFTPConnection;
using WebApplicationEmpty.Class;
using WinSCP;

namespace WebApplicationEmpty.Areas.Admin.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        // GET: Books
        public ActionResult Index(int? page)
        {
            //Added
            ArrayList arrLst;
            IList<Book> booksRemote = new List<Book>();
            string phrase = "^*.pdf$";

            int itemsOnPage = 10;
            int itemsFromSFTP = 1000;
            int pg = page.HasValue ? page.Value : 1;
            int totalBooks;

            KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

            if (user.Role.Identificator == "ctenar")
            {
                BookDao bookDao = new BookDao();
                //IList<Book> books = bookDao.GetBooksPaged(itemsOnPage, pg, out totalBooks);
                IList<Book> books = bookDao.GetBooksUserPaged( 
                    user.Id ,itemsOnPage, pg, out totalBooks);

                ViewBag.Pages = (int)Math.Ceiling((double)totalBooks / (double)itemsOnPage);
                ViewBag.CurrentPage = pg;
                ViewBag.Categories = new BookCategoryDao().GetAll();
                ViewBag.UsersLibrary = new KnihovnaUserDao().GetAll();
                return View("IndexCtenar", books);
            }
            else
            {
                BookDao bookDao = new BookDao();
                IList<Book> books = bookDao.GetBooksPaged(itemsOnPage, pg, out totalBooks);
                //IList<Book> books = bookDao.GetBooksUserPaged(
                //    user.Id, itemsOnPage, pg, out totalBooks);

                ViewBag.Pages = (int)Math.Ceiling((double)totalBooks / (double)itemsOnPage);
                ViewBag.CurrentPage = pg;
                ViewBag.Categories = new BookCategoryDao().GetAll();
                ViewBag.UsersLibrary = new KnihovnaUserDao().GetAll();
                // Actions for Knihovnik
                return View(books);
            }
        }

        public ActionResult Category(int id)
        {
            KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

            if (user.Role.Identificator == "ctenar")
            {
                //IList<Book> books = new BookDao().GetBooksInCategoryId(id);
                IList<Book> books = new BookDao().GetBooksUserInCategoryId(user.Id, id);
                ViewBag.Categories = new BookCategoryDao().GetAll();
                return View("IndexCtenar", books);
            }
            else
            {
                IList<Book> books = new BookDao().GetBooksInCategoryId(id);
                //IList<Book> books = new BookDao().GetBooksUserInCategoryId(user.Id, id);
                ViewBag.Categories = new BookCategoryDao().GetAll();
                return View("Index", books);
                
            }
        }

        public ActionResult DownloadBook(string strFile)
        {
            ViewBag.Str = strFile;
            if (strFile != null)
            {
                KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);
                if (user.Role.Identificator == "ctenar")
                {
                    return View("DownloadBook");
                }
                else if (user.Role.Identificator == "knihovnik")
                {
                    return View("DownloadBook");
                }
                else
                {
                    return View("DownloadBook");
                }
            }
            else
            {
                return View("DownloadBook");
            }
        }

        public ActionResult Search(string phrase, string searchtype, string categorytype)
        {
            ArrayList arrLst;
            IList<Book> booksRemote = new List<Book>();

            int itemsOnPage = 10;
            int itemsFromSFTP = 100;
            int totalBooks;
            int totalBookPathRemote = 0;

            if ((phrase == null) || (searchtype == null))
            {
                return View("IndexCtenarSearch", booksRemote);
            }
            
            KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

            if (user.Role.Identificator == "ctenar")
            {

                BookPathRemoteDao bookPathRemoteDao = new BookPathRemoteDao();
                IList<BookPathRemote> arrPathRemote = bookPathRemoteDao.GetPathsRemote(out totalBookPathRemote);
                //Cyklus pres vsechny cesty
                int i = 0;
                //Select Paths with categoryType
                IList<BookPathRemote> arrPathCategoryRemote = new List<BookPathRemote>();
                foreach (object objPathCategoryRemote in arrPathRemote)
                {
                    String fullNameCategoryPath;
                    fullNameCategoryPath = String.Copy(((BookPathRemote) objPathCategoryRemote).PathSFTP);
                    if (fullNameCategoryPath.Contains(categorytype))
                    {
                        arrPathCategoryRemote.Add((BookPathRemote)objPathCategoryRemote);
                    }

                }

                foreach (object objPathRemote in arrPathCategoryRemote)
                {
                    String fullnamePath;
                    fullnamePath = String.Copy(((BookPathRemote)objPathRemote).PathSFTP);
                    //Added
                    SFTPConnect sftpConnection = new SFTPConnect();
                    if (categorytype.CompareTo("") == 0)
                    {
                        arrLst = null;
                        //It is important to set CategoryType !!!
                        //arrLst = sftpConnection.GetArrayListSFTP("kosopad.phil.muni.cz", user.Login,
                        //    EncryptHelper.Decrypt(user.Password),
                        //    user.SshHostKeyFingerprint, 22, "//data//PANE2//LIBRARY//" + fullnamePath,
                        //    "^" + phrase + "$");
                    }
                    else
                    {
                        arrLst = sftpConnection.GetArrayListSFTP("kosopad.phil.muni.cz", user.Login,
                            EncryptHelper.Decrypt(user.Password),
                            user.SshHostKeyFingerprint, 22, "//data//PANE2//LIBRARY//" + fullnamePath,
                            "^" + phrase + "$");

                    }

                    if (arrLst != null)
                    {
                        foreach (object obj in arrLst)
                        {
                            String fullnameRemote;
                            String fullnameRemoteBook;
                            String categoryRemoteBook = "";
                            String category2RemoteBook = "";
                            String category3RemoteBook = "";
                            String category4RemoteBook = "";
                            String categoryRemoteBookFull = "";
                            String categoryRemoteBookDb = "";
                            String fullnamecategoryRemoteBook;
                            String nameRemote;
                            String authorsRemote;
                            string[] strsplit;
                            string[] strsplitbook;
                            string[] strsplitcategory;
                            int year;
                            fullnameRemote = String.Copy(((RemoteFileInfo) obj).FullName);
                            strsplit = fullnameRemote.Split('/');
                            fullnameRemoteBook = strsplit[strsplit.Length - 1];
                            strsplitbook = fullnameRemoteBook.Split('_');
                            categoryRemoteBook = strsplit[strsplit.Length - 2];
                            if ((strsplit.Length - 4) >= 0)
                            {
                                category2RemoteBook = strsplit[strsplit.Length - 4];
                            }

                            if ((strsplit.Length - 6) >= 0)
                            {
                                category3RemoteBook = strsplit[strsplit.Length - 6];
                            }

                            if ((strsplit.Length - 8) >= 0)
                            {
                                category4RemoteBook = strsplit[strsplit.Length - 8];
                            }

                            if (category4RemoteBook.CompareTo("Type") == 0)
                            {
                                categoryRemoteBookFull = category3RemoteBook + "," + category2RemoteBook
                                                         + "," + categoryRemoteBook;
                                categoryRemoteBookDb = categoryRemoteBook;
                            }
                            else if (category3RemoteBook.CompareTo("Type") == 0)
                            {
                                categoryRemoteBookFull = category2RemoteBook + "," + categoryRemoteBook;
                                categoryRemoteBookDb = categoryRemoteBook;
                            }
                            else if (category2RemoteBook.CompareTo("Type") == 0)
                            {
                                categoryRemoteBookFull = categoryRemoteBook;
                                categoryRemoteBookDb = categoryRemoteBook;
                            }
                            else
                            {
                                categoryRemoteBookFull = categoryRemoteBook;
                                categoryRemoteBookDb = categoryRemoteBook;
                            }

                            if (strsplitbook.Length == 3)
                            {
                                Book bookRemote = new Book();
                                BookCategory bookCategory = new BookCategory();
                                bookCategory.Name = String.Copy(categoryRemoteBookFull);
                                bookCategory.Description = String.Copy(categoryRemoteBookFull);
                                bookRemote.Id = ++i;
                                bookRemote.Name = String.Copy(strsplitbook[2]);
                                bookRemote.Author = String.Copy(strsplitbook[0]);
                                bookRemote.Category = bookCategory;
                                bookRemote.Description = String.Copy(((RemoteFileInfo) obj).FullName);
                                bookRemote.ImageName = null;
                                try
                                {
                                    bookRemote.PublishedYear = Convert.ToInt32(strsplitbook[1]);
                                }
                                catch
                                {
                                    bookRemote.PublishedYear = 0; // chyba formatu cisla roku vydani
                                }

                                try
                                {
                                    if (String.Compare(searchtype, "Name of publication") == 0)
                                    {
                                        if (System.Text.RegularExpressions.Regex.IsMatch(bookRemote.Name, phrase,
                                            System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                        {
                                            booksRemote.Add(bookRemote);
                                        }
                                    }
                                    else if (String.Compare(searchtype, "Year of publication") == 0)
                                    {
                                        if (System.Text.RegularExpressions.Regex.IsMatch(
                                            bookRemote.PublishedYear.ToString(), phrase,
                                            System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                        {
                                            booksRemote.Add(bookRemote);
                                        }
                                    }
                                    else if (String.Compare(searchtype, "Author") == 0)
                                    {
                                        if (System.Text.RegularExpressions.Regex.IsMatch(bookRemote.Author, phrase,
                                            System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                        {
                                            booksRemote.Add(bookRemote);
                                        }
                                    }
                                    else
                                    {
                                        if (System.Text.RegularExpressions.Regex.IsMatch(bookRemote.Name, phrase,
                                            System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                                        {
                                            booksRemote.Add(bookRemote);
                                        }
                                    }
                                }
                                catch (System.ArgumentException ex)
                                {

                                }
                            }
                        }
                    }
                }
                return View("IndexCtenarSearch", booksRemote);
            }
            else
            {
                BookDao bookDao = new BookDao();
                IList<Book> books = bookDao.SearchBooks(phrase);

                ViewBag.Categories = new BookCategoryDao().GetAll();
                ViewBag.UsersLibrary = new KnihovnaUserDao().GetAll();

                return View("Index", books);
            }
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

        public ActionResult DetailCtenarSearch(int id, string name, string categoryName, string author, int year, bool? zobrazPopis)
        {
            BookDao bookDao = new BookDao();
            //Book b = bookDao.GetById(id);
            ViewBag.Name = name;
            ViewBag.Author = author;
            ViewBag.PublishedYear = year;
            ViewBag.CategoryName = categoryName;

            if (zobrazPopis != null)
            {
                ViewBag.ZobrazPopis = zobrazPopis;
            }
            else
            {
                ViewBag.ZobrazPopis = false;
            }

            return View();
        }

        public ActionResult AddBook(string name, string categoryName, string author, int year)
        {
            KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);

            if (ModelState.IsValid)
            {   
                Book book = new Book();
                BookCategoryDao bookCategoryDao = new BookCategoryDao();
                IList<BookCategory> listCategory = new BookCategoryDao().GetAll();
                string fullNameCategory;
                string[] strsplit;
                fullNameCategory = String.Copy(categoryName);
                strsplit = fullNameCategory.Split(',');
                book.Category = bookCategoryDao.GetById(1); // default
                foreach (BookCategory obj in listCategory)
                {
                    foreach (string cat in strsplit)
                    {
                        if (String.Equals(cat, obj.Name))
                        {
                            book.Category = bookCategoryDao.GetByName(obj.Name);
                        }
                    }
                }

                //
                //book.Category.Name = String.Copy(categoryName);
                book.Name = String.Copy(name);
                book.Author = String.Copy(author);
                book.PublishedYear = year;
                book.Description = String.Copy(fullNameCategory);
                book.UserId = user.Id;
                book.RequestApproved = 0;
                book.TimeRequest = DataAccess.NHibernateHelper.get_UTCNow();
                book.TimeApproval = new DateTime(1905,5,11,11,0,0);
                BookDao bookDao = new BookDao();
                bookDao.Create(book);
                TempData["message-success"] = "Kniha byla uspesne pridana";
                // Send Email to Reader about his new book in list
                EmailHelper.SendMail(user.Email, "You reserved book",
                    "You reserved book:\n" + 
                    "Name of book: " + book.Name + "\n" +
                    "Author: " + book.Author + "\n" +
                    "Published Year: " + book.PublishedYear + "\n" +
                    "Type of Publication: " + book.Category.Name + "\n" +
                    "Time of Request: " + book.TimeRequest + "\n");

                KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
                KnihovnaRoleDao knihovnaRoleDao = new KnihovnaRoleDao();
                IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();
                foreach (KnihovnaUser userTemp in knihovnaUsers)
                {
                    if (userTemp.Role.Identificator == "knihovnik")
                    {
                        EmailHelper.SendMail(userTemp.Email, "User reserved book",
                            "Info for Librarian:" + userTemp.Name + " " + userTemp.Surname + "\n" +
                            "User Name: " + user.Name + ", Surname: " + user.Surname + " reserved book:\n" +
                            "Name of book: " + book.Name + "\n" +
                            "Author: " + book.Author + "\n" +
                            "Published Year: " + book.PublishedYear + "\n" +
                            "Type of Publication: " + book.Category.Name + "\n" +
                            "Time of Request: " + book.TimeRequest + "\n");
                    }
                }

            }
            else
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult Create()
        {
            BookCategoryDao bookCategoryDao = new BookCategoryDao();
            IList<BookCategory> categories = bookCategoryDao.GetAll();
            ViewBag.Categories = categories;

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "knihovnik")]
        public ActionResult Add(Book book, HttpPostedFileBase picture, int categoryId)
        {
            if (ModelState.IsValid)
            {
                if (picture != null)
                {
                    if (picture.ContentType == "image/jpeg" || picture.ContentType == "image/png")
                    {
                        Image image = Image.FromStream(picture.InputStream);
                        if (image.Height > 200 || image.Width > 200)
                        {
                            Image smallImage = ImageHelper.ScaleImage(image, 200, 200);
                            Bitmap b = new Bitmap(smallImage);
                            Guid guid = Guid.NewGuid();
                            string imageName = guid.ToString() + ".jpg";

                            b.Save(Server.MapPath("~/uploads/book/" + imageName), ImageFormat.Jpeg);

                            smallImage.Dispose();
                            b.Dispose();

                            book.ImageName = imageName;
                        }
                        else
                        {
                            picture.SaveAs(Server.MapPath("~/uploads/book/" + picture.FileName));
                        }
                    }
                }

                BookCategoryDao bookCategoryDao = new BookCategoryDao();
                BookCategory bookCategory = bookCategoryDao.GetById(categoryId);
                book.Category = bookCategory;
                BookDao bookDao = new BookDao();
                bookDao.Create(book);

                TempData["message-success"] = "Kniha byla uspesne pridana";
            }
            else
            {
                return View("Create", book);
            }
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult Edit(int id)
        {
            BookDao bookDao = new BookDao();
            BookCategoryDao bookCategoryDao = new BookCategoryDao();
            Book b = bookDao.GetById(id);

            ViewBag.Categories = bookCategoryDao.GetAll();

            return View(b);
        }

        [HttpPost]
        [Authorize(Roles = "knihovnik")]
        public ActionResult Update(Book book, HttpPostedFileBase picture, int categoryId)
        {
            try
            {
                BookDao bookDao = new BookDao();
                BookCategoryDao bookCategoryDao = new BookCategoryDao();

                BookCategory bookCategory = bookCategoryDao.GetById(categoryId);
                book.Category = bookCategory;

                if (picture != null)
                {
                    if (picture.ContentType == "image/jpeg" || picture.ContentType == "image/png")
                    {
                        Image image = Image.FromStream(picture.InputStream);
                        Guid guid = Guid.NewGuid();

                        string imageName = guid.ToString() + ".jpg";

                        if (image.Height > 200 || image.Width > 200)
                        {
                            Image smallImage = ImageHelper.ScaleImage(image, 200, 200);
                            Bitmap b = new Bitmap(smallImage);

                            b.Save(Server.MapPath("~/uploads/book/" + imageName), ImageFormat.Jpeg);

                            smallImage.Dispose();
                            b.Dispose();
                        }
                        else
                        {
                            picture.SaveAs(Server.MapPath("~/uploads/book/" + picture.FileName));
                        }

                        if (book.ImageName != null)
                        {
                            System.IO.File.Delete(Server.MapPath("~/uploads/book/" + book.ImageName));
                        }
                        book.ImageName = imageName;
                    }

                }
                if (book.RequestApproved == 1)
                {
                    book.TimeApproval = DataAccess.NHibernateHelper.get_UTCNow();
                }
                else
                {
                    book.TimeApproval = new DateTime(1905, 11, 5, 11, 0, 0);
                }
                bookDao.Update(book);

                TempData["message-success"] = "Kniha " + book.Name + " byla upravena.";

                //Send message if book was approved
                //KnihovnaUser user = new KnihovnaUserDao().GetByLogin(User.Identity.Name);
                KnihovnaUser user = new KnihovnaUserDao().GetById(book.UserId);
                if (book.RequestApproved > 0)
                {
                    EmailHelper.SendMail(user.Email, "Your reserved book was approved",
                        "You reserved book: IS APPROVED\n" +
                        "Name of book: " + book.Name + "\n" +
                        "Author: " + book.Author + "\n" +
                        "Published Year: " + book.PublishedYear + "\n" +
                        "Type of Publication: " + book.Category.Name + "\n" +
                        "Time of Request: " + book.TimeRequest + "\n");
                }

                KnihovnaUserDao knihovnaUserDao = new KnihovnaUserDao();
                KnihovnaRoleDao knihovnaRoleDao = new KnihovnaRoleDao();
                IList<KnihovnaUser> knihovnaUsers = knihovnaUserDao.GetAll();
                foreach (KnihovnaUser userTemp in knihovnaUsers)
                {
                    if (userTemp.Role.Identificator == "knihovnik")
                    {
                        EmailHelper.SendMail(userTemp.Email, "User reserved book was approved",
                            "Info for Librarian:" + userTemp.Name + " " + userTemp.Surname + "\n" +
                            "User Name: " + user.Name + ", Surname: " + user.Surname + " reserved book was approved:\n" +
                            "Name of book: " + book.Name + "\n" +
                            "Author: " + book.Author + "\n" +
                            "Published Year: " + book.PublishedYear + "\n" +
                            "Type of Publication: " + book.Category.Name + "\n" +
                            "Time of Request: " + book.TimeRequest + "\n");
                    }
                }

            }
            catch (Exception exception)
            {
                throw;
            }

            return RedirectToAction("Index", "Books");
        }

        [Authorize(Roles = "knihovnik")]
        public ActionResult Delete(int id)
        {
            try
            {
                BookDao bookDao = new BookDao();
                Book book = bookDao.GetById(id);
                if (book.ImageName != null)
                {
                    System.IO.File.Delete(Server.MapPath("~/uploads/book/" + book.ImageName));
                }

                bookDao.Delete(book);
                TempData["message-success"] = "Kniha " + book.Name + " byla smazána.";
            }
            catch (Exception exception)
            {
                throw;
            }
            return RedirectToAction("Index", "Books");
        }
    }
}