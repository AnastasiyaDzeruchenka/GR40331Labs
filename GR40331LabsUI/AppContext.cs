using GR40331Labs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR40331LabsUI;

public class TempContext : DbContext
{
    public TempContext(DbContextOptions<TempContext> opt) : base(opt)
    {
    }

    public DbSet<ContestParticipant> Participants { get; set; }
    public DbSet<ContestNomination> Nominations { get; set; }
}
