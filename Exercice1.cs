using System;

namespace AC06AhoraSi
{
    public class Program
    {

        public static void Main()
        {
            //Constantes:
            const string MSG_INPUT1 = "Enter the first integer:";
            const string MSG_INPUT2 = "Enter the second integer:";
            const string MSG_RESULT = "The sum is:";

            //Variables:
            int num1, num2, sum;

            //Codigo
            Console.WriteLine(MSG_INPUT1);
            num1 = Int32.Parse((Console.ReadLine()));
            Console.WriteLine(MSG_INPUT2);
            num2 = Int32.Parse((Console.ReadLine()));
            sum = num1 + num2;
            Console.WriteLine(MSG_RESULT + sum);
        }
    }
}ç