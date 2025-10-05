using Azure;
using Azure.AI.DocumentIntelligence;
using Azure.Core;
using System.Text.RegularExpressions;
namespace Validator_Documentos;

public class CreditCardValidator
{
    private readonly DocumentIntelligenceClient _documentClient;

    public CreditCardValidator(string endpoint, string apiKey)
    {
        // Inicializa o cliente DocumentIntelligence com as credenciais
        var credential = new AzureKeyCredential(apiKey);
        _documentClient = new DocumentIntelligenceClient(new Uri(endpoint), credential);
    }

    private bool ValidateCardNumber(string cardNumber)
    {
        // Valida o formato do número do cartão de crédito
        var cleanCardNumber = cardNumber.Replace(" ", "");
        return cleanCardNumber.Length >= 10 && cleanCardNumber.All(char.IsDigit);
    }

    private bool ValidateExpirationDate(string expirationDate)
    {
        // Valida o formato da data de expiração do cartão de crédito (MM/YY)
        var pattern = @"^(0[1-9]|1[0-2])/\d{2}$";
        return Regex.IsMatch(expirationDate, pattern);
    }

    public async Task<ValidationResult> ValidateCardInfoAsync(CreditCardInfo cardInfo)
    {
        // Valida as informações do cartão de crédito
        if (string.IsNullOrEmpty(cardInfo.CardNumber) || string.IsNullOrEmpty(cardInfo.ExpirationDate))
        {
            Console.WriteLine("Número do cartão ou data de expiração não fornecidos.");
            return new ValidationResult { IsValid = false };
        }

        bool isValid = ValidateCardNumber(cardInfo.CardNumber) && ValidateExpirationDate(cardInfo.ExpirationDate);
        return new ValidationResult { IsValid = isValid };
    }

    public async Task<CreditCardInfo?> DetectCreditCardInfoFromUrlAsync(string cardUrl)
    {
        // Detecta as informações do cartão a partir da URL da imagem
        try
        {
            //var operation = _documentClient.StartAnalyzeDocumentFromUri("prebuilt-creditCard", new Uri(cardUrl));
            var operation = _documentClient.AnalyzeDocumentAsync(new WaitUntil(), new AnalyzeDocumentOptions("prebuilt-creditCard", new Uri(cardUrl)),new CancellationToken()) ?? null;

            var result = await operation.Result();
            
            
            foreach (var document in result.Value.Documents)
            {
                var fields = document.Fields;
                return new CreditCardInfo
                {
                    CardName = fields.TryGetValue("CardHolderName", out var cardName) ? cardName.Content.ToString() : string.Empty,
                    CardNumber = fields.TryGetValue("CardNumber", out var cardNumber) ? cardNumber.Content.ToString().Replace(" ", "") : string.Empty,
                    ExpirationDate = fields.TryGetValue("ExpirationDate", out var expirationDate) ? expirationDate.Content.ToString() : string.Empty,
                    BankName = fields.TryGetValue("IssuingBank", out var bankName) ? bankName.Content.ToString() : string.Empty
                };
            }

            return null; // Nenhum documento encontrado
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro na detecção de cartão: {ex.Message}");
            return null;
        }
    }
}

public class CreditCardInfo
{
    public string CardName { get; set; }
    public string CardNumber { get; set; }
    public string ExpirationDate { get; set; }
    public string BankName { get; set; }
}

public class ValidationResult
{
    public bool IsValid { get; set; }
}
