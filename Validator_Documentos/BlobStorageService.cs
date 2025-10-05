using Azure.Storage.Blobs;
using System;
using System.IO;
using System.Threading.Tasks;


namespace Validator_Documentos;
public class BlobStorageService
{
    private readonly string connectionString;
    private readonly string containerName;

    public BlobStorageService(string connectionString, string containerName)
    {
        // Inicializa com a string de conexão do Blob Storage e o nome do container
        this.connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString), "A string de conexão não pode ser null.");
        this.containerName = containerName ?? throw new ArgumentNullException(nameof(containerName), "O nome do container não pode ser null.");
    }

    public async Task<string?> UploadBlobAsync(string filePath, string fileName)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentException("O caminho do arquivo não pode ser null ou vazio.", nameof(filePath));
        if (string.IsNullOrEmpty(fileName))
            throw new ArgumentException("O nome do arquivo não pode ser null ou vazio.", nameof(fileName));

        try
        {
            // Cria um cliente para o Blob Storage
            var blobServiceClient = new BlobServiceClient(connectionString);
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = blobContainerClient.GetBlobClient(fileName);

            // Verifica se o container existe antes de fazer o upload
            if (!await blobContainerClient.ExistsAsync())
            {
                Console.WriteLine("O container não existe.");
                return null;
            }

            // Faz o upload do arquivo
            using (var fileStream = File.OpenRead(filePath))
            {
                await blobClient.UploadAsync(fileStream, overwrite: true);
            }

            // Retorna a URL do blob armazenado
            return blobClient.Uri.ToString();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro no upload para Blob Storage: {ex.Message}");
            return null;
        }
    }
}
