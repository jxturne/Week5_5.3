namespace Week5_5._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            CountSteps(5);
        }

        /*Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, 
         * and an integer n, return true if n new flowers can be planted in the flowerbed without violating 
         * the no-adjacent-flowers rule and false otherwise. */
        static bool CanPlant(int[] n)
        {
            for (int i=0; i < n.Length; i++)
            {
                if (n[i] == 0)
                {
                    bool leftEmpty = (i == 0) || (n[i - 1] == 0);
                    bool rightEmpty = (i == n.Length - 1) || (n[i + 1] == 0);
                    if (leftEmpty && rightEmpty)
                    {
                        n[i] = 1; // Plant a flower here
                        return true; // Return true if we can plant at least one flower
                    }
                }
            }
            return false; // Return false if we cannot plant any flowers

        }
        static int CountSteps(int n)
        {
            if (n <= 1) return n;
            return CountSteps(n - 1) + CountSteps(n - 2);
        }
    }
}
