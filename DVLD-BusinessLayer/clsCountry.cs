using System;
using System.Collections.Generic;
using System.Data;
using DVLDDataAccessLayer;
namespace DVLDBusinessLayer
{
    public class clsCountry
    {

        public int CountryID {  get; set; }
        public string CountryName { get; set; }


        private clsCountry(int CountryID,string CountryName) 
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }

        public static DataTable GetAllCountries() 
        { 
        return clsCountryData.GetAllCountries();
        }

        public static clsCountry Find(int CountryID) 
        {
            string CountryName = "";

            if (clsCountryData.FindCountryByID(CountryID, ref CountryName))
            {
                return new clsCountry(CountryID,CountryName);
            }
            else 
            {
                return null;
            }

        }

    }
}
