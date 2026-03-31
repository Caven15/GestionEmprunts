
using GestionEmprunts.Data;
using GestionEmprunts.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        using (BiblioDbContext context = new BiblioDbContext())
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            SeedData(context);

            Console.WriteLine("=== Système de gestion d'emmprunts ===");

            Console.WriteLine("1.   Afficher le stock");
            Console.WriteLine("2.   Créer un emprunt");
            Console.WriteLine("2.5  Rendre un livre");
            Console.WriteLine("3.   Historique des emprunts");
            Console.WriteLine("4.   Quitter");
            Console.Write("Votre choix : ");

            string choix = Console.ReadLine()?.Trim();

            switch (choix)
            {
                case "1":
                    AfficherStock(context);
                    break;
                case "2":
                    CreerEmprunt(context);
                    break;
                case "2.5":
                    RendreLivre(context);
                    break;
                case "3":
                    AfficherHistorique(context);
                    break;
                case "4":
                    Console.WriteLine("Au revoir !");
                    return;
                default:
                    Console.WriteLine("Option invalide...");
                    break;
            }
        }
    }

    #region Méthodes...
    /// <summary>
    /// Permet de peupler la db avec des fake data...
    /// </summary>
    /// <param name="context"></param>
    private static void SeedData(BiblioDbContext context)
    {
        if (context.Livres.Count() == 0)
        {
            List<LivreEntity> livres = new List<LivreEntity>
            {
                new LivreEntity {Titre = "Harry Potter"},
                new LivreEntity {Titre = "Le seigneur des anneaux"}
            };

            context.Livres.AddRange(livres);
            context.SaveChanges();
        }

        if (context.Bibliotheque.Count() == 0)
        {
            List<BibliothequeEntity> bib = new List<BibliothequeEntity>
            {
                new BibliothequeEntity {Nom = "Bibliothèque : Centrale"}
            };

            context.Bibliotheque.AddRange(bib);
            context.SaveChanges();
        }


        if (context.Categories.Count() == 0)
        {
            CategorieEntity roman = new CategorieEntity() { Nom = "Roman" };
            CategorieEntity sf = new CategorieEntity() { Nom = "Science-fiction" };
            CategorieEntity jeunesse = new CategorieEntity() { Nom = "Jeunesse" };

            context.Categories.AddRange(roman, sf, jeunesse);
            context.SaveChanges();

            // Liaison many to many
            LivreEntity livre1 = context.Livres.First(l => l.Titre.Contains("Harry Potter"));
            LivreEntity livre2 = context.Livres.First(l => l.Titre.Contains("Le seigneur des anneaux"));

            livre1.Categories.Add(sf);
            livre1.Categories.Add(jeunesse);
            livre2.Categories.Add(sf);
            livre2.Categories.Add(roman);

            context.SaveChanges();
        }
    }
    private static void AfficherStock(BiblioDbContext context)
    {
        List<LivreEntity> livreDispo = context.Livres
            .Include(l => l.Categories)             // Chargement des catégories
            .Where(l => !context.Emprunts.Any(e => e.LivreId == l.Id && e.DateRetour == null))
            .ToList();

        Console.WriteLine("=== Livres disponibles ===");

        if (livreDispo.Count() == 0)
        {
            Console.WriteLine("Aucun livre disponible");
            return;
        }
        foreach (LivreEntity l in livreDispo)
        {
            string categories = "Aucune catégorie";

            if (l.Categories.Any())
            {
                categories = string.Join(" | ", l.Categories.Select(c => c.Nom));
            }

            Console.WriteLine($"{l.Id} {l.Titre} [{categories}]");
        }
    }
    private static void CreerEmprunt(BiblioDbContext context)
    {
        Console.Write("ID du livre : ");
        if (!int.TryParse(Console.ReadLine(),out int livreId))
        {
            Console.WriteLine("Id invalide...");
            return;
        };

        Console.Write("ID de la bibliothèque : ");
        if (!int.TryParse(Console.ReadLine(), out int bibId))
        {
            Console.WriteLine("Id invalide...");
            return;
        };

        EmpruntEntity emprunt = new EmpruntEntity
        {
            LivreId = livreId,
            BibliothequeId = bibId,
            DateEmprunt = DateTime.Now
        };

        context.Emprunts.Add(emprunt);
        context.SaveChanges();
        Console.WriteLine("✅ Emprunt créé avec succès ❗");
    }
    private static void RendreLivre(BiblioDbContext context)
    {
        Console.Write("ID de l'emprunt à rendre : ");
        int empruntId;
        if (!int.TryParse(Console.ReadLine(), out empruntId))
        {
            Console.WriteLine("Id invalide...");
            return;
        };

        EmpruntEntity? emprunt = context.Emprunts.FirstOrDefault(e => e.LivreId == empruntId);

        if (emprunt != null && emprunt.DateRetour == null)
        {
            emprunt.DateRetour = DateTime.Now;
            context.SaveChanges();
            Console.WriteLine("✅ Livre rendu avec succès");
        }
        else
        {
            Console.WriteLine("⚠️ Emprunt non trouvé ou déjà rendu...");
        }

    }
    private static void AfficherHistorique(BiblioDbContext context)
    {
        List<EmpruntEntity> emprunts = context.Emprunts
            .Include(e => e.Livre)
            .Include(e => e.Bibliotheque)
            .OrderByDescending(e => e.DateEmprunt)
            .ToList();

        Console.WriteLine("Historique des emprunts");

        foreach (EmpruntEntity e in emprunts)
        {
            string statut = e.DateRetour.HasValue 
                ? $"(rendu le {e.DateRetour.Value:dd/MM/yyyy})" 
                : "(En cours)";

            Console.WriteLine($"Le {e.DateEmprunt:dd/MM/yyyy}, le livre {e.Livre.Titre} a été emprunté par la bibiliothèque {e.Bibliotheque.Nom} {statut}");
        }
    }

    #endregion
}