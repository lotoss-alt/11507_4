namespace Tasks1
{
    // 1
    class Program
    {
        static void Main(string[] args)
        {
                int[] intArray = { 5, 2, 8, 1, 9, 3 };
                int minInt = Utils.FindMin(intArray);
                Console.WriteLine($"Минимум в целочисленном массиве: {minInt}");
                
                double[] doubleArray = { 3.14, 2.71, 1.41, 2.58, 0.99 };
                double minDouble = Utils.FindMin(doubleArray);
                Console.WriteLine($"Минимум в массиве double: {minDouble}");
        }
    }

    public static class Utils
    {
        public static T FindMin<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length == 0)
            {
                throw new ArgumentException("массив не может быть пустым");
            }
            T min = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i].CompareTo(min) < 0)
                {
                    min = array[i];
                }
            }
            return min;
        }
        
    }
}
