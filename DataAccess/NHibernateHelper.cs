using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using NHibernate;
using NHibernate.Cfg;

namespace DataAccess
{
    public class NHibernateHelper
    {
        private static ISessionFactory _factory;

        public static ISession Session
        {
            get
            {
                if (_factory == null)
                {
                    var cfg = new Configuration();
                    //var configurationPath = HttpContext.Current.Server.MapPath(@"~\..\MVC_Stepanek_Tutorial2\hibernate.cfg.xml");
                    //cfg.Configure(configurationPath);
                    //var employeeConfigurationFile = HttpContext.Current.Server.MapPath(@"~\Mapping\BookCategory.hbm.xml");
                    //cfg.AddFile(employeeConfigurationFile);
                    var confPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hibernate.cfg.xml");
                    cfg.Configure(confPath);
                    var dataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\DataAccess\Mapping\BookCategory.hbm.xml");
                    cfg.AddFile(dataFile);
                    var dataFile2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\DataAccess\Mapping\Book.hbm.xml");
                    cfg.AddFile(dataFile2);
                    var dataFile3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\DataAccess\Mapping\KnihovnaRole.hbm.xml");
                    cfg.AddFile(dataFile3);
                    var dataFile4 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\DataAccess\Mapping\KnihovnaUser.hbm.xml");
                    cfg.AddFile(dataFile4);
                    var dataFile5 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\DataAccess\Mapping\BookPathRemote.hbm.xml");
                    cfg.AddFile(dataFile5);
                    _factory = cfg.BuildSessionFactory();
                }
                return _factory.OpenSession();
            }
        }

        public static DateTime get_UTCNow()
        {
            DateTime UTCNow = DateTime.UtcNow;
            int year = UTCNow.Year;
            int month = UTCNow.Month;
            int day = UTCNow.Day;
            int hour = UTCNow.Hour;
            int min = UTCNow.Minute;
            int sec = UTCNow.Second;
            DateTime datetime = new DateTime(year, month, day, hour, min, sec);
            return datetime;
        }

    }
}
