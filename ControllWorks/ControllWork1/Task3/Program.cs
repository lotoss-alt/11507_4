namespace Task3
{
    class Program
    {
        public static void Main(string[] args)
        {
            string text = File.ReadAllText("text.txt");
            var result = text.Split(new[] {' ', '\n', '\r', '\t', '.', ',', '!', '?', ';', '-'}, 
                StringSplitOptions.RemoveEmptyEntries)
                .Where(word => word.StartsWith("a", StringComparison.OrdinalIgnoreCase) && word.Length > 3)
                .GroupBy(word => word, StringComparer.OrdinalIgnoreCase)
                .Select(group => new {Word = group.Key, Count = group.Count()})
                .OrderByDescending(item => item.Count)
                .Take(3);
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Word} - {item.Count}");
            }
        }
    }
}

