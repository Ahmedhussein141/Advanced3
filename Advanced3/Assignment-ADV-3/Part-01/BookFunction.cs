using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ADV_3.Part_01
{
    public class BookFunction
    {
        public static string GetTittle(Book B)
        {
            return B.Tittle;
        }

        public static string GetAuthors(Book B)
        {
          return  string.Join(", ", B.Authors);
        }

        public static string GetPrice(Book B)
        {
            return B.Price.ToString("C");
        }


    }
}
