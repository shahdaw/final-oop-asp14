using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibrarySystem;

namespace LibrarySystem
{
    abstract class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        protected Book[] borrowedBooks;

        protected int borrowIndex;

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;

            borrowedBooks = new Book[10];
            borrowIndex = 0;
        }

        public void BorrowBook(Book book)
        {
            if (borrowIndex < GetMaxBorrowLimit())
            {
                borrowedBooks[borrowIndex] = book;
                borrowIndex++;
                book.IsBorrowed = true;
                Library.TotalBorrowedBooks++;
            }
            else
            {
                Console.WriteLine("Cannot borrow more books!");
            }
        }

        public void ReturnBook(Book book)
        {
            for (int i = 0; i < borrowIndex; i++)
            {
                if (borrowedBooks[i] == book)
                {
                    borrowedBooks[i] = null;
                    book.IsBorrowed = false;
                    Library.TotalBorrowedBooks--;
                    break;
                }
            }
        }

        public int GetBorrowCount()
        {
            return borrowIndex;
        }

        public abstract int GetMaxBorrowLimit();

        public static bool operator >(Member m1, Member m2)
        {
            return m1.GetBorrowCount() > m2.GetBorrowCount();
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.GetBorrowCount() < m2.GetBorrowCount();
        }

        
        public static int operator +(Member m1, Member m2)
        {
            return m1.GetBorrowCount() + m2.GetBorrowCount();
        }
    }
}
