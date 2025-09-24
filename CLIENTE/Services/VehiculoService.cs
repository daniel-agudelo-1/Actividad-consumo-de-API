using CLIENTE.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;


namespace CLIENTE.Services
{
    public class VehiculoService
    {
        private readonly HttpClient _httpClient;

        public VehiculoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<VehiculoMake>> GetMarcasAsync()
        {
            var response = await _httpClient.GetStringAsync("vehicles/getallmakes?format=json");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<VehiculoMakeResponse>(response, options);

            return data?.Results ?? new List<VehiculoMake>();
        }
    }
}
