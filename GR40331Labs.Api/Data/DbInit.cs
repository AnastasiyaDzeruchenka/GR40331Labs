using GR40331Labs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GR40331Labs.Api.Data
{
    public static class DbInit
    {
        public static async Task SeedAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            using var db = scope.ServiceProvider.GetService<AppDbContext>();

            // Проверяем, есть ли уже данные
            if (await db.Nominations.AnyAsync())
                return;

            // Добавляем номинации
            var nominations = new ContestNomination[]
            {
                new ContestNomination
                {
                    Name = "Лучший вокал",
                    NormalizedName = "best-vocal",
                    Description = "Номинация за лучшее вокальное исполнение"
                },
                new ContestNomination
                {
                    Name = "Лучший танец",
                    NormalizedName = "best-dance",
                    Description = "Номинация за лучшее танцевальное выступление"
                },
                new ContestNomination
                {
                    Name = "Лучший актёр",
                    NormalizedName = "best-actor",
                    Description = "Номинация за лучшее актёрское мастерство"
                }
            };

            await db.Nominations.AddRangeAsync(nominations);
            await db.SaveChangesAsync();

            // Получаем ID сохранённых номинаций
            var bestVocalId = nominations[0].Id;
            var bestDanceId = nominations[1].Id;
            var bestActorId = nominations[2].Id;

            // Добавляем участников
            var participants = new ContestParticipant[]
            {
                new ContestParticipant
                {
                    Name = "Даниил Страхов",
                    Description = "Выступление с песней 'Лебединая верность'",
                    VotePoints = 95,
                    Image = "/images/1.jpg",
                    ContestNominationId = bestVocalId
                },
                new ContestParticipant
                {
                    Name = "Иван Петров",
                    Description = "Танцевальный номер 'В ритме сердца'",
                    VotePoints = 87,
                    Image = "/images/6.jpg",
                    ContestNominationId = bestDanceId
                },
                new ContestParticipant
                {
                    Name = "Мария Козлова",
                    Description = "Монолог из пьесы 'Гроза'",
                    VotePoints = 92,
                    Image = "/images/3.jpg",
                    ContestNominationId = bestActorId
                },
                new ContestParticipant
                {
                    Name = "Дмитрий Соколов",
                    Description = "Джазовая импровизация на саксофоне",
                    VotePoints = 89,
                    Image = "/images/4.jpg",
                    ContestNominationId = bestVocalId
                },
                new ContestParticipant
                {
                    Name = "Данила Козлов",
                    Description = "Современный танец 'Полёт души'",
                    VotePoints = 84,
                    Image = "https://localhost:7002/images/5.jpg",
                    ContestNominationId = bestDanceId
                }
            };

            await db.Participants.AddRangeAsync(participants);
            await db.SaveChangesAsync();
        }
    }
}