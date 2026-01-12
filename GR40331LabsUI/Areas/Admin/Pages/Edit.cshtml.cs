using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GR40331Labs.Domain.Entities;
using GR40331LabsUI;

namespace GR40331LabsUI.Areas.Admin.Pages
{
    public class EditModel : PageModel
    {
        private readonly GR40331LabsUI.TempContext _context;

        public EditModel(GR40331LabsUI.TempContext context)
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

            var contestparticipant =  await _context.Participants.FirstOrDefaultAsync(m => m.Id == id);
            if (contestparticipant == null)
            {
                return NotFound();
            }
            ContestParticipant = contestparticipant;
           ViewData["ContestNominationId"] = new SelectList(_context.Nominations, "Id", "Description");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(ContestParticipant).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContestParticipantExists(ContestParticipant.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ContestParticipantExists(int id)
        {
            return _context.Participants.Any(e => e.Id == id);
        }
    }
}
