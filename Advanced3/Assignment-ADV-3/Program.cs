using Assignment_ADV_3.Part_01;
using System.Collections;

namespace Assignment_ADV_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Book> books = new List<Book>
            {
                new Book("978-013468599" , "Father Rich", new string[]{" Hazo"}, new DateTime(2001, 1 ,1) , 55.5m),
                new Book ("978-013466418" , "C# Advanced", new string[]{"mr:Aya"}, new DateTime(2008 , 9 , 19) , 59.5m),
                new Book ("978-013461245" , "C# Advanced", new string[]{"Jon Skeet"}, new DateTime(2002 , 5 , 12) , 49.99m),
                new Book("981-01207239250", " Karkeb" , new string [] {"Karken"}, new DateTime(2004,7,1), 75)
            };

            Console.WriteLine(" All Books");

            foreach (Book book in books)
                Console.WriteLine(book);

            /////////////////////////////// /////////////////////////////////////

            /// BookFunctionDeleget  -->  Func<Book,string>  اعمل كد (LibraryEngine) عشان دي تشتغل لازم كلاس


            //Console.WriteLine(" ------------ Tittle -------------- ");
            //BookFunctionDeleget TittleDeleget = BookFunction.GetTittle;
            //LibraryEngine.ProcessBooks(books, TittleDeleget);

            //Console.WriteLine(" ------------ Price -------------- ");
            //BookFunctionDeleget PriceDeleget = BookFunction.GetTittle;
            //LibraryEngine.ProcessBooks(books, PriceDeleget);

            //Console.WriteLine(" ------------ Authors -------------- ");
            //BookFunctionDeleget AuthorsDeleget = BookFunction.GetTittle;
            //LibraryEngine.ProcessBooks(books, AuthorsDeleget);

            //////////////////// Built in Deleget ///////////////////////////////

            /// عشان ملهوش لزمه BookFunctionDeleget يبقي مش لازم نعمل  Built in Deleget لو عملن ال 

            Console.WriteLine(" ------------ Tittle -------------- ");
            Func<Book,string> funcTittle = BookFunction.GetTittle;
            LibraryEngine.ProcessBooks(books, funcTittle);

            Console.WriteLine(" ------------ Price -------------- ");
            Func<Book, string> funcPrice = BookFunction.GetPrice;
            LibraryEngine.ProcessBooks(books, funcPrice);

            Console.WriteLine(" ------------ Authors -------------- ");
            Func<Book, string> funcAuthors = BookFunction.GetAuthors;
            LibraryEngine.ProcessBooks(books, funcAuthors);



        }
    }
}
