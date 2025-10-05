using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DIO_AZURE_TRADUTOR;

public class ArticleTranslator
{
    private readonly string apiKey;
    private readonly string endpoint;

    public ArticleTranslator()
    {
        apiKey = Environment.GetEnvironmentVariable("AZURE_OPENAI_KEY")
                 ?? throw new InvalidOperationException("A chave AZURE_OPENAI_KEY não foi encontrada nas variáveis de ambiente.");

        endpoint = "https://xxxxxxx.azure.com/openai/deployments/gpt-4o-mini/chat/";
    }

    public async Task<string> TranslateTextAsync(string? text, string? targetLang)
    {
        // 🔹 Validação de entrada
        ArgumentException.ThrowIfNullOrEmpty(text, nameof(text));
        ArgumentException.ThrowIfNullOrEmpty(targetLang, nameof(targetLang));

        using var httpClient = new HttpClient();

        var payload = new
        {
            messages = new object[]
            {
                    new {
                        role = "system",
                        content = new object[]
                        {
                            new { type = "text", text = "Você atua como tradutor de textos" }
                        }
                    },
                    new {
                        role = "user",
                        content = new object[]
                        {
                            new { type = "text", text = $"traduza: {text} para o idioma {targetLang} e responda apenas com a tradução no formato markdown" }
                        }
                    }
            },
            temperature = 0.7,
            top_p = 0.95,
            max_tokens = 900
        };

        string jsonPayload = JsonSerializer.Serialize(payload);

        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
        {
            Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
        };

        request.Headers.Add("api-key", apiKey);

        // 🔹 Enviar requisição
        using HttpResponseMessage response = await httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            string errorBody = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Erro na requisição da API (Status: {(int)response.StatusCode}) — Detalhes: {errorBody}"
            );
        }

        string responseContent = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(responseContent))
            throw new InvalidOperationException("A resposta da API veio vazia.");

        using JsonDocument doc = JsonDocument.Parse(responseContent);

        // 🔹 Verificar estrutura JSON
        if (!doc.RootElement.TryGetProperty("choices", out JsonElement choicesElement) ||
            choicesElement.GetArrayLength() == 0)
        {
            throw new InvalidOperationException("Resposta inválida: campo 'choices' ausente ou vazio.");
        }

        JsonElement messageElement;
        try
        {
            messageElement = choicesElement[0].GetProperty("message");
        }
        catch
        {
            throw new InvalidOperationException("Resposta inválida: campo 'message' ausente em 'choices[0]'.");
        }

        if (!messageElement.TryGetProperty("content", out JsonElement contentElement))
            throw new InvalidOperationException("Resposta inválida: campo 'content' ausente em 'message'.");

        string? translation = contentElement.GetString();

        return string.IsNullOrWhiteSpace(translation)
            ? "(nenhum conteúdo retornado pela API)"
            : translation.Trim();
    }
}