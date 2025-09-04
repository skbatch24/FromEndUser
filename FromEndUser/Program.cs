using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FromEndUser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[5];
            Console.WriteLine("Enter yor elements");
            for (int i = 0; i < a.Length; i++)
            {
                
                a[i]=Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Array elements are");
            for(int i = 0;i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            }
            
        }
    }
}
