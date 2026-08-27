using FrontVehiculos.Models;
using System.Net.Http.Headers;

namespace FrontVehiculos.Services
{
    public class VehiculoService
    {
        private readonly HttpClient _httpClient;

        public VehiculoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Vehiculos>> ListarVehiculos(
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token
                );

            var vehiculos =
                await _httpClient.GetFromJsonAsync<List<Vehiculos>>(
                    "api/vehiculos"
                );

            return vehiculos ?? new List<Vehiculos>();
        }

        public async Task<bool> CrearVehiculos(
            Vehiculos vehiculos,
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/vehiculos",
                    vehiculos
                );

            return response.IsSuccessStatusCode;
        }

        public async Task<Vehiculos?> ObtenerPorId(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"api/vehiculos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<Vehiculos>();
        }


        public async Task<bool> EditarVehiculos(
            int id,
            Vehiculos vehiculos,
            string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PutAsJsonAsync(
                $"api/vehiculos/{id}",
                vehiculos
            );

            return response.IsSuccessStatusCode;
        }


        public async Task<bool> EliminarVehiculos(int id, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync(
                $"api/vehiculos/logico/{id}"
            );

            return response.IsSuccessStatusCode;
        }
    }
}
