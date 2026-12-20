//using ConsoleApp1.ExercicesDictionnaires;
//using System.Diagnostics;
//using Exercices.ExercicesClasses;
using Exercices;

//using Exercices.ExercicesClasses;
//using Exercices.ExercicesClasses;

///*Voiture voiture = new Voiture("Bentley", "Continental", 3);
//voiture.Demarrer();*/

///*voiture.Marque = "Bentley";
//voiture.Modele = "Continental";
//voiture.SousModele = "GT";*/

///*Console.WriteLine($"{voiture.Marque} {voiture.Modele} {voiture.SousModele}");
//voiture.AfficherDetails();());*/

///*CompteBancaire cb = new CompteBancaire("Coucou", 100000);
//Console.WriteLine(cb.Deposer(1000));
//Console.WriteLine(cb.Retirer(95000));
//Console.WriteLine(cb.Retirer(95000));*/

///*Produit pomme = new Produit("Pomme", 0.5);
//Produit poire = new Produit("Poire", 0.6);
//Produit banane = new Produit("Banane", 0.55);
//Panier panier = new Panier();
//panier.AjouterProduit(pomme);
//panier.AjouterProduit(poire);
//panier.AjouterProduit(banane);
//panier.AfficherPanier();*/

//Livre livre1 = new Livre();
//Livre livre2 = new Livre();
//livre1.Id = "1";
//livre1.Auteur = "Jules Verge";
//livre1.Titre = "20000 vieux sous grand-mère";
//livre1.Annee = 1769;
//livre2 .Id = "2";
//livre2.Auteur = "Jules Verge";
//livre2.Titre = "Le trou immonde en 80 jours";
//livre2.Annee = 1800;
//Bibliotheque bibliotheque =  new Bibliotheque();
//bibliotheque.AjouterLivre(livre1);
//bibliotheque.AjouterLivre(livre2);
//bibliotheque.AfficherLivres();
//bibliotheque.RetirerLivre("1");
//bibliotheque.AfficherLivres();
//Console.WriteLine(bibliotheque.RechercherLivre("trou").ToString());

//Hotel hotel = new Hotel();
//hotel.AjouterChambre(69, "simple", 1);
//hotel.AjouterChambre(69, "simple", 1);
//hotel.AjouterChambre(69, "simple", 1);
//hotel.AjouterChambre(69, "simple", 1);
//hotel.AjouterChambre(100, "double", 2);
//hotel.AjouterChambre(100, "double", 2);
//hotel.AjouterChambre(100, "double", 2);
//Console.WriteLine("Liste des chambres");
//hotel.ListerChambres();
//Console.WriteLine("\n\nListe des chambres de type simple");
//hotel.ListerChambresParType("simple");
//DateTime dateDebut1 = new DateTime(2026, 11, 1);
//DateTime dateFin1 = new DateTime(2026, 11, 30);
//DateTime dateDebut2 = new DateTime(2026, 10, 1);
//DateTime dateFin2 = new DateTime(2026, 10, 2);
//Console.WriteLine(hotel.PeriodesSeChevauchent(
//    dateDebut1, dateFin1, dateDebut2, dateFin2));
//Console.ReadLine();

//Véhicule vehicule = new();
//vehicule.Marque = "bite";
//vehicule.Année = 1969;
//Voiture voiture = new();
//voiture.Marque = "Fiat";
//voiture.Année = 2015;
//voiture.NombrePortes = 5;
//Camion camion = new();
//camion.Marque = "Man";
//camion.Année = 2000;
//Enseignant ah = new Enseignant("Hubert", "Adrien", "POO");
//Console.WriteLine(ah);
//Console.ReadLine();
// Produit p = new Produit("Bite", 69.99m);
// Produit p2 = new Produit("Couille", 35.99m);
// ProduitElectronique pe = new ProduitElectronique("Marco", 19.99m, "Marque", 24);
// Dictionary<Produit, int> Produits = new Dictionary<Produit, int>();
// Produits.Add(p, 10);
// Produits.Add(p2, 10);
// Dictionary<ProduitElectronique, int> ProduitsElectroniques = new Dictionary<ProduitElectronique, int>();
// Produits.Add(pe, 10);
// // Stock stock = new();
// // stock.Produits = Produits;
// // stock.ProduitsElectroniques = ProduitsElectroniques;
// // stock.getValue();
// // stock.GetStock();
// Stock stock = new Stock(Produits);
// Console.WriteLine(stock.SupprimerProduit());
// stock.GetStock();
// // Console.WriteLine(stock.getValue());
// Console.ReadLine();
// List<Film> TestFilm()
// {
//     List<Film> films = new List<Film>();
//     films.Add(new Film("titre", 1969, 69, "categorie", 69));
//     films.Add(new Film("titre", 1970, 20, "categorie", 50));
//     films.Add(new Film("titre", 1990, 10, "categorie", 20));
//     
//     return films;
// }
//
// List<Serie> TestSerie()
// {
//     List<Serie> series = new List<Serie>();
//     series.Add(new Serie("titre", 1969, 69, "categorie", 6));
//     series.Add(new Serie("titre", 1970, 20, "categorie", 5));
//     series.Add(new Serie("titre", 1990, 10, "categorie", 2));
//     
//     return series;
// }
//
// List<Film> films = TestFilm();
// List<Serie> series = TestSerie();
//
// foreach (var film in films)
// {
//     Console.WriteLine(film.ToString());
// }
//
// foreach (var serie in series)
// {
//     Console.WriteLine(serie.ToString());
// }
//
// List<MediaLoue> liste;
// liste = new List<MediaLoue>();
// foreach (var film in films)
// {
//     liste.Add(film);
// }
// foreach (var serie in series)
// {
//     liste.Add(serie);
// }
//
// Catalogue catalogue = new Catalogue(liste);

// Console.WriteLine(catalogue.GetDureeMoyenneLocationFilm());
// catalogue.AfficherContenu();
//
// List<Vehicle> list = new List<Vehicle>();
// list.Add(new Car());
// list.Add(new MotorCycle());
// list.Add(new Vehicle());
// foreach (var vehicle in list) vehicle.StartEngine();

// void DescribeAnimal(Animal animal)
// {
//     animal.MakeSound();
// }
//
// DescribeAnimal(new Cat());
// DescribeAnimal(new Dog());

// List<IDrawable> list = new List<IDrawable>();
// list.Add(new Circle());
// list.Add(new Square());
// foreach (var item in list) item.Draw();
//
// void Notify(INotifier notifier , string message)
// {
//     notifier.SendNotification(message);
// }
//
// EmailNotifier notifier = new EmailNotifier();
// SMSNotifier notifier2 = new SMSNotifier();
// String message = "Your order has been sent";
// Notify(notifier, message);
// Notify(notifier2, message);

// List<IEnvoyer> list = new List<IEnvoyer>();
// list.Add(new SMS());
// list.Add(new Email());
// list.Add(new Chat());
//
// foreach (IEnvoyer envoyer in list) envoyer.Envoyer("Squirt of lemon?");
//
// List<Entite> listeEntites = new List<Entite>();
// listeEntites.Add(new Joueur("Joueur"));
// listeEntites.Add(new Ennemi());
// listeEntites.Add(new Joueur("Joueur2"));
// foreach (var entite in listeEntites)
// {
//     if (entite is ISauvegardable sauvegardable) sauvegardable.Sauvegarder();
// }
//
// List<Vehicule> flotte = new List<Vehicule>
// {
//     new Voiture("Peugeot 208", 2022, 45, 5),
//     new Voiture("Renault Clio", 2021, 40, 5),
//     new Camion("Volvo FH", 2020, 150, 15), // > 10t : passera à 180€/jour
//     new Camion("Iveco Daily", 2023, 90, 5)
// };
//
// double prixTotalJour = 0;
//
// foreach (Vehicule vehicule in flotte)
// {
//     Console.WriteLine(vehicule.Description());
//     prixTotalJour += vehicule.PrixLocationJournalier;
// }
//
// Console.WriteLine($"\nPrix total pour 3 jours : {prixTotalJour * 3:F2}€");



// List<Forme> listeFormes = new();
// listeFormes.Add(new Carre(4));
// listeFormes.Add(new Cercle(5));
// listeFormes.Add(new Rectangle(5, 4));
//
// foreach (var forme in listeFormes) Console.WriteLine(forme);
//
// double aireTotale = listeFormes.Sum(forme => forme.Aire());
// Forme plusGrandeForme = listeFormes.OrderBy(forme => forme.Aire()).Last();
// Console.WriteLine("Aire totale : " + aireTotale);
// Console.WriteLine("Aire plus grande : " + plusGrandeForme);



// List<Entité> listeEntités = new();
// listeEntités.Add(new Tourelle(1000, 35));
// listeEntités.Add(new Mur(2000));
// listeEntités.Add(new Gobelin(50, 20));
//
// foreach (var entité in listeEntités)
// {
//     entité.SubirDegats(40);
//     if (entité is IReparable reparable) reparable.Reparer(25);
//     Console.WriteLine($"{entité.Nom} a encore {entité.PointsDeVie} PV");
// }
// Console.WriteLine(listeEntités.Sum(entité => entité is IAttaquant attaquant ? attaquant.Degats : 0));



int suivantDansLaListe(List<Combattant> listeCombattants, int i)
{
    if (i == listeCombattants.Count - 1) return 0;
    return i + 1;
}

List<Combattant> listeCombattants = new();
listeCombattants.Add(new Guerrier());
listeCombattants.Add(new Mage());
listeCombattants.Add(new Archer());
listeCombattants.Add(new Voleur());
int tour = 1;

while (listeCombattants.Count(combattant => combattant.EstVivant) > 1)
{
    for (int i = 0; i < listeCombattants.Count; i++)
    {
        listeCombattants[suivantDansLaListe(listeCombattants, i)].
            Encaisser(listeCombattants[i].CalculerDegats(tour));
    }
    
    foreach (var combattant in listeCombattants.ToList())
        if (!combattant.EstVivant)
        {
            listeCombattants.Remove(combattant);
            Console.WriteLine($"{combattant.Nom} est mort");
        }

    Console.WriteLine($"Tour {tour}: {listeCombattants.Count(combattant => combattant.EstVivant)} survivent au tour");

    foreach (var combattant in listeCombattants)
    {
        Console.WriteLine($"Il reste {combattant.PointsDeVie} PV à {combattant.Nom}");
    }
    
    Console.WriteLine("");
    
    tour++;
}

Combattant survivant = listeCombattants[0];
Console.WriteLine($"Le grand gagnant est {survivant.Nom} à qui il reste {survivant.PointsDeVie} PV au tour {tour}");