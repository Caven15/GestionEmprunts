using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmprunts.Models
{
    [Table("emprunts")]
    public class EmpruntEntity
    {
        [Key]
        public int Id { get; set; }

        public DateTime DateEmprunt { get; set; } = DateTime.Today;

        public DateTime? DateRetour { get; set; }

        public int LivreId { get; set; }

        public int BibliothequeId { get; set; }

        public LivreEntity Livre { get; set; } = null!;
        public BibliothequeEntity Bibliotheque { get; set; } = null!;
    }
}
