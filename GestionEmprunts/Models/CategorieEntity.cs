using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEmprunts.Models
{
    public class CategorieEntity
    {
        public int Id { get; set; } 
        public string Nom { get; set; } = string.Empty;
        public ICollection<LivreEntity> Livres { get; set; } = new List<LivreEntity>();
    }
}
