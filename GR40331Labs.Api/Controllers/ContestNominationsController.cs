using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GR40331Labs.Api.Data;
using GR40331Labs.Domain.Entities;
using GR40331Labs.Domain.Models;

namespace GR40331Labs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContestNominationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContestNominationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ContestNominations
        [HttpGet]
        public async Task<ActionResult<ResponseData<IEnumerable<ContestNomination>>>> GetContestNomination()
        {
            var data = await _context.Nominations.ToListAsync();
            return ResponseData<IEnumerable<ContestNomination>>.OK(data);
        }

        // GET: api/ContestNominations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<ContestNomination>>> GetContestNomination(int id)
        {
            var contestNomination = await _context.Nominations.FindAsync(id);

            if (contestNomination == null)
            {
                return ResponseData<ContestNomination>.Error("Номинация не найдена");
            }

            return ResponseData<ContestNomination>.OK(contestNomination);
        }

        // PUT: api/ContestNominations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContestNomination(int id, ContestNomination contestNomination)
        {
            if (id != contestNomination.Id)
            {
                return BadRequest();
            }

            _context.Entry(contestNomination).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContestNominationExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ContestNominations
        [HttpPost]
        public async Task<ActionResult<ResponseData<ContestNomination>>> PostContestNomination(ContestNomination contestNomination)
        {
            _context.Nominations.Add(contestNomination);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetContestNomination",
                new { id = contestNomination.Id },
                ResponseData<ContestNomination>.OK(contestNomination));
        }

        // DELETE: api/ContestNominations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContestNomination(int id)
        {
            var contestNomination = await _context.Nominations.FindAsync(id);
            if (contestNomination == null)
            {
                return NotFound();
            }

            _context.Nominations.Remove(contestNomination);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ContestNominationExists(int id)
        {
            return _context.Nominations.Any(e => e.Id == id);
        }
    }
}
