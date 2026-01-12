using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR40331Labs.Domain.Entities;
using GR40331LabsUI;
using GR40331LabsUI.Services;
using Microsoft.AspNetCore.Authorization;


namespace GR40331LabsUI.Areas.Admin.Pages
{
    [Authorize(Policy = "admin")]
    public class IndexModel : PageModel
    {
        private readonly IProductService _productService;

        public IndexModel(IProductService productService)
        {
            _productService = productService;
        }

        public IList<ContestParticipant> ContestParticipant { get; set; } = default!;

        public async Task OnGetAsync()
        {
            var response = await _productService.GetParticipantListAsync(null);
            if (response.Success)
            {
                ContestParticipant = response.Data;
            }
            else
            {
                ContestParticipant = new List<ContestParticipant>();
            }
        }
    }
    
}
