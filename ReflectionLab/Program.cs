namespace ReflectionLab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Type type = typeof(Book);
            var bookMethods = type.GetMethods();

            foreach (var method in bookMethods) {
                Console.WriteLine($"{method} - {method.DeclaringType}");
            }
        }
    }

}

