using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GR40331Labs.Domain.Entities
{
    public class ContestNomination
    {
        public int Id { get; set; }                    // ID номинации
        public string Name { get; set; }              // Название номинации
        public string Description { get; set; }       // Описание номинации
        public string NormalizedName { get; set; }    // Нормализованное имя (для маршрутов)

        // Навигационное свойство: одна номинация может иметь много участников
        public ICollection<ContestParticipant> Participants { get; set; } = new List<ContestParticipant>();
    }
}
