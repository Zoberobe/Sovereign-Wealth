using SovereignWealth.Application.Interfaces;
using SovereignWealth.Domain.Exceptions;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace SovereignWealth.Infrastructure.Services
{
    public class AwesomeApiExchangeService : IExchangeRateService
    {
        private readonly HttpClient _httpClient;

        public AwesomeApiExchangeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            var pair = $"{fromCurrency}-{toCurrency}";
            var url = $"https://economia.awesomeapi.com.br/json/last/{pair}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                throw new DomainException($"Falha ao buscar cotação de {fromCurrency} para {toCurrency}. A API externa pode estar indisponível.");

            var jsonString = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(jsonString);
            var root = document.RootElement;

            var flatPair = $"{fromCurrency}{toCurrency}";

            if (root.TryGetProperty(flatPair, out var currencyData) &&
                currencyData.TryGetProperty("bid", out var bidProperty))
            {
                var bidString = bidProperty.GetString();
                if (decimal.TryParse(bidString, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var rate))
                {
                    return rate;
                }
            }

            throw new DomainException("Formato de cotação inválido recebido da API externa.");
        }
    }
}