using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobApplicationTracker.Practice
{
    public class Delegates
    {
        static Func<int, int> math = a => a + a; // has one prametar and return value <prametar , return type>
        static Action<string> print = a => Console.WriteLine($"welcome {a}"); // has one prametar and no return
        static Predicate<string> lenstring = a => a.Length >= 5; // return bool and has one prametar use for condtions
        static Comparison<int> compar = (a, b) => a.CompareTo(b); // compare two items of the same type <type of two items>
                                                                  // return int postive if a come first zero if equal negative b compe first 

       public static void check()
        {
            int x = math(5);
            print("Rana");
            Console.WriteLine(lenstring("hello") ? "greter or equal 5" : "less than 5 ");
            List<int> items = [5, 6, 7, 1, 2];
            items.Sort(compar);

        }





    }
}
