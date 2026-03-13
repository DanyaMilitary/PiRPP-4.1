using System;

namespace PP_5._2
{
    public class Student
    {
        public string name;
        public int age;

        public Student()
        {
            name = "Иван";
            age = 18;
        }

        public Student(string name) : this(name, 18)
        {
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {name}, Возраст: {age}");
        }

        public string GetInfoString()
        {
            return $"Имя: {name}, Возраст: {age}";
        }
    }
}