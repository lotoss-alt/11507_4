using System;

namespace Sahir
{
    class Program
    {
        static void Main()
        {
            string[] input = Console.ReadLine().Split();
            int n = int.Parse(input[0]);
            int m = int.Parse(input[1]);

            string[] building = new string[n];
            int topFloor = -1;

            for (int i = 0; i < n; i++)
            {
                building[i] = Console.ReadLine();

                if (topFloor == -1 && building[i].Contains('1'))
                {
                    topFloor = i;
                }
            }

            if (topFloor == -1)
            {
                Console.WriteLine(0);
                return;
            }

            int dpLeft = 0;
            int dpRight = 1000000;

            for (int i = n - 1; i > topFloor; i--)
            {
                int leftMost = building[i].IndexOf('1');
                int rightMost = building[i].LastIndexOf('1');

                int nextDpLeft, nextDpRight;

                if (leftMost == -1)
                {
                    nextDpLeft = Math.Min(dpLeft + 1, dpRight + m + 2);
                    nextDpRight = Math.Min(dpRight + 1, dpLeft + m + 2);
                }
                else
                {
                    nextDpLeft = Math.Min(dpLeft + 2 * rightMost + 1, dpRight + m + 2);
                    nextDpRight = Math.Min(dpRight + 2 * (m + 1 - leftMost) + 1, dpLeft + m + 2);
                }

                dpLeft = nextDpLeft;
                dpRight = nextDpRight;
            }

            int topLeftMost = building[topFloor].IndexOf('1');
            int topRightMost = building[topFloor].LastIndexOf('1');

            int ansFromLeft = dpLeft + topRightMost;
            int ansFromRight = dpRight + (m + 1 - topLeftMost);

            Console.WriteLine(Math.Min(ansFromLeft, ansFromRight));
        }
    }
}
