using System;
using System.Threading.Tasks;

namespace AgroVectorAPIs.Core
{
    public static class ExecutarTokenFlow
    {
        public static async Task RunAsync(string clientId, string clientSecret, string servidor)
        {

            var fetcher = new TokenFetcher(clientId, clientSecret, servidor);
            string? token = await fetcher.ObterAccessTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine("Token obtido com sucesso:");
                Console.WriteLine(token);

                // Aqui você pode usar o token em outras chamadas
            }
            else
            {
                Console.WriteLine("Falha ao obter token.");
            }
        }
    }
}
