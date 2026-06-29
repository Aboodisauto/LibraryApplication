using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    
    public static class clsSettings
    {
        public static string connectionString = ConfigurationManager.ConnectionStrings["connectionString1"].ConnectionString;
    }
}
