using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


  internal class Program
  {

    static Func<int, int> SquareDelegate = SquareMethod;

    static int SquareMethod(int x)
    {
        return x * x;
    }
    static void Main(string[] args)
      {
        int Result = SquareDelegate(5);
        Console.WriteLine($"The result is {Result}");

        Console.ReadKey();
    }

  }

