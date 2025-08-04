using System.Threading.Tasks;
using AgroVectorAPIs.Services;

namespace AgroVectorAPIs.Core
{
    public class TokenFetcher
    {
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _servidor;

        public TokenFetcher(string clientId, string clientSecret, string servidor)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _servidor = servidor;
        }

        public async Task<string?> ObterAccessTokenAsync()
        {
            var tokenService = new TokenService(_clientId, _clientSecret, _servidor);
            return await tokenService.ObterTokenAsync();
        }
    }
}
