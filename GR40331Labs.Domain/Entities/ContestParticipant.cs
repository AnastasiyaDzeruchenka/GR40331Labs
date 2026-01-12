using GR40331Labs.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GR40331Labs.Domain.Entities
{
    public class ContestParticipant
    {
        public int Id { get; set; }

        [Display(Name = "Имя участника")]
        public string Name { get; set; }
        

        [Display(Name = "Описание")]
        public string Description { get; set; }

        [Display(Name = "Баллы голосования")]
        public int VotePoints { get; set; }

        [Display(Name = "Изображение")]
        public string ImageFile { get; set; }

        [Display(Name = "Номинация")]
        public int ContestNominationId { get; set; }

        public ContestNomination ContestNomination { get; set; }
        public string Image { get; set; }
    }
}
