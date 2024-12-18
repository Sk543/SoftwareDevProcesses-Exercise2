using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADSPortEx2
{
    internal class Program
    {
        // Entry point of the application
        static void Main(string[] args)
        {
            AVLTree<Film> tree = new AVLTree<Film>(); // Initialize an AVL tree for storing films
            bool exit = false;

            while (!exit)
            {
                // Display menu options to the user
                Console.WriteLine("Select an option:");
                Console.WriteLine("1. Add film to tree");
                Console.WriteLine("2. Display films (InOrder)");
                Console.WriteLine("3. Display films (PreOrder)");
                Console.WriteLine("4. Display films (PostOrder)");
                Console.WriteLine("5. Display tree height");
                Console.WriteLine("6. Display tree count");
                Console.WriteLine("7. Update a film");
                Console.WriteLine("8. Remove a film");
                Console.WriteLine("9. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                // Handle user input for the menu
                switch (choice)
                {
                    case "1":
                        AddFilm(tree);
                        break;

                    case "2":
                        DisplayInOrder(tree);
                        break;

                    case "3":
                        DisplayPreOrder(tree);
                        break;

                    case "4":
                        DisplayPostOrder(tree);
                        break;

                    case "5":
                        DisplayHeight(tree);
                        break;

                    case "6":
                        DisplayCount(tree);
                        break;

                    case "7":
                        UpdateFilm(tree);
                        break;

                    case "8":
                        RemoveFilm(tree);
                        break;

                    case "9":
                        Console.WriteLine("Exiting program.");
                        exit = true; // Exit the program
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again."); // Handle invalid input
                        break;
                }
            }
        }

        // Method to add a new film to the AVL tree
        static void AddFilm(AVLTree<Film> tree)
        {
            Console.Write("Enter film title: ");
            string title = Console.ReadLine();
            Console.Write("Enter director: ");
            string director = Console.ReadLine();
            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            tree.InsertItem(new Film(title, director, quantity));
            Console.WriteLine("Film added successfully.");
        }

        // Method to display films in InOrder traversal
        static void DisplayInOrder(AVLTree<Film> tree)
        {
            Console.WriteLine("Films (InOrder):");
            Console.WriteLine(tree.GetInOrder());
        }

        // Method to display films in PreOrder traversal
        static void DisplayPreOrder(AVLTree<Film> tree)
        {
            Console.WriteLine("Films (PreOrder):");
            Console.WriteLine(tree.GetPreOrder());
        }

        // Method to display films in PostOrder traversal
        static void DisplayPostOrder(AVLTree<Film> tree)
        {
            Console.WriteLine("Films (PostOrder):");
            Console.WriteLine(tree.GetPostOrder());
        }

        // Method to display the height of the tree
        static void DisplayHeight(AVLTree<Film> tree)
        {
            Console.WriteLine("Tree height: " + tree.Height());
        }

        // Method to display the total number of films in the tree
        static void DisplayCount(AVLTree<Film> tree)
        {
            Console.WriteLine("Tree count: " + tree.Count());
        }

        // Method to update an existing film in the tree
        static void UpdateFilm(AVLTree<Film> tree)
        {
            Console.Write("Enter the title of the film to update: ");
            string title = Console.ReadLine();
            Console.Write("Enter new director: ");
            string director = Console.ReadLine();
            Console.Write("Enter new quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Film updatedFilm = new Film(title, director, quantity);
            tree.Update(updatedFilm);
            Console.WriteLine("Film updated successfully.");
        }

        // Method to remove a film from the tree
        static void RemoveFilm(AVLTree<Film> tree)
        {
            Console.Write("Enter the title of the film to remove: ");
            string title = Console.ReadLine();

            Film filmToRemove = new Film(title, null, 0); // Title is used for comparison
            tree.RemoveItem(filmToRemove);
            Console.WriteLine("Film removed successfully.");
        }
    }
}
