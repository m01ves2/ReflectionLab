using System.Reflection;
using System.Runtime.CompilerServices;

namespace ReflectionLab
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Type type = typeof(Book);
            var bookMethods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            Console.WriteLine("Methods:");
            foreach (var method in bookMethods) {
                Console.WriteLine($"{method} : {method.DeclaringType}");
            }

            Console.WriteLine("===============");
            
            var properties = type.GetProperties();
            Console.WriteLine("Properties:");
            foreach (var property in properties) {
                Console.Write($"{property.Name} : {property.PropertyType}" );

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

            Console.WriteLine("===============");
            //object? instance = Activator.CreateInstance(type, new object[] { "Dune" });
            object? instance = Activator.CreateInstance(type, "Dune");
            Console.WriteLine(instance);

            var constructorObject = type.GetConstructor(new[] { typeof(object) }) ?? throw new InvalidOperationException("Book(object) constructor not found.");
            var instanceObjectConstructor = constructorObject.Invoke(new object[] { "Dune" });
            Console.WriteLine(instanceObjectConstructor); // Title: [objectTitle]: Dune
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

