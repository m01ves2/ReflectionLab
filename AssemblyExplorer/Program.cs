using System.Reflection;

namespace AssemblyExplorer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length == 0) {
                Console.WriteLine("Usage: AssemblyExplorer <path-to-dll>");
                return;
            }

            string dllPath = args[0];
            Console.WriteLine(dllPath);
            Console.WriteLine($"File exists: {File.Exists(dllPath)}");

            Assembly asm = Assembly.LoadFrom(dllPath);
            Console.WriteLine(asm.FullName);

            // получаем все типы из сборки DemoLibrary.dll
            Type[] types = asm.GetTypes();
            foreach (Type t in types) {
                Console.WriteLine(t.FullName);
            }
        }
     
    }
}