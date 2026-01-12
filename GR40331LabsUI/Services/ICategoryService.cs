using GR40331Labs.Domain.Models;
using GR40331Labs.Domain.Entities;

namespace GR40331LabsUI.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<ContestNomination>>> GetCategoryListAsync();
    }
}
