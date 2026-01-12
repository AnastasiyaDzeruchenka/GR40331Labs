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
using GR40331Labs.Domain.DTOs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace GR40331Labs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous] // Разрешаем доступ без авторизации для Blazor
    public class ContestParticipantsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env; // Добавьте это поле
                

        // Измените конструктор, добавив IWebHostEnvironment
        public ContestParticipantsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env; // Инициализируйте поле
        }



        // GET: api/ContestParticipants
        [HttpGet]
        public async Task<ActionResult<ResponseData<List<ContestParticipantDto>>>> GetContestParticipant(string? category)
        {
            var query = _context.Participants
                .Include(p => p.ContestNomination)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.ContestNomination.NormalizedName == category);
            }

            var data = await query
                .Select(p => new ContestParticipantDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    VotePoints = p.VotePoints,
                    Image = p.Image,
                    ContestNominationId = p.ContestNominationId,
                    ContestNominationName = p.ContestNomination.Name
                })
                .ToListAsync();

            if (data.Count == 0)
            {
                return ResponseData<List<ContestParticipantDto>>.Error("Нет участников в выбранной номинации");
            }

            return ResponseData<List<ContestParticipantDto>>.OK(data);
        }
        // GET: api/ContestParticipants/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseData<ContestParticipant>>> GetContestParticipant(int id)
        {
            var contestParticipant = await _context.Participants
                .Include(p => p.ContestNomination)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (contestParticipant == null)
            {
                return ResponseData<ContestParticipant>.Error("Участник не найден");
            }

            return ResponseData<ContestParticipant>.OK(contestParticipant);
        }

        // PUT: api/ContestParticipants/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContestParticipant(int id, ContestParticipant contestParticipant)
        {
            if (id != contestParticipant.Id)
            {
                return BadRequest();
            }

            _context.Entry(contestParticipant).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContestParticipantExists(id))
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

        // POST: api/ContestParticipants
        [HttpPost]
        public async Task<ActionResult<ResponseData<ContestParticipant>>> PostContestParticipant(ContestParticipant contestParticipant)
        {
            _context.Participants.Add(contestParticipant);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetContestParticipant",
                new { id = contestParticipant.Id },
                ResponseData<ContestParticipant>.OK(contestParticipant));
        }

        // DELETE: api/ContestParticipants/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContestParticipant(int id)
        {
            var contestParticipant = await _context.Participants.FindAsync(id);
            if (contestParticipant == null)
            {
                return NotFound();
            }

            _context.Participants.Remove(contestParticipant);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ContestParticipantExists(int id)
        {
            return _context.Participants.Any(e => e.Id == id);
        }

        //для загрузки изображений

        [HttpPost("{id}/image")]
        public async Task<IActionResult> UploadImage(int id, IFormFile image)
        {
            var participant = await _context.Participants.FindAsync(id);
            if (participant == null) return NotFound();

            var imagesPath = Path.Combine(_env.WebRootPath, "Images");

            if (!Directory.Exists(imagesPath))
                Directory.CreateDirectory(imagesPath);

            var randomName = Path.GetRandomFileName();
            var extension = Path.GetExtension(image.FileName);
            var fileName = Path.ChangeExtension(randomName, extension);
            var filePath = Path.Combine(imagesPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            var host = $"{Request.Scheme}://{Request.Host}";
            participant.Image = $"{host}/Images/{fileName}";

            await _context.SaveChangesAsync();

            return Ok(participant.Image); // Возвращаем URL изображения
        }
    }
}

