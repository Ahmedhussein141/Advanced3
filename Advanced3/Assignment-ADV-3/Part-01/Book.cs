using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ADV_3.Part_01
{

   // public delegate string BookFunctionDeleget (Book B);    
    public class Book
    {

        public string ISBN { get; set; }
        public string Tittle { get; set; }
        public string[] Authors { get; set; }
        public DateTime publicationDate { get; set; }
        public decimal Price { get; set; }


        public Book(string _iSBN, string _tittle, string[] _author, DateTime _publicationDate, decimal _price)
        {
            ISBN = _iSBN;
            Tittle = _tittle;
            Authors = _author;
            this.publicationDate = _publicationDate;
            Price = _price;
        }

        public override string ToString()
        {
            string authorsList = string.Join(", ", Authors);

            return $" ISBN = {ISBN} , Tittle = {Tittle} , Author =  {authorsList} , publication Date =  {publicationDate:yyyy-MM-dd} , Price {Price:C} ";
        }


    }
}
