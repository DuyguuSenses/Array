using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                numbers.Add(i);

            }

            foreach (int i in numbers)

            {
                Console.WriteLine(i);
            }
            Console.ReadLine();

            Console.WriteLine("================================");

            Console.WriteLine("Diziye yeni eleman ekleyiniz");
            int newIndex = Convert.ToInt32(Console.ReadLine());

            numbers.Add((int)newIndex);

            numbers.Sort();
            numbers.Reverse();

            foreach (int i in numbers)

            {               
                Console.WriteLine(i);
            }
            Console.ReadLine();            
            
        }
        }
}
