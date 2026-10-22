using System;
using System.Configuration;
namespace DVLDDataAccessLayer
{
    internal class clsDataAccessSettings
    {
        //public static string ConnectionString = "Server=.;Database=DVLD;Integrated Security=True;TrustServerCertificate=True;";
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["MyDBConnection"].ConnectionString;

    }
}
