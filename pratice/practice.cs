using System.Globalization;
namespace practice
{
    public class Program
    {

        public static List<int> NumbersWithOnlySevenOnce(int number)
        {

            List<int> ans = new();
            for (int i = 0; i <= number; i++)
            {
                int count = 0;
                int no = i;
                while (no > 0)
                {
                    int lastDigit = no % 10; // get last digit 
                    if (lastDigit == 7) count++;
                    no = no / 10;  // remove last digit
                }

                if (count == 1) ans.Add(i);

            }
            return ans;
        }

        public static int RemoveDuplicates(int[] nums)
        {
            int n = nums.Length;
            int r = 1;
            int l = 1;

            while (r < n)
            {
                if (nums[r] != nums[l - 1])
                {
                    nums[l] = nums[r];
                    l++;
                }
                r++;
            }

            return l;
        }

        static void Main898098(string[] args)
        {

            int[] gg = { 1, 2, 2, 3, 3, 4, 5, 5, 5, 5 };
            RemoveDuplicates(gg);

            foreach (var item in gg)
            {
                Console.Write(item + " ");
            }



        }
    }

}