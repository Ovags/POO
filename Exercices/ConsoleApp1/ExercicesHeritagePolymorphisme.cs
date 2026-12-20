using System.Text.RegularExpressions;

namespace Exercices;

public class Vehicule(string marque, int annee, double prixLocationJournalier)
{
    public string Marque { get; set; } = marque;
    public int Annee { get; set; } = annee;
    public double PrixLocationJournalier { get; protected set; } =  prixLocationJournalier;

    public virtual string Description()
    {
        return $"{Marque} {Annee} {PrixLocationJournalier}€/jour";
    }
}

public class Voiture(string marque, int annee, double prixLocationJournalier, int nombrePortes)
    : Vehicule(marque, annee, prixLocationJournalier)
{
    public int NombrePortes { get; set; } = nombrePortes;

    public override string Description()
    {
        return $"Voiture : {base.Description()} -  {NombrePortes} portes";
    }
}

public class Camion : Vehicule
{
    public int NombreTonnes { get; set; }
    
    public Camion(string marque, int annee, double prixLocationJournalier, int nombreTonnes)
        : base(marque, annee, prixLocationJournalier) {
        NombreTonnes = nombreTonnes;

        if (NombreTonnes > 10) PrixLocationJournalier *= 1.2;
    }
    
    

    public override string Description()
    {
        return $"Camion : {base.Description()} -  {NombreTonnes} tonnes max";
    }
}

/*
Exercice 2 — La facture (surcharge)
Crée une classe Facture avec une propriété Total et trois versions de la méthode AjouterLigne :
    AjouterLigne(string libelle, decimal prix) : une ligne de quantité 1 ;
    AjouterLigne(string libelle, decimal prixUnitaire, int quantite) ;
    AjouterLigne(Produit produit) , où Produit est une petite classe avec un nom et un prix.
Le calcul ne doit être écrit qu'une seule fois : les deux autres versions appellent celle qui a une
quantité. Affiche les lignes et le total.
Question : est-ce du polymorphisme à la compilation ou à l'exécution ? Compilation
 */

public class Produit(string nom, decimal prix)
{
    public string Nom { get; set; } = nom;
    public decimal Prix { get; set; } = prix;
}

public class Facture
{
    public void AjouterLigne(string libelle, decimal prixUnitaire, int quantite)
    {
        Console.WriteLine($"{libelle} - {prixUnitaire *  quantite}");
    }
    public void AjouterLigne(string libelle, decimal prix){AjouterLigne(libelle, prix, 1);}
    public void AjouterLigne(Produit produit){AjouterLigne(produit.Nom, produit.Prix);}
}

/*
Exercice 3 — Les formes (classe abstraite)
    1. Crée une classe abstraite Forme avec un Nom et deux méthodes abstraites : double Aire() et
    double Perimetre() .
    2. Crée Cercle (un rayon) et Rectangle (une largeur et une hauteur).
    3. Crée Carre . Un carré est un rectangle : fais-le hériter de Rectangle sans redéfinir aucun calcul.
    4. Redéfinis ToString() dans Forme pour afficher le nom, l'aire et le périmètre.
    5. Dans une List<Forme> , calcule l'aire totale et trouve la plus grande forme.
*/
public abstract class Forme(string nom)
{
    public string Nom { get; set; } = nom;

    public abstract double Aire();
    
    public abstract double Perimetre();

    public override string ToString()
    {
        return $"{Nom} - Aire :  {Aire()},  Perimetre :  {Perimetre()}";
    }
}

public class Cercle(double rayon) : Forme("Cercle")
{
    public double Rayon { get; set; } = rayon;
    
    public override double Aire()
    {
        return Math.PI * Rayon * Rayon;
    }

    public override double Perimetre()
    {
        return Math.PI * Rayon * 2;
    }
}

public class Rectangle(double longueur, double largeur, string nom = "Rectangle") : Forme(nom)
{
    public double Longueur { get; set; } = longueur;
    public double Largeur { get; set; } = largeur;
    
    public override double Aire()
    {
        return Longueur * Largeur;
    }

    public override double Perimetre()
    {
        return 2 * (Longueur + Largeur);
    }
}

public class Carre(double cote) : Rectangle(cote, cote, "Carré"){}

/*
Exercice 4 — Le château (interfaces)
Dans un jeu de défense, toutes les entités ont un nom et des points de vie, et peuvent subir des dégâts.
Certaines savent attaquer, d'autres peuvent être réparées, certaines les deux.
    1. Crée une classe abstraite Entite et deux interfaces : IAttaquant (une propriété int Degats) et
    IReparable (une méthode Reparer(int points)).
    2. Crée une Tourelle (attaque et se répare), un Mur (se répare) et un Gobelin (attaque).
    3. Dans une List<Entite> : inflige 40 dégâts à tout le monde, répare de 25 points seulement ceux qui
    peuvent l'être, puis calcule les dégâts totaux de ceux qui attaquent.
Utilise if (entite is IReparable reparable). Pourquoi IReparable est-elle une interface et pas une
classe parent ? Parce qu'on ne peut hériter que d'une classe parent
*/

public abstract class Entité(string nom, int pointsDeVie)
{
    public string Nom { get; set; } = nom;
    public int PointsDeVie { get; set; } = pointsDeVie;

    public void SubirDegats(int degats)
    {
        PointsDeVie -= degats;
    }
}

public interface IAttaquant
{
    public int Degats { get; set; }
}

public interface IReparable
{
    public void Reparer(int points);
}

public class Tourelle(int pointsDeVie, int degats) 
    : Entité("Tourelle",  pointsDeVie), IAttaquant, IReparable
{
    public int Degats { get; set; } = degats;

    public void Reparer(int points)
    {
        PointsDeVie += points;
    }
}

public class Mur(int pointsDeVie) 
    : Entité("Mur", pointsDeVie), IReparable
{
    public void Reparer(int points)
    {
        PointsDeVie += points;
    }
}

public class Gobelin(int pointsDeVie, int degats) : Entité("Gobelin", pointsDeVie), IAttaquant
{
    public int Degats { get; set; } = degats;
}

/*
Exercice 5 — L'arène (synthèse)
Trois combattants s'affrontent jusqu'à ce qu'il n'en reste qu'un.
    Combattant est abstrait : un nom, des points de vie (modifiables seulement par la famille), une
    propriété EstVivant, une méthode abstraite int CalculerDegats(int tour) et une méthode
    virtual void Encaisser(int degats).
    Guerrier : 120 PV, frappe pour 15, et son armure absorbe 5 points de chaque coup reçu (il redéfinit
    Encaisser en appelant base.Encaisser).
    Mage : 70 PV, frappe pour 8, et lance une boule de feu à 40 tous les 3 tours.
    Archer : 90 PV, frappe pour 10 + le numéro du tour.
À chaque tour, chaque combattant vivant frappe le combattant vivant suivant dans la liste. Affiche
chaque coup, puis le vainqueur.
Avec Guerrier, Mage, Archer dans cet ordre, le guerrier gagne au tour 7 avec 69 PV. Si tu trouves autre
chose, relis tes règles.
Pour aller plus loin : ajoute un Voleur qui esquive un coup sur deux. Combien de lignes as-tu dû
changer dans la boucle de combat ? 0, ce n'est pas là qu'il faut gérer la logique de combat
*/
public abstract class Combattant(string nom, int pointsDeVie)
{
    public string Nom { get; set; } = nom;
    public int PointsDeVie { get; protected set; } = pointsDeVie;
    public bool EstVivant { get; protected set; } = true;

    public abstract int CalculerDegats(int tour);

    protected bool Survit()
    {
        return PointsDeVie > 0;
    }

    public virtual void Encaisser(int degats)
    {
        PointsDeVie -= degats;
        EstVivant =  Survit();
    }
}

public class Guerrier() : Combattant("Guerrier", 120)
{
    public override int CalculerDegats(int tour)
    {
        return 15;
    }
    
    public override void Encaisser(int degats)
    {
        PointsDeVie -= degats - 5 > 0 ? degats - 5 : 0;
        EstVivant =  Survit();
    }
}

public class Mage() : Combattant("Mage", 70)
{
    public override int CalculerDegats(int tour)
    {
        return 8 + (tour % 3 == 0 ? 40 : 0);
    }
}

public class Archer() : Combattant("Archer", 90)
{
    public override int CalculerDegats(int tour)
    {
        return 10 + tour;
    }
}

public class Voleur() : Combattant("Voleur", 90)
{
    private bool _esquive = false;
    
    public override int CalculerDegats(int tour)
    {
        return 20;
    }

    public override void Encaisser(int degats)
    {
        if (!_esquive) PointsDeVie -= degats;
        _esquive = !_esquive;
        EstVivant =  Survit();
    }
}