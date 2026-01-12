using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GR40331Labs.Domain.Entities;
using GR40331Labs.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace GR40331LabsUI.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task<ResponseData<List<ContestParticipant>>> GetParticipantListAsync(string? category)
        {
            try
            {
                var uri = _httpClient.BaseAddress;
                var query = string.IsNullOrEmpty(category) ? "" : $"?category={category}";
                var response = await _httpClient.GetAsync(uri + query);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ResponseData<List<ContestParticipant>>>(_jsonOptions);
                    return result ?? ResponseData<List<ContestParticipant>>.Error("Ошибка при чтении данных");
                }

                return ResponseData<List<ContestParticipant>>.Error($"Ошибка API: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ResponseData<List<ContestParticipant>>.Error($"Ошибка соединения: {ex.Message}");
            }
        }

        public async Task<ResponseData<ContestParticipant>> GetParticipantByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_httpClient.BaseAddress}{id}");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ResponseData<ContestParticipant>>(_jsonOptions);
                    return result ?? ResponseData<ContestParticipant>.Error("Ошибка при чтении данных");
                }

                return ResponseData<ContestParticipant>.Error($"Ошибка API: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ResponseData<ContestParticipant>.Error($"Ошибка соединения: {ex.Message}");
            }
        }

        public async Task UpdateParticipantAsync(int id, ContestParticipant participant, IFormFile? formFile)
        {
            try
            {
                // 1. Обновляем данные участника
                var json = JsonSerializer.Serialize(participant, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_httpClient.BaseAddress}{id}", content);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Ошибка при обновлении участника: {response.StatusCode}");
                }

                // 2. Если есть файл изображения, загружаем его
                if (formFile != null)
                {
                    await UploadImageAsync(id, formFile);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении участника: {ex.Message}");
            }
        }

        public async Task DeleteParticipantAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}{id}");

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Ошибка при удалении участника: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении участника: {ex.Message}");
            }
        }

        public async Task<ResponseData<ContestParticipant>> CreateParticipantAsync(ContestParticipant participant, IFormFile? formFile)
        {
            try
            {
                // 1. Создаем участника без изображения
                var json = JsonSerializer.Serialize(participant, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_httpClient.BaseAddress, content);

                if (!response.IsSuccessStatusCode)
                {
                    return ResponseData<ContestParticipant>.Error($"Ошибка при создании участника: {response.StatusCode}");
                }

                // 2. Получаем созданного участника (с ID)
                var createdParticipant = await response.Content.ReadFromJsonAsync<ContestParticipant>(_jsonOptions);
                if (createdParticipant == null)
                {
                    return ResponseData<ContestParticipant>.Error("Не удалось получить созданного участника");
                }

                // 3. Если есть файл изображения, загружаем его
                if (formFile != null)
                {
                    var uploadResult = await UploadImageAsync(createdParticipant.Id, formFile);
                    if (!string.IsNullOrEmpty(uploadResult))
                    {
                        // Обновляем URL изображения у участника
                        createdParticipant.Image = uploadResult;

                        // Обновляем участника с новым URL изображения
                        var updateJson = JsonSerializer.Serialize(createdParticipant, _jsonOptions);
                        var updateContent = new StringContent(updateJson, Encoding.UTF8, "application/json");

                        var updateResponse = await _httpClient.PutAsync($"{_httpClient.BaseAddress}{createdParticipant.Id}", updateContent);

                        if (!updateResponse.IsSuccessStatusCode)
                        {
                            // Если не удалось обновить изображение, все равно возвращаем участника
                            Console.WriteLine($"Предупреждение: не удалось обновить URL изображения: {updateResponse.StatusCode}");
                        }
                    }
                }

                return ResponseData<ContestParticipant>.OK(createdParticipant);
            }
            catch (Exception ex)
            {
                return ResponseData<ContestParticipant>.Error($"Ошибка при создании участника: {ex.Message}");
            }
        }

        private async Task<string?> UploadImageAsync(int participantId, IFormFile imageFile)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                using var stream = imageFile.OpenReadStream();
                var streamContent = new StreamContent(stream);

                content.Add(streamContent, "image", imageFile.FileName);

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}{participantId}/image", content);

                if (response.IsSuccessStatusCode)
                {
                    // API может вернуть URL изображения в теле ответа
                    var result = await response.Content.ReadAsStringAsync();
                    return result.Trim('"'); // Убираем кавычки, если они есть
                }

                Console.WriteLine($"Предупреждение: не удалось загрузить изображение: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Предупреждение: ошибка при загрузке изображения: {ex.Message}");
                return null;
            }
        }
    }
}