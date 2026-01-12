using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using GR40331Labs.Domain.Entities;
using GR40331LabsUI.Services;
using Microsoft.AspNetCore.Authorization;

namespace GR40331LabsUI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class CreateModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public CreateModel(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadNominationsAsync();
            return Page();
        }

        [BindProperty]
        public ContestParticipant ContestParticipant { get; set; } = default!;

        // Убедитесь, что имя здесь совпадает с name="ImageFile" в форме
        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadNominationsAsync();
                return Page();
            }

            // Передаем ImageFile в сервис
            var response = await _productService.CreateParticipantAsync(ContestParticipant, ImageFile);

            if (!response.Success)
            {
                ModelState.AddModelError("", response.ErrorMessage);
                await LoadNominationsAsync();
                return Page();
            }

            return RedirectToPage("./Index");
        }

        private async Task LoadNominationsAsync()
        {
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            if (categoriesResponse.Success)
            {
                ViewData["ContestNominationId"] = new SelectList(categoriesResponse.Data, "Id", "Name");
            }
            else
            {
                ViewData["ContestNominationId"] = new SelectList(new List<ContestNomination>());
            }
        }
    }
}