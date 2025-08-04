using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace AgroVectorAPIs.Services
{
    public class UploadService
    {
        public async Task EnviarCsvAsync(
            string servidorBase,
            string endpointRelativo,
            string token,
            string caminhoArquivo,
            string planningModelCode,
            string execute,
            string wait)
        {
            var url = $"{servidorBase.TrimEnd('/')}/{endpointRelativo.TrimStart('/')}";

            using var httpClient = new HttpClient();
            using var form = new MultipartFormDataContent();

            if (!File.Exists(caminhoArquivo))
            {
                Console.WriteLine("Arquivo não encontrado: " + caminhoArquivo);
                return;
            }

            // Lê e adiciona o arquivo ao formulário
            var conteudoArquivo = new ByteArrayContent(await File.ReadAllBytesAsync(caminhoArquivo));
            conteudoArquivo.Headers.ContentType = MediaTypeHeaderValue.Parse("text/csv");
            form.Add(conteudoArquivo, "file", Path.GetFileName(caminhoArquivo));

            // Adiciona os cabeçalhos dinâmicos
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpClient.DefaultRequestHeaders.Add("planningModelCode", planningModelCode);
            httpClient.DefaultRequestHeaders.Add("execute", execute.ToLower());
            httpClient.DefaultRequestHeaders.Add("wait", wait.ToLower());

            try
            {
                var resposta = await httpClient.PostAsync(url, form);
                var corpoResposta = await resposta.Content.ReadAsStringAsync();

                Console.WriteLine($"Status: {(int)resposta.StatusCode} {resposta.ReasonPhrase}");
                Console.WriteLine("Resposta da API:");
                Console.WriteLine(corpoResposta);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao enviar o arquivo: " + ex.Message);
            }
        }
    }
}
