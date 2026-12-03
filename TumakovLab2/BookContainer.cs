using System;
using TumakovLab2;

namespace TumakovLab2
{
    public delegate int BookCompare(Book left, Book right);

    public class BookContainer
    {
        private Book[] _books;
        private int _count;

        public BookContainer(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentException("Ёмкость не может быть отрицательной.");
            }
            else
            {
                _books = new Book[capacity];
                _count = 0;
            }
        }

        public BookContainer()
            : this(10)
        {
        }

        public int Count
        {
            get
            {
                return _count;
            }
        }

        public void Add(Book book)
        {
            if (book == null)
            {
                throw new ArgumentException("Книга не может быть null.");
            }
            else if (_count >= _books.Length)
            {
                Array.Resize(ref _books, _books.Length * 2);
                _books[_count] = book;
                _count++;
            }
            else
            {
                _books[_count] = book;
                _count++;
            }
        }

        public void Sort(BookCompare compare)
        {
            if (compare == null)
            {
                throw new ArgumentException("Делегат сравнения не может быть null.");
            }
            else
            {
                for (int i = 0; i < _count - 1; i++)
                {
                    for (int j = 0; j < _count - 1 - i; j++)
                    {
                        if (compare(_books[j], _books[j + 1]) > 0)
                        {
                            Book temp = _books[j];
                            _books[j] = _books[j + 1];
                            _books[j + 1] = temp;
                        }
                    }
                }
            }
        }

        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new IndexOutOfRangeException("Неверный индекс.");
                }
                else
                {
                    return _books[index];
                }
            }
        }

        public void Print()
        {
            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine(_books[i]);
            }
        }
    }
}