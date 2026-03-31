using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmprunts.Models
{
    [Table("livres")]
    public class LivreEntity
    {
        [Key] 
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Titre { get; set; } = string.Empty;

        public ICollection<EmpruntEntity> Emprunts { get; set; } = new List<EmpruntEntity>();
        public ICollection<CategorieEntity> Categories { get; set; } = new List<CategorieEntity>();
    }
}
