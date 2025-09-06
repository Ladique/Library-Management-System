using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace libraryManagement
{
    public class Book
    {
        public string Title { get; set; }
        public bool isCheckedOut { get; set; }
    }
    public class User
    {
        public string Name { get; set; }
        public List<Book> borrowedBooks { get; set; } = new List<Book>();
    }
    internal class Program
    {
        private const int maxBooks = 100;
        private List<Book> books = new List<Book>();
        private User currentUser;

        


        public void addBook()
        {
            if (books.Count >= maxBooks)
            {
                Console.WriteLine("Library is full. Cannot add more books.");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Enter the name(s) of the book(s) to add. Separate each by a comma:");
            string bookTitles = Console.ReadLine();
            var titles = bookTitles.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(title => title.Trim()).ToList();
            int addedCount = 0;
            foreach (var title in titles)
            {
                if (books.Count < maxBooks)
                {
                    books.Add(new Book { Title = title, isCheckedOut = false });
                    addedCount++;
                }
                else
                {
                    Console.WriteLine("Library is full. Cannot add more books.");
                    break;
                }
                Console.WriteLine($"{addedCount} book(s) added successfully");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
        public void viewBooks()
        {
            Console.WriteLine("Books in the library:");
            if (books.Count == 0)
            {
                Console.WriteLine("No books available.");
            }
            else
            {
                for (int i = 0; i < books.Count; i++)
                {
                    string status = books[i].isCheckedOut ? "Checked Out" : "Available";
                    Console.WriteLine($"{i + 1}. {books[i].Title} - {status}");
                }
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public void borrowBook()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available to borrow.");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            if (currentUser.borrowedBooks.Count >= 3){
                Console.WriteLine("You have reached the limit on borrowing");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Enter the number of the book to borrow:");
            if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= books.Count)
            {
                var book = books[bookNumber - 1];
                if (book.isCheckedOut)
                {
                    Console.WriteLine("Book is already checked out");
                }
                else
                {
                    book.isCheckedOut = true;
                    currentUser .borrowedBooks.Add(book);
                    Console.WriteLine("Book borrowed successfully.");
                }
            }
            else
            {
                Console.WriteLine("Invalid book number.");
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public void returnBook()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available to return.");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Enter the number of the book to return:");
            if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= books.Count)
            {
                if (!books[bookNumber - 1].isCheckedOut)
                {
                    Console.WriteLine("Book is not checked out.");
                }
                else
                {
                    books[bookNumber - 1].isCheckedOut = false;
                    Console.WriteLine("Book returned successfully.");
                }
            }
            else
            {
                Console.WriteLine("Invalid book number.");
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public void deleteBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("No books available to delete.");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                return;
            }
            Console.WriteLine("Enter the number of the book to delete:");
            if (int.TryParse(Console.ReadLine(), out int bookNumber) && bookNumber > 0 && bookNumber <= books.Count)
            {
                books.RemoveAt(bookNumber - 1);
                Console.WriteLine("Book deleted successfully.");
            }
            else
            {
                Console.WriteLine("Invalid book number.");
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public void searchBooks()
        {
            Console.WriteLine("Enter the name of the book to search:");
            string searchQuery = Console.ReadLine();
            bool found = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.IndexOf(searchQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string status = books[i].isCheckedOut ? "Checked Out" : "Available";
                    Console.WriteLine($"{i + 1}. {books[i].Title} - {status}");
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No books found matching the search query.");
            }
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
        public void exit()
        {
            Environment.Exit(0);
        }

        public static void Main(string[] args)
        {
            Program library = new Program();
            const string managerPassword = "admin123";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("What is your role?");
                Console.WriteLine("1. Manager");
                Console.WriteLine("2. User");
                Console.WriteLine("Enter your choice:");
                int roleChoice;
                if (!int.TryParse(Console.ReadLine(), out roleChoice) || (roleChoice != 1 && roleChoice != 2))
                {
                    Console.WriteLine("Invalid input. Please enter 1 or 2.");
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    continue;
                }
                if (roleChoice == 1)
                {
                    Console.WriteLine("Enter manager password:");
                    string inputPassword = Console.ReadLine();
                    if (inputPassword != managerPassword)
                    {
                        Console.WriteLine("Incorrect password. Access denied.");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        continue;
                    }
                }
                if (roleChoice == 2)
                {
                    Console.WriteLine("Enter your name");
                    string userName = Console.ReadLine();
                    library.currentUser = new User { Name = userName };
                }
                
                while (true)
                {
                    Console.Clear();
                    if (roleChoice == 1)
                    {
                        Console.WriteLine("1. Add Book");
                        Console.WriteLine("2. View Books");
                        Console.WriteLine("3. Search Books");
                        Console.WriteLine("4. Delete Books");
                        Console.WriteLine("5. Exit");
                        int choice;
                        if (!int.TryParse(Console.ReadLine(), out choice))
                        {
                            Console.WriteLine("Invalid input. Please enter a number.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.ReadLine();
                            continue;
                        }

                            switch (choice)
                        {
                            case 1:
                                library.addBook();
                                break;
                            case 2:
                                library.viewBooks();
                                break;
                            case 3:
                                library.searchBooks();
                                break;
                            case 4:
                                library.deleteBooks();
                                break;
                            case 5:
                                Environment.Exit(0);
                                break;
                            default:
                                Console.WriteLine("Invalid choice");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("1. View Books");
                        Console.WriteLine("2. Search Books");
                        Console.WriteLine("3. Borrow Books");
                        Console.WriteLine("4. Return Books");
                        Console.WriteLine("5. Exit");
                        int choice;
                        if (!int.TryParse(Console.ReadLine(), out choice))
                        {
                            Console.WriteLine("Invalid input. Please enter a number.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.ReadLine();
                            continue;
                        }

                        switch (choice)
                        {
                            case 1:
                                library.viewBooks();
                                break;
                            case 2:
                                library.searchBooks();
                                break;
                            case 3:
                                library.borrowBook();
                                break;
                            case 4:
                                library.returnBook();
                                break;
                            case 5:
                                Environment.Exit(0);
                                break;
                            default:
                                Console.WriteLine("Invalid choice");
                                break;
                        }
                    }
                }
                
            }

        }
    }
}


