using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ADV_3.Part_01
{
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> bList , Func<Book , string> bookFunctionDeleget)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(bookFunctionDeleget(B));
            }
        }
    }
}
