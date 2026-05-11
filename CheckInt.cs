using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba9_with6laba
{
    internal class CheckInt
    {
        public static double ReadDouble()
        {
            while (true)
            {
                string input = Console.ReadLine();

                try
                {
                    double result = Convert.ToDouble(input);
                    return result;
                }
                catch (Exception e)
                {
                    Console.WriteLine("Ошибка! Введите число!! \n {0}",
                        e.Message);
                }
            }
        }

    }
}
