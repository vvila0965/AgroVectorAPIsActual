using System;
using System.Threading.Tasks;
using AgroVectorAPIs.Services;

namespace AgroVectorAPIs.Core
{
    public static class ExecutarServico
    {
        public static async Task RunAsync(string clientId, string clientSecret, string servidor, string endpoint, string caminhoArquivo, string planningModelCode, string execute, string wait)
        {

            var fetcher = new TokenFetcher(clientId, clientSecret, servidor);
            string? token = await fetcher.ObterAccessTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                var uploader = new UploadService();
                await uploader.EnviarCsvAsync(
                    servidor,
                    endpoint,
                    token,
                    caminhoArquivo,
                    planningModelCode,
                    execute,
                    wait);
            }
            else
            {
                Console.WriteLine("Erro ao obter token.");
            }




        }
    }
}
