using System.Text;

namespace DIO_AZURE_TRADUTOR;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Tradutor Azure OpenAI ===");
        Console.Write("Digite o texto para traduzir: ");
        string texto = Console.ReadLine() ?? string.Empty;

        Console.Write("Digite o idioma de destino (ex: inglês, espanhol, francês...): ");
        string idioma = Console.ReadLine() ?? "inglês";

        var translator = new ArticleTranslator();
        try
        {
            string traducao = await translator.TranslateTextAsync(texto, idioma);
            Console.WriteLine("\n--- Tradução ---");
            Console.WriteLine(traducao);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nErro: {ex.Message}");
        }
    }
}
