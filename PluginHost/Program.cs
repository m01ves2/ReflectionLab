using PluginContracts;
using System.Reflection;

namespace PluginHost
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length != 2) {
                Console.WriteLine("Usage: PluginHost <path-to-dll> <path-to-csv>");
                return;
            }
            string dllPath = args[0];
            Console.WriteLine(dllPath);
            Console.WriteLine($"File exists: {File.Exists(dllPath)}");

            string fileName = args[1];
            Console.WriteLine(fileName);
            Console.WriteLine($"File to import exists: {File.Exists(fileName)}");

            Assembly asm = Assembly.LoadFrom(dllPath);
            // получаем все типы из сборки dllPath
            Type[] types = asm.GetTypes();
            Type catalogImporterType = null;
            foreach (Type type in types) {
                if (type.IsAbstract) {
                    continue;
                }

                if (type.GetInterfaces().Contains(typeof(ICatalogImporter))) {
                    catalogImporterType = type;
                }
            }

            if (catalogImporterType == null) {
                Console.WriteLine("Error: There is no proper plugins to import file");
                return;
            }

            if (Activator.CreateInstance(catalogImporterType) is not ICatalogImporter importer) {
                Console.WriteLine("Error: Could not create a catalog importer.");
                return;
            }

            var importMethod = importer.Import;
            importMethod.Invoke(fileName);

        }
    }
}