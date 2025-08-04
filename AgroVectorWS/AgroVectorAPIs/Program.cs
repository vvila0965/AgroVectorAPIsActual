using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AgroVectorAPIs.Core;

namespace AgroVectorAPIs
{
    class Program
    {
        static async Task Main()
        {
            string clientId = "YURkSlZYQjViVWQyV1dkd09HMVVWbHA0TlRoUWJtRk9aVEJRVDNndlREUmtkbkZZY0d0bWVsazJObFF6UjJWWVNVWkVNWEF5VEM5a1ZuZE5NRTFwT1ZWbldUWnhSRWgyUWtkcFJHWllXRVJxU0d4MmRXRjBha295YXk5c1FrOW9VV0V4Y2xsR1QyTkNWVloyWmxCMmNEQjJTUzlaVEVObVIyOHhVelZPZUV3M1pUTkpRVWMyVVVKcGIzUkJMM1ppZVVKQ2MyRjNQVDA9";
            string clientSecret = "TDBKSFZtSkhiMkZJUkhNemRrZDBWMk5oWTJKU1NFYzFUV3RWTmtGcllXcHBMMDFwWm5OQ05rMUdkbkJ5V2s5b1IwNTRiMEY0Y25NM1ZVTnlLMUZ2VTNwWlMwVlFVQ3Q1Y2s5YVFuazBLME5MUVU5dGJubE9TbGhJYlV3NE4wZzNVMGxtZFdRMVJrUXpRalpZWjNwTVNHbzBiWEUyTUdKd2NtRkJUMnBFVW1WTFEwUXJUWE50VGtweU15dFpSbmhCUTFwTE5WUldXRXQ0ZVRWemJFMW1TbFZMTmtKRWJrWnNOVGRCUFE9PQ==";
            string servidor = "https://usa.agrovector.app/hml";

            // await ExecutarTokenFlow.RunAsync(clientId, clientSecret, servidor);

            string diretorio = @"G:\Meu Drive\Surface\Connware\projetos\VECTOR SOFTWARE\projeto USA\WebServicesDocs\Arquivos";
            string planningModelCode = "MODEL2425_1_REAL";
            string execute = "false";
            string wait = "false";

            // string nomeArquivo = "Sequencia de Corte.csv";
            // string endpoint = "api/actual-data/load-actual-harvest-calendar-csv";

            // string nomeArquivo = "Execucao Atividades.csv";
            // string endpoint = "api/actual-data/load-actual-activity-calendar-csv";

            // string nomeArquivo = "Equipamentos.csv";
            // string endpoint = "api/actual-data/load-actual-equipment-class-csv";

            // string nomeArquivo = "Equipamentos - Tempo de Parada.csv";
            // string endpoint = "api/actual-data/load-actual-equipment-class-stop-csv";

            // string nomeArquivo = "Consumo Insumos.csv";
            // string endpoint = "api/actual-data/load-actual-agricultural-input-csv";

            // string nomeArquivo = "Atividades Manuais.csv";
            // string endpoint = "api/actual-data/load-actual-manual-activity-csv";

            // string nomeArquivo = "Atividades Manuais - Tempo de Parada.csv";
            // string endpoint = "api/actual-data/load-actual-manual-activity-stop-csv";

            string nomeArquivo = "Abastecimentos.csv";
            string endpoint = "api/actual-data/load-actual-fuel-supply-stop-csv";

            string caminhoCompleto = Path.Combine(diretorio, nomeArquivo);
            await ExecutarServico.RunAsync(clientId, clientSecret, servidor, endpoint, caminhoCompleto, planningModelCode, execute, wait);

        }
    }
}
