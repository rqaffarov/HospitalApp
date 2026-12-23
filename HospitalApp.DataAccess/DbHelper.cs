using System.Configuration;

namespace HospitalApp.DataAccess
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["HospitalConn"].ConnectionString; }
        }
    }
}