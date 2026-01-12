using GR40331Labs.Domain.Entities;
using GR40331Labs.Blazor.Services;

namespace GR40331Labs.Blazor.Services
{
    public class TestProductService : IProductService<ContestParticipant>
    {
        private List<ContestParticipant> _participants = new();
        private int _currentPage = 1;
        private int _totalPages = 2;

        public event Action? ListChanged;
        public IEnumerable<ContestParticipant> Products => _participants;
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;

        public Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            Console.WriteLine($"TestProductService: GetProducts вызван, pageNo={pageNo}");

            // Тестовые данные
            _participants = new List<ContestParticipant>
            {
                new ContestParticipant
                {
                    Id = 1,
                    Name = "Иван Иванов",
                    Description = "Монолог из пьесы 'Гроза'",
                    VotePoints = 92,
                    ImageFile = "/images/3.jpg",
                    ContestNomination = new ContestNomination
                    {
                        Id = 3,
                        Name = "Лучший актёр"
                    }
                },
                new ContestParticipant
                {
                    Id = 2,
                    Name = "Дмитрий Соколов",
                    Description = "Джазовая импровизация на саксофоне",
                    VotePoints = 89,
                    ImageFile = "/images/4.jpg",
                    ContestNomination = new ContestNomination
                    {
                        Id = 1,
                        Name = "Лучший вокал"
                    }
                },
                new ContestParticipant
                {
                    Id = 3,
                    Name = "Дарина Козлова",
                    Description = "Современный танец 'Полёт души'",
                    VotePoints = 84,
                    ImageFile = "/images/5.jpg",
                    ContestNomination = new ContestNomination
                    {
                        Id = 2,
                        Name = "Лучший танец"
                    }
                }
            };

            _currentPage = pageNo;
            Console.WriteLine($"TestProductService: Установлено {_participants.Count} участников");
            ListChanged?.Invoke();

            return Task.CompletedTask;
        }
    }
}
