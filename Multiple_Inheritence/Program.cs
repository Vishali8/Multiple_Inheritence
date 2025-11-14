using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiple_Inheritence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MultipleInheritenceTest obj = new MultipleInheritenceTest();
            obj.Test();
            IInterface1 interface1 = obj;
            interface1.Show();
            ((IInterface2)obj).Show();
            Console.ReadKey();
        }
    }

    public interface IInterface1
    {
        void Show();
        void Test();
    }

    public interface IInterface2
    {
        void Show();
        void Test();
    }

    public class MultipleInheritenceTest : IInterface1, IInterface2
    {
        public void Test()
        {
            Console.WriteLine("Test method is implemented in child class");
        }
        void IInterface1.Show()
        {
            Console.WriteLine("Interface1 Show method is implemented in child class");
        }
        void IInterface2.Show()
        {
            Console.WriteLine("Interface2 show method is implemented in child class");
        }
    }
}
