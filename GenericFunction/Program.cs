using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericFunction
{
    class MyClass
    {
        internal void Display<T>(T a)
        {
            Console.WriteLine(a);
        }

        internal void Add<T>(T a,T b)
        {
            Console.WriteLine("value of a is:" + a);
            Console.WriteLine("value of b is:" + b);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            obj.Display<int>(150);
            obj.Display<string>("Hello");
            obj.Display<double>(3.14);
            obj.Display<bool>(true);
            obj.Add<int>(60, 80);
            obj.Add<string>("Hello", "World");
            obj.Add<double>(3.14, 22.7);
            obj.Add<bool>(true, false);
        }
    }
}
