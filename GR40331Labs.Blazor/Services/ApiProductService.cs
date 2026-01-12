using GR40331Labs.Domain.Entities;
using GR40331Labs.Domain.DTOs;
using GR40331Labs.Domain.Models;
using System.Net.Http.Json;

namespace GR40331Labs.Blazor.Services
{
    public class ApiProductService : IProductService<ContestParticipant>
    {
        private readonly HttpClient _http;
        private List<ContestParticipant> _participants = new();
        private int _currentPage = 1;
        private int _totalPages = 1;

        public ApiProductService(HttpClient http)
        {
            _http = http;
        }

        public IEnumerable<ContestParticipant> Products => _participants;
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;
        public event Action? ListChanged;

        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            try
            {
                // ВАЖНО: Используем правильный endpoint
                var response = await _http.GetAsync($"api/ContestParticipants");

                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content
                        .ReadFromJsonAsync<ResponseData<List<ContestParticipantDto>>>();

                    if (responseData != null && responseData.Success && responseData.Data != null)
                    {
                        // Преобразуем DTO в Domain модель
                        _participants = responseData.Data.Select(dto => new ContestParticipant
                        {
                            Id = dto.Id,
                            Name = dto.Name,
                            Description = dto.Description,
                            VotePoints = dto.VotePoints,
                            ImageFile = dto.Image ?? "/images/default.jpg",
                            ContestNominationId = dto.ContestNominationId,
                            ContestNomination = !string.IsNullOrEmpty(dto.ContestNominationName)
                                ? new ContestNomination
                                {
                                    Id = dto.ContestNominationId,
                                    Name = dto.ContestNominationName
                                }
                                : null
                        }).ToList();

                        // Пагинация
                        _currentPage = pageNo;
                        _totalPages = (int)Math.Ceiling(_participants.Count / (double)pageSize);

                        // Берем только нужную страницу
                        _participants = _participants
                            .Skip((pageNo - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

                        // Сообщаем об изменении
                        ListChanged?.Invoke();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в ApiProductService: {ex.Message}");
                _participants = new List<ContestParticipant>();
                ListChanged?.Invoke();
            }
        }
    }
}