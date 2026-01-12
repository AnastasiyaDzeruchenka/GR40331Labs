using System.Net.Http.Json;
using GR40331Labs.Domain.Entities;
using GR40331Labs.Domain.Models;

namespace GR40331LabsUI.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<ContestNomination>>> GetCategoryListAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_httpClient.BaseAddress);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ResponseData<List<ContestNomination>>>();
                    return result ?? ResponseData<List<ContestNomination>>.Error("Ошибка при чтении данных");
                }

                return ResponseData<List<ContestNomination>>.Error($"Ошибка API: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ResponseData<List<ContestNomination>>.Error($"Ошибка соединения: {ex.Message}");
            }
        }
    }
}