using GR40331Labs.Domain.Entities;
using GR40331Labs.Domain.Models;
using Microsoft.AspNetCore.Http;

namespace GR40331LabsUI.Services
{
    public interface IProductService
    {
        /// <summary>
        /// Получение списка всех участников
        /// </summary>
        /// <param name="category">нормализованное имя номинации для фильтрации</param>
        public Task<ResponseData<List<ContestParticipant>>> GetParticipantListAsync(string? category);


        /// <summary>
        /// Поиск участника по Id
        /// </summary>
        public Task<ResponseData<ContestParticipant>> GetParticipantByIdAsync(int id);

        /// <summary>
        /// Обновление участника
        /// </summary>
        public Task UpdateParticipantAsync(int id, ContestParticipant participant, IFormFile? formFile);

        /// <summary>
        /// Удаление участника
        /// </summary>
        public Task DeleteParticipantAsync(int id);

        /// <summary>
        /// Создание участника
        /// </summary>
        public Task<ResponseData<ContestParticipant>> CreateParticipantAsync(ContestParticipant participant, IFormFile? formFile);

        
    }

}
