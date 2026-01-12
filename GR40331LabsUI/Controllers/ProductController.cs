using GR40331Labs.Domain.Entities;
using GR40331LabsUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GR40331LabsUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string? category)
        {
            // 1. Получить список номинаций - ИСПРАВЬТЕ НАЗВАНИЕ МЕТОДА!
            var nominationsResponse = await _categoryService.GetCategoryListAsync(); // Было GetNominationListAsync
            if (!nominationsResponse.Success)
                return NotFound(nominationsResponse.ErrorMessage);

            ViewData["Nominations"] = nominationsResponse.Data;

            // 2. Определить текущую номинацию
            var currentNomination = category == null
                ? "Все"
                : nominationsResponse.Data.FirstOrDefault(n => n.NormalizedName == category)?.Name;
            ViewData["CurrentNomination"] = currentNomination;

            // 3. Получить участников (с фильтрацией по номинации)
            var participantsResponse = await _productService.GetParticipantListAsync(category);
            if (!participantsResponse.Success)
            {
                ViewData["Error"] = participantsResponse.ErrorMessage;
                return View(new List<ContestParticipant>());
            }

            return View(participantsResponse.Data);
        }
    }
}