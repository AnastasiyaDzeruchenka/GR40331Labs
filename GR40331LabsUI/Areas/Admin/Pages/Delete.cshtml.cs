using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR40331Labs.Domain.Entities;
using GR40331LabsUI;

namespace GR40331LabsUI.Areas.Admin.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly GR40331LabsUI.TempContext _context;

        public DeleteModel(GR40331LabsUI.TempContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ContestParticipant ContestParticipant { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contestparticipant = await _context.Participants.FirstOrDefaultAsync(m => m.Id == id);

            if (contestparticipant == null)
            {
                return NotFound();
            }
            else
            {
                ContestParticipant = contestparticipant;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contestparticipant = await _context.Participants.FindAsync(id);
            if (contestparticipant != null)
            {
                ContestParticipant = contestparticipant;
                _context.Participants.Remove(ContestParticipant);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
