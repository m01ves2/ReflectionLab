using PluginContracts;

namespace CsvImporterPlugin
{
    public class CsvCatalogImporter : ICatalogImporter
    {
        public void Import(string fileName)
        {
            Console.WriteLine($"Importing {fileName}:");    
            var strings = File.ReadAllLines(fileName);
            foreach (var s in strings) {
                Console.WriteLine(s);
            }
        }
    }
}
