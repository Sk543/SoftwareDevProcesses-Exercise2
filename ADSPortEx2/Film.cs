using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx2
{
    //Film class implementation for Assessed Exercise 2


    class Film : IComparable
    {
        //properties for storing film details
        public string Title { get; set; }
        public string Director { get; set; }
        public int Quantity { get; set; }

        // Constructor to initialize the film object with title, director, and quantity.
        public Film(string title, string director, int quantity)
        {
            Title = title;
            Director = director;
            Quantity = quantity;
        }

        // Compares the current film object with another objec for sorting and ordering
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            // cast the object to a film
            Film otherFilm = obj as Film;
            if (otherFilm == null)
            {
                // Throws an exception if the object being compared is not a film
                throw new ArgumentException("Object is not a Film");
            }
            return CompareToHelper(otherFilm);
        }

        // Helper for comparing two film objects by their title
        private int CompareToHelper(Film otherFilm)
        {
            return Title.CompareTo(otherFilm.Title); // Compare by title
        }
    } // End of Class
}