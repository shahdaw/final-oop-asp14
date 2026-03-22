using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    class Library : IFineCalculator
    {
        Book[] books;
        Member[] members;
        Transaction[] transactions;

        int bookIndex = 0;
        int memberIndex = 0;
        int transactionIndex = 0;

        public static int TotalBorrowedBooks = 0;

        public Library(int bSize, int mSize, int tSize)
        {
            books = new Book[bSize];
            members = new Member[mSize];
            transactions = new Transaction[tSize];
        }

        public void AddBook(Book b)
        {
            books[bookIndex++] = b;
        }

        public void AddMember(Member m)
        {
            members[memberIndex++] = m;
        }

        public Book FindBook(int id)
        {
            foreach (var b in books)
            {
                if (b != null && b.Id == id)
                    return b;
            }
            return null;
        }

        public Member FindMember(int id)
        {
            foreach (var m in members)
            {
                if (m != null && m.Id == id)
                    return m;
            }
            return null;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null && !b.IsBorrowed)
            {
                m.BorrowBook(b);

                transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Borrow);
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member m = FindMember(memberId);
            Book b = FindBook(bookId);

            if (m != null && b != null)
            {
                m.ReturnBook(b);

                double fine = CalculateFine(daysLate);
                Console.WriteLine("Fine = " + fine);

                transactions[transactionIndex++] =
                    new Transaction(transactionIndex, b.Title, m.Name, TransactionType.Return);
            }
        }

        public void PrintTransactions()
        {
            foreach (var t in transactions)
            {
                if (t != null)
                    t.Display();
            }
        }

        public double CalculateFine(int daysLate)
        {
            return daysLate * 1.5;
        }
    }
}
