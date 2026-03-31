using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmprunts.Models
{
    [Table("bibliotheques")]
    public class BibliothequeEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        public ICollection<EmpruntEntity> Emprunts { get; set; } = new List<EmpruntEntity>();
    }
}
