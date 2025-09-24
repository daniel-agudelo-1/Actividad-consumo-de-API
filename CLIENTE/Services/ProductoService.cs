using CLIENTE.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CLIENTE.Services
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;

        public ProductoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            var response = await _httpClient.GetStringAsync("products");
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var productos = JsonSerializer.Deserialize<List<Producto>>(response, options);

            return productos ?? new List<Producto>();
        }
    }
}
