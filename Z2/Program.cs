using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z2
{
    internal class Program
    {
        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;
        static  bool CheckerResourses(int coffeeNeed, int milkNeed, int sugarNeed)
        {
            if (CheckerResourses(coffee >= coffeeNeed && milk >= milkNeed && sugar >= sugarNeed))
            {
                return true;
            }
            else
            {
                Console.WriteLine("Ресурсов для преготовления не хватает!");
                return false;
            }
        }
        static void MakeEcspresso()
        {
            if (CheckerResourses(1, 0, 0))
            {
                coffee -= 1;
                Console.WriteLine("Экспрессо готов");
            }
            else
            {
                Console.WriteLine("Не хватает ингридеентов (кофе отсутсвует)");
            }
        }
        static void MakeLatte()
        {
            if (CheckerResourses(1, 2, 0))
            {
                coffee -= 1;
                milk -= 2;
                Console.WriteLine("Латте приготовленно");
            }
            else
            {
                Console.WriteLine("Не хватает ингридеентов (кофе отсутсвует,молоко отстутсвует)");
            }
        }
        static void MakeCapuchino()
        {
            if (CheckerResourses(1, 1, 0))
            {
                coffee -= 1;
                milk -= 1;
                Console.WriteLine("Капучино приготовленно");
            }
            else
            {
                Console.WriteLine("Не хватает ингридеентов (кофе отсутсвует,молоко отстутсвует)");
            }
        }
        static void addSugar()
        {
                if (sugar > 0)
                {
                    sugar -= 1;
                    Console.WriteLine("Сахар добавлен");
                }
                else
                {
                    Console.WriteLine("Не хватает ингридеентов (сахар отсутсвует)");
                }
        }
            static void ShowResourses()
            {
            Console.WriteLine($"Остатки кофе {coffee}, остатки молока {milk}, остатки сахара{sugar}");
            }
        static void fuel()
        {
            Console.WriteLine("Выбирите какой ингредиент вы хотите пополнить");
            Console.WriteLine("1 - кофе, 2 - молоко, 3 - сахар")
            int resourse = Convert.ToInt32(Console.ReadLine())
            switch (resourse)
            {
                case "1":
            Console.WriteLine("Введите количество кофе");
            int coffePlus = Convert.ToInt32(Console.ReadLine());
            coffee = coffee + coffePlus;
                case "1":
                    Console.WriteLine("Введите количество молока");
            int milklus = Convert.ToInt32(Console.ReadLine());
            milk = milk + milkPlus;
                case "1":
                    Console.WriteLine("Введите количество кофе");
            int coffePlus = Convert.ToInt32(Console.ReadLine());
            coffee = coffee + coffePlus;
             }
        }

        }
        static void Main(string[] args)
        {
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
        }
    }
}
