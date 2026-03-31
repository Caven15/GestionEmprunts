using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionEmprunts.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionEmprunts.Data
{
    public class BiblioDbContext : DbContext
    {
        public DbSet<LivreEntity> Livres { get; set; }
        public DbSet<BibliothequeEntity> Bibliotheque { get; set; }
        public DbSet<EmpruntEntity> Emprunts { get; set; }
        public DbSet<CategorieEntity> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=PC-BSTORM\\MSSQLSERVER01;Initial Catalog=BiblioDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Un emprunt concerne une seul livre / 1 livre => Plusieurs emprunts
            modelBuilder.Entity<EmpruntEntity>()
                .HasOne(e => e.Livre)                // Un emprunt à un seul livre
                .WithMany(l => l.Emprunts)           // Un livre peut être dans plusieurs emprunts
                .IsRequired()                        // Un emprunt doit obligatoirement avoir une livre  
                .OnDelete(DeleteBehavior.Restrict);  // On interdit la suppresion du livre si il est lié

            // Un emprunt est rattaché a une seule bibliothèque // 1 bibliothèque => Plusieurs emprunts
            modelBuilder.Entity<EmpruntEntity>()
                .HasOne(e => e.Bibliotheque)
                .WithMany(b => b.Emprunts)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Many-to-Many => Livre / Catégorie

            modelBuilder.Entity<LivreEntity>()
                .HasMany(l => l.Categories)                         // Un livre peut avoir plusieurs catégorie
                .WithMany(c => c.Livres)                            // une catégorie a plusieurs livres
                .UsingEntity(j => j.ToTable("LivreCategories"));    // Le nom de la table de jonction

            // Ajouts de contrainte sur mon entité catégorie via FLuent api....
            modelBuilder.Entity<CategorieEntity>()
                .ToTable("categories")

                .Property(c => c.Id)
                    .HasColumnName("Id")
                    .ValueGeneratedOnAdd();

            modelBuilder.Entity<CategorieEntity>()
                .Property(c => c.Nom)
                    .HasColumnName("Nom")
                    .IsRequired()
                    .HasMaxLength(50);


            base.OnModelCreating(modelBuilder);
        }
    }
}
