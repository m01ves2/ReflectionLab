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

                PrintType(t);
            }

        }

        public static void PrintType(Type type)
        {
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            Console.WriteLine("Methods:");
            foreach (var method in methods) {
                Console.WriteLine($"{method} : {method.DeclaringType}");

                var attributesData = method.GetCustomAttributesData();
                foreach (var attributeData in attributesData) {
                    Console.WriteLine(attributeData);
                }
            }

            Console.WriteLine("===============");

            var properties = type.GetProperties();
            Console.WriteLine("Properties:");
            foreach (var property in properties) {
                Console.Write($"{property.Name} : {property.PropertyType}");

                if (property.GetMethod is { } getter)
                    Console.Write($" | get: {FormatAccessor(getter)}");

                if (property.SetMethod is { } setter)
                    Console.Write($" | set: {FormatAccessor(setter)}");

                Console.WriteLine();
                //Console.WriteLine($"{property.SetMethod} - {property.SetMethod?.DeclaringType}");
            }

            Console.WriteLine("===============");
            var constructors = type.GetConstructors();
            foreach (var constructor in constructors) {
                Console.WriteLine($"{constructor}");
                var parameters = constructor.GetParameters();
                Console.WriteLine("Parameters: " + string.Join(", ", parameters));
            }


            var attributes = type.GetCustomAttributes();
            foreach (var attribute in attributes) {
                Console.WriteLine(attribute);
            }
        }

        private static string FormatAccessor(MethodInfo mi)
        {
            string modifier = "";
            if (mi.IsPublic)
                modifier += "public";
            else if (mi.IsPrivate)
                modifier += "private";
            else if (mi.IsAssembly)
                modifier += "internal";
            else if (mi.IsFamily)
                modifier += "protected";
            else if (mi.IsFamilyAndAssembly)
                modifier += "private protected";
            else if (mi.IsFamilyOrAssembly)
                modifier += "protected internal";

            if (mi.IsStatic)
                modifier += " static";

            return modifier;
        }
    }
}