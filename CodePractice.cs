using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;

namespace temppracticefunctions
{

    public class Program
    {
        public static List<int> ReturnStartingWith1(List<int> numbers)
        {
            List<int> ans = new();
            foreach(var item in numbers)
            {
                int number = item;
                int original = item;
                while(number > 0)
                {
                    if (number == 1) ans.Add(original);
                    number = number / 10;
                }
            }
            return ans;
        }

        public static List<int> Contains3(List<int> numbers)
        {
            List<int> ans = new();

            foreach (var num in numbers)
            {
                int item = num;
                int original = num;
                while (item > 0)
                {
                    if (item % 10 == 3)
                    {
                        ans.Add(original);
                        break;                     
                    }
                    item = item / 10;
                } 
            }
            return ans;
        }

        static async Task Maine4e4()
        {
            List<int> _list = new() { 000000003,223223232,333333333};
            List<int> ans = Contains3(_list);
            foreach (var item in ans)
            {
                Console.WriteLine(item);
            }
        }
    }
    
}

