using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class Books
    {
        private static List<Book> books = null;
        private static int counter = 4;

        public static int Counter
        {
            get
            {
                return ++counter;
            }
        }
        public static List<Book> GetFakeList
        {
            get
            {
                if (books == null)
                {
                    books = new List<Book>();
                    books.Add(new Book() { Author = "Jan Novak", Name = "Kniha XYZ", Id = 1, PublishedYear = 2014 });
                    books.Add(new Book() { Author = "Petr Kos", Name = "Kniha Druha", Id = 2, PublishedYear = 2001 });
                    books.Add(new Book() { Author = "Josef Krtek", Name = "Kniha Treti", Id = 3, PublishedYear = 1999 });
                    books.Add(new Book() { Author = "Pavel Nos", Name = "Kniha Ctvrta", Id = 4, PublishedYear = 1859 });
                }
                return books;
            }
        }

        public static List<Book> GetBooksFromDb()
        {
            List<Book> books = new List<Book>();

            //SqlConnection connection = new SqlConnection("Server=tcp:zbynek.database.windows.net;Database=MVCStepanekTutorial2_db;User ID=zbvaculik@zbynek;Password=Xx1123581321;Trusted_Connection=False;Encrypt=True;");
            SqlConnection connection = new SqlConnection("Server=(localdb)\\ProjectsV12;Database=MVCStepanekTutorial2_db;Trusted_Connection=False;Encrypt=False;");

            connection.Open();

            SqlCommand command = new SqlCommand("SELECT * FROM book b join book_category c on b.category_id = c.id", connection);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    Book b = new Book();
                    b.Name = reader.GetString(1);
                    b.Author = reader.GetString(2);
                    //.....
                    b.Category = new BookCategory();
                    b.Category.Name = reader.GetString(8);

                    books.Add(b);
                }
            }
            connection.Close();

            return books;
        }
    }
}
