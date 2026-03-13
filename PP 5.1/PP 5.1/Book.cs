using System;

namespace PP_5._1
{
    public class Book
    {
        public string title = "Неизвестно";
        public int pages;

        public void GetInfo()
        {
            Console.WriteLine($"Книга: {title}, страниц: {pages}");
        }

        public string GetInfoString()
        {
            return $"Книга: {title}, страниц: {pages}";
        }
    }
}