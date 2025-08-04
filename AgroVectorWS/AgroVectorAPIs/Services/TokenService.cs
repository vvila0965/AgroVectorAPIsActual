using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace AgroVectorAPIs.Services
{
    public class TokenService
    {
        private readonly HttpClient _httpClient;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _tokenUrl;

        public TokenService(string clientId, string clientSecret, string servidorBase)
        {
            _clientId = clientId;
            _clientSecret = clientSecret;
            _tokenUrl = $"{servidorBase.TrimEnd('/')}/api/oauth2/token";
            _httpClient = new HttpClient();
        }

        public async Task<string?> ObterTokenAsync()
        {
            try
            {
                var authString = $"{_clientId}:{_clientSecret}";
                var base64Auth = Convert.ToBase64String(Encoding.UTF8.GetBytes(authString));

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Auth);
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                });

                var response = await _httpClient.PostAsync(_tokenUrl, content);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<TokenResponse>(json);

                return result?.access_token;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter o token: {ex.Message}");
                return null;
            }
        }

        private class TokenResponse
        {
            public string? access_token { get; set; }
            public string? token_type { get; set; }
            public int expires_in { get; set; }
        }
    }
}
